// Varianta A: o scenă de noapte
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class NightScene : Scene
{
    private const string ToggleLamps = "felinare: aprindere / stingere pe rând (Tween)";
    private const string ToggleFlashlight = "lanternă: pornită / oprită";

    private Material _nightMat = null!;

    private readonly Vector3[] _lampPositions =
    {
        new(-3.8f, 2.5f, -3.6f),
        new( 3.8f, 2.5f, -3.6f),
        new(-4.4f, 2.5f,  2.8f),
        new( 4.4f, 2.5f,  2.8f),
    };

    private readonly SceneObject[] _bulbs = new SceneObject[4];
    private readonly float[] _lampIntensities = { 1f, 1f, 1f, 1f };
    private readonly float[] _tweenFrom = { 1f, 1f, 1f, 1f };
    private readonly float[] _tweenTo = { 1f, 1f, 1f, 1f };
    private readonly float[] _tweenDelay = new float[4];
    private float _tweenTime = 10f;
    private const float TweenDuration = 0.85f;
    private bool _lampsOn = true;

    private bool _flashlightOn = true;
    private float _flashTween = 2.4f;

    public override string Name => "piațetă noaptea (Varianta A)";

    public override IEnumerable<string> ActionNames => new[] { ToggleLamps, ToggleFlashlight };

    public override string Status =>
        $"felinare: {(_lampsOn ? "aprinse" : "stinse")} | lanternă: {(_flashlightOn ? "pornită" : "oprită")}";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 5.4f, 11.2f);
        CameraTarget = new Vector3(0.0f, 0.6f, 0.5f);

        input.Bind(ToggleLamps, Keys.L);
        input.Bind(ToggleFlashlight, Keys.F);

        _nightMat = AddMaterial("noapte", "phong.vert", "night.frag")
            .Param("uKa", 0.0f, 1.0f, 0.14f)
            .Param("uKd", 0.0f, 1.5f, 0.95f)
            .Param("uKs", 0.0f, 1.5f, 0.65f)
            .Param("uShininess", 1.0f, 256.0f, 32.0f);

        Mesh floor = AddMesh(Shapes.Quad(26.0f, 26.0f));
        Mesh cube = AddMesh(Shapes.Cube());
        Mesh sphere = AddMesh(Shapes.Sphere(0.85f, 32, 16));
        Mesh torus = AddMesh(Shapes.Torus(0.68f, 0.20f, 36, 18));
        Mesh bulbMesh = AddMesh(Shapes.Sphere(0.15f, 16, 10));

        // Pavaj piațetă
        SceneObject ground = AddObject("pavaj", floor, _nightMat);
        ground.Transform.Rotation = new Vector3(-90, 0, 0);
        ground.Tint = new Color4(0.36f, 0.38f, 0.44f, 1.0f);
        ground.ShowNormals = false;

        // Monument central (obiecte scalate neuniform -> verifică uNormalMatrix)
        SceneObject pedestal = AddObject("soclu", cube, _nightMat);
        pedestal.Transform.Position = new Vector3(0.0f, 0.45f, -0.5f);
        pedestal.Transform.Scale = new Vector3(1.5f, 0.9f, 1.5f);
        pedestal.Tint = new Color4(0.58f, 0.60f, 0.64f, 1.0f);

        SceneObject ring = AddObject("inel monument", torus, _nightMat);
        ring.Transform.Position = new Vector3(0.0f, 1.72f, -0.5f);
        ring.Spin = new Vector3(0, 25, 0);
        ring.Tint = new Color4(0.92f, 0.68f, 0.24f, 1.0f);

        // 4 clădiri în fundal și pe laterale
        AddBox("clădire stânga", cube, new Vector3(-5.8f, 1.6f, -4.5f), new Vector3(2.8f, 3.2f, 2.8f), new Color4(0.56f, 0.47f, 0.38f, 1.0f));
        AddBox("clădire centru-stânga", cube, new Vector3(-1.4f, 2.2f, -5.6f), new Vector3(3.0f, 4.4f, 2.6f), new Color4(0.76f, 0.50f, 0.36f, 1.0f));
        AddBox("clădire centru-dreapta", cube, new Vector3(2.8f, 1.55f, -5.2f), new Vector3(2.6f, 3.1f, 2.6f), new Color4(0.68f, 0.70f, 0.75f, 1.0f));
        AddBox("clădire dreapta", cube, new Vector3(6.6f, 1.9f, -3.8f), new Vector3(3.0f, 3.8f, 3.4f), new Color4(0.62f, 0.54f, 0.42f, 1.0f));

        // 3 copaci (trunchi scalat neuniform + coroană sferică)
        AddTree("copac stânga-spate", cube, sphere, new Vector3(-6.6f, 0.0f, -0.4f), 1.0f);
        AddTree("copac stânga-față", cube, sphere, new Vector3(-5.6f, 0.0f, 4.6f), 1.15f);
        AddTree("copac dreapta", cube, sphere, new Vector3(6.4f, 0.0f, 3.4f), 1.1f);

        // 4 felinare (stâlp + bec neluminat care urmărește intensitatea)
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = _lampPositions[i];
            AddBox($"stâlp felinar {i + 1}", cube, new Vector3(p.X, p.Y * 0.5f, p.Z), new Vector3(0.14f, p.Y, 0.14f), new Color4(0.20f, 0.22f, 0.26f, 1.0f));

            _bulbs[i] = AddObject($"bec felinar {i + 1}", bulbMesh);
            _bulbs[i].Transform.Position = new Vector3(p.X, p.Y + 0.12f, p.Z);
            _bulbs[i].ShowNormals = false;
        }

        UpdateNightUniforms();
    }

    private void AddBox(string name, Mesh cube, Vector3 pos, Vector3 scale, Color4 tint)
    {
        SceneObject b = AddObject(name, cube, _nightMat);
        b.Transform.Position = pos;
        b.Transform.Scale = scale;
        b.Tint = tint;
    }

    private void AddTree(string name, Mesh cube, Mesh sphere, Vector3 basePos, float size)
    {
        AddBox($"{name} (trunchi)", cube, basePos + new Vector3(0, 0.65f * size, 0), new Vector3(0.26f * size, 1.3f * size, 0.26f * size), new Color4(0.36f, 0.22f, 0.12f, 1.0f));

        SceneObject crown = AddObject($"{name} (coroană)", sphere, _nightMat);
        crown.Transform.Position = basePos + new Vector3(0, 1.85f * size, 0);
        crown.Transform.Scale = new Vector3(1.05f * size, 1.15f * size, 1.05f * size);
        crown.Tint = new Color4(0.18f, 0.46f, 0.22f, 1.0f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        if (input.WasPressed(ToggleLamps))
        {
            _lampsOn = !_lampsOn;
            _tweenTime = 0.0f;
            for (int i = 0; i < 4; i++)
            {
                _tweenFrom[i] = _lampIntensities[i];
                _tweenTo[i] = _lampsOn ? 1.0f : 0.0f;
                _tweenDelay[i] = i * 0.35f;
            }
            ConsolePanel.PrintMessage($"felinare: {(_lampsOn ? "se aprind pe rând" : "se sting pe rând")}");
        }

        if (input.WasPressed(ToggleFlashlight))
        {
            _flashlightOn = !_flashlightOn;
            ConsolePanel.PrintMessage($"lanternă: {(_flashlightOn ? "pornită" : "oprită")}");
        }

        _tweenTime += dt;
        for (int i = 0; i < 4; i++)
        {
            float localT = Math.Clamp((_tweenTime - _tweenDelay[i]) / TweenDuration, 0.0f, 1.0f);
            float smooth = localT * localT * (3.0f - 2.0f * localT);
            _lampIntensities[i] = MathHelper.Lerp(_tweenFrom[i], _tweenTo[i], smooth);

            float k = _lampIntensities[i];
            _bulbs[i].Tint = new Color4(0.15f + 0.85f * k, 0.14f + 0.72f * k, 0.12f + 0.43f * k, 1.0f);
        }

        float targetFlash = _flashlightOn ? 2.4f : 0.0f;
        _flashTween = MathHelper.Lerp(_flashTween, targetFlash, 1.0f - MathF.Exp(-10.0f * dt));

        UpdateNightUniforms();
    }

    private void UpdateNightUniforms()
    {
        _nightMat.Uniforms.Set("uMoonDir", new Vector3(-0.35f, -1.0f, -0.25f));
        _nightMat.Uniforms.Set("uMoonColor", new Vector3(0.20f, 0.28f, 0.50f));

        for (int i = 0; i < 4; i++)
        {
            _nightMat.Uniforms.Set($"uLampPos[{i}]", _lampPositions[i]);
            _nightMat.Uniforms.Set($"uLampIntensity[{i}]", _lampIntensities[i]);
        }
        _nightMat.Uniforms.Set("uLampColor", new Vector3(1.0f, 0.76f, 0.38f));

        Vector3 spotDir = Vector3.Normalize(Camera.Target - Camera.Position);
        _nightMat.Uniforms.Set("uSpotPos", Camera.Position);
        _nightMat.Uniforms.Set("uSpotDir", spotDir);
        _nightMat.Uniforms.Set("uSpotIntensity", _flashTween);
    }

    public override IEnumerable<string> Describe()
    {
        yield return $"Obiecte        : {Objects.Count}   materiale: {Materials.Count}";
        yield return $"Felinare       : {(_lampsOn ? "aprinse" : "stinse")} (L = comută pe rând)";
        yield return $"Lanternă       : {(_flashlightOn ? "pornită" : "oprită")} (F = comută)";
    }
}