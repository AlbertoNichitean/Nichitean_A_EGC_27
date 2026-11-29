// Varianta A: ceasul
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class ClockScene : Scene
{
    private const string ToggleTheme = "ceas: temă zi / noapte";

    private const double StartSeconds = 10 * 3600 + 9 * 60 + 30;
    private double _elapsed;

    private Material _clock = null!;
    private bool _isNight;

    private static readonly (Vector3 Face, Vector3 Rim, Vector3 Mark, Vector3 Second) DayTheme =
    (
        new Vector3(0.95f, 0.92f, 0.85f),
        new Vector3(0.76f, 0.58f, 0.28f),
        new Vector3(0.12f, 0.13f, 0.16f),
        new Vector3(0.78f, 0.18f, 0.15f)
    );

    private static readonly (Vector3 Face, Vector3 Rim, Vector3 Mark, Vector3 Second) NightTheme =
    (
        new Vector3(0.09f, 0.11f, 0.16f),
        new Vector3(0.32f, 0.42f, 0.58f),
        new Vector3(0.88f, 0.92f, 0.98f),
        new Vector3(0.25f, 0.82f, 0.95f)
    );

    private Tween _faceTween = null!;
    private Tween _rimTween = null!;
    private Tween _markTween = null!;
    private Tween _secondTween = null!;

    public override string Name => "tema: ceasul";

    public override IEnumerable<string> ActionNames => new[] { ToggleTheme };

    public override string Status => $"temă: {(_isNight ? "noapte" : "zi")} | ora: {FormatClockTime()}";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 1.8f, 4.6f);
        CameraTarget = new Vector3(0.0f, 1.8f, 0.0f);

        input.Bind(ToggleTheme, Keys.Space);

        Mesh quad = AddMesh(Shapes.Quad(3.0f, 3.0f));

        _clock = AddMaterial("ceas", "procedural.vert", "clock.frag")
            .Param("uRimWidth", 0.02f, 0.14f, 0.07f)
            .Param("uTickLength", 0.5f, 1.5f, 1.0f)
            .Param("uShowSeconds", 0, 1, 1);
        _clock.Transparent = true;

        _faceTween = new Tween(DayTheme.Face, DayTheme.Face, 0.9f, Easing.EaseInOut);
        _rimTween = new Tween(DayTheme.Rim, DayTheme.Rim, 0.9f, Easing.EaseInOut);
        _markTween = new Tween(DayTheme.Mark, DayTheme.Mark, 0.9f, Easing.EaseInOut);
        _secondTween = new Tween(DayTheme.Second, DayTheme.Second, 0.9f, Easing.EaseInOut);

        ApplyThemeUniforms();
        UpdateHandAngles();

        SceneObject clockObj = AddObject("ceas", quad, _clock);
        clockObj.Transform.Position = new Vector3(0.0f, 1.8f, 0.0f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        _elapsed += dt;

        if (input.WasPressed(ToggleTheme))
        {
            _isNight = !_isNight;
            var target = _isNight ? NightTheme : DayTheme;
            _faceTween.GoTo(target.Face, 0.9f);
            _rimTween.GoTo(target.Rim, 0.9f);
            _markTween.GoTo(target.Mark, 0.9f);
            _secondTween.GoTo(target.Second, 0.9f);
            ConsolePanel.PrintMessage($"ceas: temă {(_isNight ? "de noapte" : "de zi")}");
        }

        _faceTween.Update(dt);
        _rimTween.Update(dt);
        _markTween.Update(dt);
        _secondTween.Update(dt);

        ApplyThemeUniforms();
        UpdateHandAngles();
    }

    private void ApplyThemeUniforms()
    {
        _clock.Uniforms.Set("uFaceColor", _faceTween.Value);
        _clock.Uniforms.Set("uRimColor", _rimTween.Value);
        _clock.Uniforms.Set("uMarkColor", _markTween.Value);
        _clock.Uniforms.Set("uSecondColor", _secondTween.Value);
    }

    private void UpdateHandAngles()
    {
        double totalSeconds = StartSeconds + _elapsed;

        double wholeSec = Math.Floor(totalSeconds);
        float frac = (float)(totalSeconds - wholeSec);
        float tickProgress = Easing.EaseOut(Math.Clamp(frac / 0.18f, 0.0f, 1.0f));
        double steppedSeconds = (wholeSec - 1.0) + tickProgress;

        const float twoPi = MathF.PI * 2.0f;
        float secondAngle = (float)((steppedSeconds % 60.0) / 60.0) * twoPi;
        float minuteAngle = (float)(((totalSeconds / 60.0) % 60.0) / 60.0) * twoPi;
        float hourAngle = (float)(((totalSeconds / 3600.0) % 12.0) / 12.0) * twoPi;

        _clock.Uniforms.Set("uHourAngle", hourAngle);
        _clock.Uniforms.Set("uMinuteAngle", minuteAngle);
        _clock.Uniforms.Set("uSecondAngle", secondAngle);
    }

    private string FormatClockTime()
    {
        int total = (int)Math.Floor(StartSeconds + _elapsed);
        int h = (total / 3600) % 24;
        int m = (total / 60) % 60;
        int s = total % 60;
        return $"{h:D2}:{m:D2}:{s:D2}";
    }

    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe()) yield return line;
        yield return $"Temă ceas      : {(_isNight ? "noapte" : "zi")}";
        yield return $"Ora afișată    : {FormatClockTime()}";
    }
}