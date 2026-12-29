namespace Bloom {

// What a scene has to work with: a sheet to draw on, the world behind it,
// the clock and the voices.
sealed class Stage
{
    public Canvas Canvas;
    public readonly World World;
    public readonly Choir Choir;

    public float Time { get; private set; }
    public float Beat { get; private set; }

    public Stage(World world, Choir choir) => (World, Choir) = (world, choir);

    public void Cue(float time)
    {
        Time = time;
        Beat = Score.Beat(time);
    }
}

} // namespace Bloom
