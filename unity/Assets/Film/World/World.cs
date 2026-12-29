using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Bloom {

// Plain stands where it is put. Rise and Blossom wait for their wave to pass.
// Print is type for the titles camera, free of light and weather.
enum Coat { Plain, Rise, Blossom, Print }

// The round half of the film. Scenes set it up anew for every frame, and a
// pool of renderers turns that into objects in front of the camera.
[ExecuteAlways]
public sealed class World : MonoBehaviour
{
    [SerializeField] Camera _camera = null;
    [SerializeField] Camera _titles = null;
    [SerializeField] Light _sun = null;
    [SerializeField] Volume _volume = null;
    [SerializeField, HideInInspector] Shader _voxelShader = null;
    [SerializeField, HideInInspector] Shader _wallShader = null;
    [SerializeField, HideInInspector] Shader _skyShader = null;

    // The distance at which one dot of the titles is one dot of the drawings.
    public const float Fov = 40;
    public const float Dot = .1f;
    public static float Reach => Canvas.FrameHeight * Dot * .5f / Mathf.Tan(Fov * Mathf.Deg2Rad * .5f);

    sealed class Part
    {
        public Transform Body;
        public MeshFilter Filter;
        public MeshRenderer Renderer;
        public Mesh Mesh;
        public Material Coat;
    }

    readonly Dictionary<string, Mesh> _models = new();
    readonly List<Part> _parts = new();
    readonly List<Part> _letters = new();
    Material[] _coats;
    Material _wall, _sky;
    VolumeProfile _look;
    Artwork _art;
    Slide _slide, _map;
    Mesh _paper;
    Material _print;
    Transform _pool, _ground;
    int _used, _written;

    internal Artwork Art => _art;

    // True while a scene has asked for the camera.
    public bool Open { get; private set; }

    internal void Load(Artwork art)
    {
        _art = art;
        _coats = new Material[4];
        for (var i = 0; i < _coats.Length; i++)
        {
            _coats[i] = CoreUtils.CreateEngineMaterial(_voxelShader);
            _coats[i].SetFloat("_Wave", i == (int)Coat.Rise ? 1 : i == (int)Coat.Blossom ? 2 : 0);
            _coats[i].SetFloat("_Print", i == (int)Coat.Print ? 1 : 0);
        }
        _wall = CoreUtils.CreateEngineMaterial(_wallShader);
        _sky = CoreUtils.CreateEngineMaterial(_skyShader);
        _camera.GetComponent<Skybox>().material = _sky;
        // A copy to turn the knobs on. The asset keeps its settings.
        _volume.profile = _look = Instantiate(_volume.sharedProfile);
        _slide = new Slide(art);
        _map = new Slide(art);
        _paper = new Mesh { hideFlags = HideFlags.HideAndDontSave };
        _print = CoreUtils.CreateEngineMaterial(_voxelShader);
        _print.SetTexture("_Decal", _map.Texture);
        _pool = Group("Parts");
        _ground = Group("Land");
    }

    void OnDisable() => Unload();

    internal void Unload()
    {
        if (_coats == null) return;
        _volume.profile = null;
        CoreUtils.Destroy(_look);
        _slide.Dispose();
        _map.Dispose();
        CoreUtils.Destroy(_paper);
        CoreUtils.Destroy(_print);
        foreach (var coat in _coats) CoreUtils.Destroy(coat);
        CoreUtils.Destroy(_wall);
        CoreUtils.Destroy(_sky);
        foreach (var mesh in _models.Values) CoreUtils.Destroy(mesh);
        _models.Clear();
        _parts.Clear();
        _letters.Clear();
        // Closing the scene takes the groups along.
        if (_pool != null) CoreUtils.Destroy(_pool.gameObject);
        if (_ground != null) CoreUtils.Destroy(_ground.gameObject);
        _coats = null;
    }

    Transform Group(string label)
    {
        var group = new GameObject(label) { hideFlags = HideFlags.HideAndDontSave };
        group.transform.SetParent(transform, false);
        return group.transform;
    }

    // Models

    internal Mesh Model(string label, Func<Voxels> carve, string dress = null)
    {
        var key = dress == null ? label : label + "/" + dress;
        if (!_models.TryGetValue(key, out var mesh))
        {
            mesh = carve().Skin(_art, dress == null ? null : _art.Dress(dress));
            mesh.name = key;
            _models[key] = mesh;
        }
        return mesh;
    }

    internal Mesh Model(string label, Func<Mesh> build)
    {
        if (!_models.TryGetValue(label, out var mesh)) _models[label] = mesh = build();
        return mesh;
    }

    // Setting up a frame

    internal void Strike()
    {
        (_used, _written, Open) = (0, 0, false);
    }

    internal void Put(Mesh mesh, Matrix4x4 place, Coat coat = Coat.Plain) => Put(mesh, place, _coats[(int)coat]);

    internal void Put(Mesh mesh, Matrix4x4 place, Material coat)
    {
        if (_used == _parts.Count) _parts.Add(Make(_pool, _camera.gameObject.layer, true));
        Set(_parts[_used++], mesh, place, coat);
    }

    // Type hangs in front of the titles camera, measured in dots of the frame.
    internal void Write(Mesh mesh, Matrix4x4 place)
    {
        if (_written == _letters.Count) _letters.Add(Make(_pool, _titles.gameObject.layer, false));
        Set(_letters[_written++], mesh, Matrix4x4.TRS(_titles.transform.position + _titles.transform.forward * Reach, _titles.transform.rotation, Vector3.one * Dot) * place, _coats[(int)Coat.Print]);
    }

    // Scenery that never moves
    internal void Fix(Mesh mesh, Matrix4x4 place, Coat coat, bool shadow = true)
      => Set(Make(_ground, _camera.gameObject.layer, shadow), mesh, place, _coats[(int)coat]);

    static Part Make(Transform parent, int layer, bool shadow)
    {
        var go = new GameObject("Part") { hideFlags = HideFlags.HideAndDontSave, layer = layer };
        go.transform.SetParent(parent, false);
        var part = new Part { Body = go.transform, Filter = go.AddComponent<MeshFilter>(), Renderer = go.AddComponent<MeshRenderer>() };
        part.Renderer.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
        part.Renderer.lightProbeUsage = LightProbeUsage.Off;
        part.Renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        part.Renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
        return part;
    }

    static void Set(Part part, Mesh mesh, Matrix4x4 place, Material coat)
    {
        if (part.Mesh != mesh) part.Filter.sharedMesh = part.Mesh = mesh;
        if (part.Coat != coat) part.Renderer.sharedMaterial = part.Coat = coat;
        part.Body.SetPositionAndRotation(place.GetPosition(), place.rotation);
        part.Body.localScale = place.lossyScale;
        part.Renderer.enabled = true;
    }

    internal void Look(Vector3 eye, Vector3 target, float fov = Fov, float roll = 0)
    {
        Open = true;
        var view = Quaternion.LookRotation(target - eye) * Quaternion.Euler(0, 0, roll);
        _camera.transform.SetPositionAndRotation(eye, view);
        _camera.fieldOfView = fov;
        // Leave room for what the curve of the land brings into the frame.
        _camera.cullingMatrix = Matrix4x4.Perspective(Mathf.Min(fov * 1.7f, 150), 16f / 9, _camera.nearClipPlane, _camera.farClipPlane) * _camera.worldToCameraMatrix;
        Focus(0);
        Glow(.25f);
        Light(new Vector3(-.5f, .8f, -.55f));
        Sky();
        Waves(999, 0);
        // The land is only surveyed when somebody goes there.
        if (_ground.childCount == 0) _ = new Land(this);
    }

    internal Matrix4x4 Lens => _camera.transform.localToWorldMatrix;

    // Where a point of the world falls on the sheet
    internal Vector2 Project(Vector3 p)
    {
        var v = _camera.transform.InverseTransformPoint(p);
        var scale = Canvas.FrameHeight * .5f / Mathf.Tan(_camera.fieldOfView * Mathf.Deg2Rad * .5f) / v.z;
        return new Vector2(Canvas.FrameWidth * .5f + v.x * scale, Canvas.FrameHeight * .5f - v.y * scale);
    }

    internal void Focus(float distance, float aperture = 2.8f)
    {
        if (!_look.TryGet<DepthOfField>(out var focus)) return;
        focus.active = distance > 0;
        focus.focusDistance.value = Mathf.Max(distance, .1f);
        focus.aperture.value = aperture;
    }

    internal void Glow(float intensity)
    {
        if (_look.TryGet<UnityEngine.Rendering.Universal.Bloom>(out var glow)) glow.intensity.value = intensity;
    }

    internal void Light(Vector3 from, bool shadows = true)
    {
        _sun.transform.rotation = Quaternion.LookRotation(-from);
        _sun.shadows = shadows ? LightShadows.Soft : LightShadows.None;
    }

    internal void Sky(string inks = "bsM", float rays = 1, Vector3? center = null, float haze = .003f, float bend = .0011f)
    {
        Shader.SetGlobalVector("_SkyTop", ((Color)_art.Colors[inks[0]]).linear);
        Shader.SetGlobalVector("_SkyMiddle", ((Color)_art.Colors[inks[1]]).linear);
        Shader.SetGlobalVector("_SkyLow", ((Color)_art.Colors[inks[2]]).linear);
        Shader.SetGlobalFloat("_Haze", haze);
        Shader.SetGlobalFloat("_Bend", bend);
        _sky.SetFloat("_Rays", rays);
        _sky.SetVector("_SunDirection", (center ?? new Vector3(0, .3f, 1)).normalized);
    }

    // How far the land has risen, and how far the flowers have come
    internal void Waves(float rise, float blossom, float x = 0, float z = 0, float hop = 0)
    {
        Shader.SetGlobalVector("_Rise", new Vector4(0, 0, rise, 34));
        Shader.SetGlobalVector("_Blossom", new Vector4(x, z, blossom, 26));
        Shader.SetGlobalFloat("_Hop", hop);
    }

    // The sheet as a wall of cubes. Pushes from behind bulge it; once time
    // runs it comes down, but for the edges.
    internal void Wall(Canvas sheet, Vector3 center, float push, float seconds, float solid)
    {
        const int Rows = 27, Margin = 68;
        var band = Model("wall", () => Bricks(Canvas.FrameWidth + Margin * 2, Rows));
        _wall.SetTexture("_Sheet", _slide.Develop(sheet));
        _wall.SetVector("_Grid", new Vector4(Canvas.FrameWidth, Canvas.FrameHeight, Dot, Margin));
        _wall.SetVector("_Corner", center);
        _wall.SetVector("_Blow", new Vector4(118, 45, push, seconds));
        _wall.SetFloat("_Solid", solid);
        _wall.SetVectorArray("_Inks", Array.ConvertAll("nKvbpysw".ToCharArray(), c => (Vector4)((Color)_art.Colors[c]).linear));
        for (var y = -Rows * 2; y < Canvas.FrameHeight + Rows * 2; y += Rows) Put(band, Matrix4x4.Translate(new Vector3(0, y, 0)), _wall);
    }

    // A drawing on a sheet of paper that moves with the air, as wide as 24 dots
    // of the world. The back is blank.
    internal void Paper(Canvas drawing, Matrix4x4 place, Func<Vector2, Vector3> bend)
    {
        const int Columns = 24, Rows = 14;
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var coords = new List<Vector2>();
        var faces = new List<int>();
        for (var side = 0; side < 2; side++)
            for (var j = 0; j <= Rows; j++)
                for (var i = 0; i <= Columns; i++)
                {
                    var uv = new Vector2((float)i / Columns, (float)j / Rows);
                    var p = bend(uv);
                    var n = Vector3.Cross(bend(uv + Vector2.up * .01f) - p, bend(uv + Vector2.right * .01f) - p).normalized;
                    points.Add(p);
                    normals.Add(side == 0 ? n : -n);
                    coords.Add(side == 0 ? uv : new Vector2(.002f, .002f));
                    if (i == Columns || j == Rows) continue;
                    var k = points.Count - 1;
                    var (a, b) = side == 0 ? (k + Columns + 1, k + 1) : (k + 1, k + Columns + 1);
                    faces.AddRange(new[] { k, a, b, b, a, k + Columns + 2 });
                }
        _paper.Clear();
        _paper.SetVertices(points);
        _paper.SetNormals(normals);
        _paper.SetUVs(0, coords);
        _paper.SetTriangles(faces, 0);
        _map.Develop(drawing);
        Put(_paper, place, _print);
    }

    static Mesh Bricks(int columns, int rows)
    {
        var cube = new Voxels(1, 1, 1, Vector3.one * .5f).Box(0, 0, 0, 1, 1, 1, 'w').Skin(new Artwork("w ffffff", "", Array.Empty<string>(), ""));
        var (points, normals, faces) = (cube.vertices, cube.normals, cube.triangles);
        var n = columns * rows;
        var (p, q, c, f) = (new Vector3[n * 24], new Vector3[n * 24], new Vector2[n * 24], new int[n * 36]);
        for (var i = 0; i < n; i++)
        {
            for (var j = 0; j < 24; j++)
            {
                p[i * 24 + j] = points[j];
                q[i * 24 + j] = normals[j];
                c[i * 24 + j] = new Vector2(i % columns, i / columns);
            }
            for (var j = 0; j < 36; j++) f[i * 36 + j] = i * 24 + faces[j];
        }
        CoreUtils.Destroy(cube);
        var mesh = new Mesh { name = "wall", hideFlags = HideFlags.HideAndDontSave, indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(p);
        mesh.SetNormals(q);
        mesh.SetUVs(0, c);
        mesh.SetTriangles(f, 0);
        // The cubes fly wherever they like.
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1000);
        return mesh;
    }

    // Exposure

    public void Shoot(RenderTexture plate, float beat)
    {
        for (var i = _used; i < _parts.Count; i++) _parts[i].Renderer.enabled = false;
        for (var i = _written; i < _letters.Count; i++) _letters[i].Renderer.enabled = false;
        Shader.SetGlobalVector("_Eye", _camera.transform.position);
        Shader.SetGlobalFloat("_Beat", beat);
        Shader.SetGlobalVector("_FromAbove", new Vector3(.62f, .66f, .80f));
        Shader.SetGlobalVector("_FromBelow", new Vector3(.52f, .42f, .58f));
        _camera.targetTexture = plate;
        _camera.Render();
        _camera.targetTexture = null;
    }
}

} // namespace Bloom
