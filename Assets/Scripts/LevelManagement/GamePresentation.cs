using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class GamePresentation : MonoBehaviour
{
    [SerializeField] private Sprite farStars;
    [SerializeField] private Sprite nearStars;
    [SerializeField] private Sprite panorama;
    [SerializeField] private AudioClip shot, bomb, cluck, pickup;
    private AudioSource effects;
    private Camera cameraView;
    private Vector3 cameraOrigin;
    private float shake;
    private Material particles;
    private Transform farLayer, nearLayer;
    private VolumeProfile bloomProfile;
    private ParticleSystem exhaust;
    public static float Volume => PlayerPrefs.GetFloat("MasterVolume", 0.75f);

    public static void SetVolume(float value)
    {
        PlayerPrefs.SetFloat("MasterVolume", Mathf.Clamp01(value));
        AudioListener.volume = Mathf.Clamp01(value);
    }

    private void OnEnable() => GameEvents.Cue += OnCue;
    private void OnDisable() => GameEvents.Cue -= OnCue;

    private void Start()
    {
        AudioListener.volume = Volume;
        var level = GetComponent<SceneFlow>().Level;
        if (level == null) return;
        cameraView = Camera.main;
        cameraOrigin = cameraView.transform.position;
        cameraView.backgroundColor = new Color(0.025f, 0.04f, 0.09f);
        cameraView.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        var volume = gameObject.AddComponent<Volume>();
        volume.isGlobal = true;
        bloomProfile = ScriptableObject.CreateInstance<VolumeProfile>();
        volume.sharedProfile = bloomProfile;
        var bloom = bloomProfile.Add<Bloom>();
        bloom.threshold.Override(0.62f);
        bloom.intensity.Override(0.48f);
        float h = cameraView.orthographicSize * 2;
        float w = h * cameraView.aspect;
        AddLayer("Stage panorama", panorama, -30, w, h, false);
        farLayer = AddLayer("Distant stars", farStars, -29, w, h, true);
        nearLayer = AddLayer("Near stars", nearStars, -28, w, h, true);
        effects = gameObject.AddComponent<AudioSource>();
        var music = gameObject.AddComponent<AudioSource>();
        music.clip = level.BackgroundMusic;
        music.loop = true;
        music.volume = 0.30f;
        if (music.clip != null) music.Play();
        var player = FindAnyObjectByType<PlayerCombat>();
        particles = new Material(Shader.Find("Sprites/Default"));
        exhaust = CreateParticles("Ship exhaust", player.transform, new Vector3(0, -0.31f),
            new Color(0.36f, 0.83f, 1), 0.28f, 1.5f, 0.12f, 25);
        exhaust.transform.localRotation = Quaternion.Euler(90, 0, 0);
        exhaust.Play();
    }

    private Transform AddLayer(string label, Sprite sprite, int order, float width, float height, bool tile)
    {
        var parent = new GameObject(label).transform;
        parent.SetParent(transform);
        for (int y = tile ? -1 : 0; y <= (tile ? 1 : 0); y++)
        {
            var renderer = new GameObject(label).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(parent);
            renderer.transform.localPosition = new Vector3(0, height * y);
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.transform.localScale = new Vector3(width / sprite.bounds.size.x, height / sprite.bounds.size.y, 1);
        }
        return parent;
    }

    private void LateUpdate()
    {
        if (cameraView == null) return;
        float h = cameraView.orthographicSize * 2;
        farLayer.localPosition = Vector3.down * Mathf.Repeat(Time.time * 0.23f, h);
        nearLayer.localPosition = Vector3.down * Mathf.Repeat(Time.time * 0.72f, h);
        if (shake > 0) shake = Mathf.Max(0, shake - Time.deltaTime);
        cameraView.transform.position = cameraOrigin + (Vector3)(Random.insideUnitCircle * shake * 0.28f);
    }

    private void OnDestroy()
    {
        if (particles != null) Destroy(particles);
        if (bloomProfile != null) Destroy(bloomProfile);
    }

    private void OnCue(GameCue cue, Vector3 position)
    {
        if (effects == null) return;
        var clip = cue switch { GameCue.Shot => shot, GameCue.Bomb => bomb, GameCue.Pickup => pickup, GameCue.Cluck or GameCue.Feather => cluck, _ => null };
        if (clip != null) effects.PlayOneShot(clip, cue == GameCue.Cluck ? 0.18f : 0.42f);
        switch (cue)
        {
            case GameCue.Feather: Burst("Feathers", position, new Color(1, 0.9f, 0.72f), 10, 2.4f, 0.13f); break;
            case GameCue.EggBreak: Burst("Egg shell", position, new Color(1, 0.92f, 0.66f), 7, 1.6f, 0.09f); break;
            case GameCue.Bomb:
                shake = 0.45f;
                Burst("Shockwave", position, new Color(0.33f, 0.88f, 1), 96, 16, 0.15f);
                break;
        }
    }

    private void Burst(string label, Vector3 position, Color color, int count, float speed, float size)
    {
        var system = CreateParticles(label, transform, position, color, 0.55f, speed, size, 0);
        var main = system.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Destroy;
        var shape = system.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.04f;
        shape.arcMode = ParticleSystemShapeMultiModeValue.Loop;
        var emission = system.emission;
        emission.SetBurst(0, new ParticleSystem.Burst(0, (short)count));
        system.Play();
    }

    private ParticleSystem CreateParticles(string label, Transform parent, Vector3 position, Color color,
        float lifetime, float speed, float size, int rate)
    {
        var instance = new GameObject(label);
        instance.transform.SetParent(parent);
        instance.transform.localPosition = position;
        var system = instance.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.startLifetime = lifetime;
        main.startSpeed = speed;
        main.startSize = size;
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;
        var emission = system.emission;
        emission.rateOverTime = rate;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0, (short)0) });
        var shape = system.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.radius = 0.07f;
        shape.angle = 20;
        var renderer = system.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = particles;
        renderer.sortingOrder = 2;
        return system;
    }
}
