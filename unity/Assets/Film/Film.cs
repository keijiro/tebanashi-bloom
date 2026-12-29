using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Bloom {

[ExecuteAlways]
public sealed class Film : MonoBehaviour
{
    [SerializeField, Range(0, Score.Length)] float _preview = 8;
    [SerializeField] AudioSource _song = null;
    [SerializeField] Renderer _screen = null;
    [SerializeField] World _world = null;
    [SerializeField] TextAsset _palette = null;
    [SerializeField] TextAsset _costumes = null;
    [SerializeField] TextAsset[] _cels = null;
    [SerializeField] TextAsset _glyphs = null;
    [SerializeField] TextAsset _lyrics = null;
    [SerializeField] TextAsset _voices = null;
    [SerializeField, HideInInspector] Shader _mountShader = null;

    public RenderTexture Frame { get; private set; }

    // Unity 6000.7 imports the full MP3 frames. Against the WAV, all seven
    // waveform checks put the start 2257 samples late, with 240 left at the
    // tail. Skip them only on the padded decode.
    const int LeadIn = 2257;
    const int Tail = 240;
    bool HasPadding => _song.clip.samples == 11716799 + LeadIn + Tail;
    int FirstSample => HasPadding ? LeadIn : 0;
    int SampleCount => _song.clip.samples - (HasPadding ? LeadIn + Tail : 0);
    public float Position => (float)Mathf.Clamp(_song.timeSamples - FirstSample, 0, SampleCount)
                             / _song.clip.frequency;

    Camera _camera;
    Storyboard _board;
    Slide _drawing;
    RenderTexture _plate;
    Material _mount;
    bool _paused;
    bool _ended;

    void OnEnable()
    {
        if (_palette == null) return;

        _camera = GetComponent<Camera>();
        var art = new Artwork(_palette.text, _costumes.text,
                              System.Array.ConvertAll(_cels, x => x.text), _glyphs.text);
        _world.Load(art);
        _board = new Storyboard(art, new Choir(_voices.text), new Lettering(_lyrics.text), _world);
        _drawing = new Slide(art);

        // Twice the frame, for the edges of the cubes
        _plate = new RenderTexture(3840, 2160, 32, RenderTextureFormat.ARGB32)
        {
            hideFlags = HideFlags.HideAndDontSave,
            antiAliasing = 4
        };
        _mount = CoreUtils.CreateEngineMaterial(_mountShader);
        _mount.SetTexture("_Plate", _plate);

        Frame = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32)
        {
            hideFlags = HideFlags.HideAndDontSave,
            useMipMap = true,
            autoGenerateMips = false
        };
        Frame.Create();

        var props = new MaterialPropertyBlock();
        props.SetTexture("_BaseMap", Frame);
        _screen.SetPropertyBlock(props);
        Render(Application.isPlaying ? 0 : _preview);
    }

    void OnDisable()
    {
        if (_camera != null) _camera.ResetProjectionMatrix();
        if (_screen != null) _screen.SetPropertyBlock(null);
        if (Frame == null) return;
        Frame.Release();
        _plate.Release();
        CoreUtils.Destroy(Frame);
        CoreUtils.Destroy(_plate);
        CoreUtils.Destroy(_mount);
        _drawing.Dispose();
        _world.Unload();
        Frame = null;
    }

    void Start()
    {
        if (!Application.isPlaying || _song == null) return;
        _board.Rehearse();
        // The wall alone takes four frames to reach the GPU. Not on that beat.
        Render(Score.Time(Score.Solid + .5f));
        Seek(0);
    }

    public void Seek(float seconds)
    {
        _ended = false;
        if (!_song.isPlaying && !_paused) _song.Play();
        var sample = Mathf.RoundToInt(seconds * _song.clip.frequency);
        _song.timeSamples = FirstSample + Mathf.Clamp(sample, 0, SampleCount - 1);
        Render(Position);
    }

    void Update()
    {
        if (Frame == null) return;

        // Fit a 16:9 sheet even in a portrait or ultrawide Game view.
        var x = Mathf.Max(_camera.aspect, 16f / 9);
        var y = x / _camera.aspect;
        _camera.projectionMatrix = Matrix4x4.Ortho(-x, x, -y, y, .1f, 20);

        if (!Application.isPlaying)
        {
            Render(_preview);
            return;
        }

        var keys = Keyboard.current;
        if (keys != null)
        {
            if (keys.spaceKey.wasPressedThisFrame)
            {
                if (_ended) Seek(0);
                else if (_paused) _song.UnPause();
                else _song.Pause();
                _paused = !_song.isPlaying;
            }
            if (keys.homeKey.wasPressedThisFrame) Seek(0);
            if (keys.leftArrowKey.wasPressedThisFrame) Seek((_ended ? Score.Length : Position) - 5);
            if (keys.rightArrowKey.wasPressedThisFrame && !_ended) Seek(Position + 5);
        }

        if (_ended || _paused) return;
        // AudioSource resets its cursor to zero after the last sample.
        _ended = !_song.isPlaying;
        Render(_ended ? Score.Length : Position);
    }

    public void Render(float seconds)
    {
        var previous = RenderTexture.active;
        var write = GL.sRGBWrite;
        try
        {
            GL.sRGBWrite = true;
            _drawing.Develop(_board.Play(seconds));
            if (_world.Open)
            {
                _world.Shoot(_plate, Score.Beat(seconds));
                Graphics.Blit(_drawing.Texture, Frame, _mount);
            }
            else Graphics.Blit(_drawing.Texture, Frame);
            Frame.GenerateMips();
        }
        finally
        {
            RenderTexture.active = previous;
            GL.sRGBWrite = write;
        }
    }
}

} // namespace Bloom
