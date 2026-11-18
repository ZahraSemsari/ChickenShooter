using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static class Part1Builder
{
    private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void Array(UnityEngine.Object target, string field, UnityEngine.Object[] values)
    {
        var so = new SerializedObject(target);
        var property = so.FindProperty(field);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void Number(UnityEngine.Object target, string field, float value)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field);
        if (p.propertyType == SerializedPropertyType.Integer || p.propertyType == SerializedPropertyType.Enum) p.intValue = (int)value;
        else p.floatValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static Sprite SpriteAt(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static Sprite Placeholder(string name, Color color, bool egg)
    {
        string path = "Assets/Art/Placeholders/" + name + ".png";
        if (!File.Exists(path))
        {
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float dx = (x - 32) / (egg ? 14f : 25f);
                    float dy = (y - 30) / (egg ? 23f : 21f);
                    Color pixel = dx * dx + dy * dy < 1 ? color : Color.clear;
                    if (!egg)
                    {
                        if (y > 47 && y < 59 && x > 22 && x < 41) pixel = Color.red;
                        if (y > 23 && y < 32 && x > 47 && x < 61) pixel = new Color(1, 0.6f, 0.1f);
                        if ((x - 43) * (x - 43) + (y - 38) * (y - 38) < 8) pixel = Color.black;
                    }
                    t.SetPixel(x, y, pixel);
                }
            t.Apply();
            File.WriteAllBytes(path, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
        }
        return SpriteAt(path);
    }
    private static GameObject Prefab<T>(string path, Sprite sprite, Vector2 size) where T : Component
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var go = new GameObject(Path.GetFileNameWithoutExtension(path));
        go.AddComponent<SpriteRenderer>().sprite = sprite;
        var body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.useFullKinematicContacts = true;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        var collider = go.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = size;
        go.AddComponent<PooledObject>();
        go.AddComponent<T>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab;
    }
    [MenuItem("Chicken Shooter/Configure Part 1")]
    public static void Configure()
    {
        Directory.CreateDirectory("Assets/Art/Placeholders");
        var chickenSprites = new[] {
            Placeholder("Chicken_Base_TEMP", Color.white, false),
            Placeholder("Chicken_Armored_TEMP", new Color(0.5f, 0.65f, 0.7f), false),
            Placeholder("Chicken_Cosmic_TEMP", new Color(0.75f, 0.4f, 0.9f), false)
        };
        var egg = Prefab<EggProjectile>("Assets/Prefabs/Enemies/Egg.prefab", Placeholder("Egg_TEMP", new Color(1, 0.94f, 0.7f), true), new Vector2(0.24f, 0.4f));
        var asteroid = Prefab<AsteroidController>("Assets/Prefabs/Environment/Asteroid.prefab", SpriteAt("Assets/Art/Enemies/meteorBrown_big1.png"), new Vector2(0.8f, 0.7f));
        var gift = Prefab<WeaponGiftPickup>("Assets/Prefabs/Weapons/WeaponGift.prefab", SpriteAt("Assets/Art/Weapons/powerupBlue_bolt.png"), new Vector2(0.3f, 0.3f));
        var chickens = new GameObject[3];
        for (int i = 0; i < 3; i++) chickens[i] = Prefab<ChickenController>("Assets/Prefabs/Enemies/Chicken_Level" + (i + 1) + "_TEMP.prefab", chickenSprites[i], new Vector2(0.5f, 0.45f));
        string bulletPath = "Assets/Prefabs/Weapons/Projectiles/LaserBullet.prefab";
        var bulletContents = PrefabUtility.LoadPrefabContents(bulletPath);
        if (bulletContents.GetComponent<PooledObject>() == null) bulletContents.AddComponent<PooledObject>();
        if (bulletContents.GetComponent<PlayerProjectile>() == null) bulletContents.AddComponent<PlayerProjectile>();
        bulletContents.GetComponent<Rigidbody2D>().useFullKinematicContacts = true;
        PrefabUtility.SaveAsPrefabAsset(bulletContents, bulletPath);
        PrefabUtility.UnloadPrefabContents(bulletContents);
        var bullet = AssetDatabase.LoadAssetAtPath<GameObject>(bulletPath);
        var weapons = new WeaponDataSO[3];
        for (int i = 0; i < 3; i++)
        {
            weapons[i] = AssetDatabase.LoadAssetAtPath<WeaponDataSO>("Assets/ScriptableObjects/Weapons/Weapon_Level_" + (i + 1) + ".asset");
            Number(weapons[i], "powerLevel", i + 1);
            Set(weapons[i], "projectilePrefab", bullet);
            Set(weapons[i], "weaponSprite", bullet.GetComponent<SpriteRenderer>().sprite);
        }
        for (int stage = 1; stage <= 3; stage++)
            foreach (string guid in AssetDatabase.FindAssets("t:WaveDataSO", new[] { "Assets/ScriptableObjects/Waves" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!Path.GetFileName(path).StartsWith("L" + stage + "_")) continue;
                var wave = AssetDatabase.LoadAssetAtPath<WaveDataSO>(path);
                Number(wave, "waveType", path.Contains("Asteroid") ? 1 : 0);
                Set(wave, "enemyPrefab", chickens[stage - 1]);
                Set(wave, "asteroidPrefab", asteroid);
                Number(wave, "enemyHealth", stage * 10);
                Number(wave, "diveInterval", 9 - stage * 1.5f);
                Number(wave, "diveSpeed", 4 + stage);
                Number(wave, "diveChance", 0.15f + stage * 0.1f);
                var so = new SerializedObject(wave);
                so.FindProperty("entryBend").vector2Value = new Vector2(stage % 2 == 0 ? 3 : -3, stage);
                so.FindProperty("formationSpacing").vector2Value = new Vector2(1.1f - stage * 0.08f, 0.7f - stage * 0.04f);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        var levels = Enumerable.Range(1, 3).Select(i => AssetDatabase.LoadAssetAtPath<LevelDataSO>("Assets/ScriptableObjects/Levels/Level" + i + "_Data.asset")).ToArray();
        AssetDatabase.SaveAssets();
        for (int stage = 1; stage <= 3; stage++)
        {
            string path = "Assets/Scenes/Level" + stage + ".unity";
            var scene = EditorSceneManager.OpenScene(File.Exists(path) ? path : "Assets/Scenes/Level1.unity", OpenSceneMode.Single);
            weapons = Enumerable.Range(1, 3).Select(i => AssetDatabase.LoadAssetAtPath<WeaponDataSO>("Assets/ScriptableObjects/Weapons/Weapon_Level_" + i + ".asset")).ToArray();
            levels = Enumerable.Range(1, 3).Select(i => AssetDatabase.LoadAssetAtPath<LevelDataSO>("Assets/ScriptableObjects/Levels/Level" + i + "_Data.asset")).ToArray();
            egg = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Egg.prefab");
            gift = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Weapons/WeaponGift.prefab");
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var combat = player.GetComponent<PlayerCombat>();
            if (combat == null) combat = player.gameObject.AddComponent<PlayerCombat>();
            Set(combat, "inputActions", AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/PlayerInputActions.inputactions"));
            Array(combat, "weapons", weapons);
            foreach (var projectile in UnityEngine.Object.FindObjectsByType<PlayerProjectile>()) projectile.gameObject.SetActive(false);
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Part1 Systems") UnityEngine.Object.DestroyImmediate(root);
            var systems = new GameObject("Part1 Systems");
            systems.AddComponent<PoolService>();
            var waveController = systems.AddComponent<WaveController>();
            Set(waveController, "eggPrefab", egg);
            Set(waveController, "giftPrefab", gift);
            var flow = systems.AddComponent<SceneFlow>();
            Array(flow, "levels", levels);
            Set(flow, "level", levels[stage - 1]);
            EditorSceneManager.SaveScene(scene, path);
        }
        var menu = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        foreach (var root in menu.GetRootGameObjects())
            if (root.name == "Part1 Menu") UnityEngine.Object.DestroyImmediate(root);
        levels = Enumerable.Range(1, 3).Select(i => AssetDatabase.LoadAssetAtPath<LevelDataSO>("Assets/ScriptableObjects/Levels/Level" + i + "_Data.asset")).ToArray();
        var menuFlow = new GameObject("Part1 Menu").AddComponent<SceneFlow>();
        Array(menuFlow, "levels", levels);
        EditorSceneManager.SaveScene(menu);
        EditorBuildSettings.scenes = new[] { "MainMenu", "Level1", "Level2", "Level3" }.Select(n => new EditorBuildSettingsScene("Assets/Scenes/" + n + ".unity", true)).ToArray();
        AssetDatabase.SaveAssets();
        Verify();
        if (System.Environment.GetCommandLineArgs().Contains("-part1Build"))
        {
            var result = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Builds/Part1/ChickenShooter.exe", BuildTarget.StandaloneWindows64, BuildOptions.Development);
            if (result.summary.result != BuildResult.Succeeded) throw new Exception("Player build failed");
        }
        Debug.Log("PART1_CONFIGURATION_PASS");
    }
    public static void Verify()
    {
        void Check(bool result, string reason) { if (!result) throw new Exception(reason); }
        Check(ShotPattern.Directions(ProjectilePattern.Single).Length == 1, "Single pattern");
        Check(ShotPattern.Directions(ProjectilePattern.Double).Length == 2, "Double pattern");
        var spread = ShotPattern.Directions(ProjectilePattern.Spread);
        Check(spread.Length == 3 && spread[0].x < 0 && spread[2].x > 0, "Spread pattern");
        Check(ChickenController.Curve(Vector2.zero, Vector2.one, Vector2.up, 0) == Vector2.zero, "Curve start");
        Check(ChickenController.Curve(Vector2.zero, Vector2.one, Vector2.up, 1) == Vector2.one, "Curve end");
        var expected = new[] { "L1_Grid", "L1_VShape", "L1_Asteroid", "L1_Diagonal", "L1_Line" };
        for (int i = 1; i <= 3; i++)
        {
            var level = AssetDatabase.LoadAssetAtPath<LevelDataSO>("Assets/ScriptableObjects/Levels/Level" + i + "_Data.asset");
            Check(level.Waves.Length == new[] { 5, 7, 10 }[i - 1], "Round count");
            foreach (var wave in level.Waves)
            {
                Check(wave != null && wave.EnemyPrefab != null && wave.AsteroidPrefab != null, "Wave references");
                Check(!wave.name.Contains("Asteroid") || wave.Type == WaveType.Asteroid, "Asteroid type");
            }
            if (i == 1) Check(level.Waves.Select(w => w.name).SequenceEqual(expected), "Level1 order");
            var weapon = AssetDatabase.LoadAssetAtPath<WeaponDataSO>("Assets/ScriptableObjects/Weapons/Weapon_Level_" + i + ".asset");
            Check(weapon.PowerLevel == i && weapon.ProjectilePrefab != null && weapon.WeaponSprite != null, "Weapon configuration");
        }
        foreach (var entry in EditorBuildSettings.scenes)
        {
            var scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
            foreach (var go in scene.GetRootGameObjects())
                foreach (var component in go.GetComponentsInChildren<Transform>(true))
                    Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(component.gameObject) == 0, "Missing scene script");
            Check(UnityEngine.Object.FindObjectsByType<SceneFlow>().Length == 1, "One scene flow required");
            var flow = new SerializedObject(UnityEngine.Object.FindAnyObjectByType<SceneFlow>());
            for (int i = 0; i < 3; i++) Check(flow.FindProperty("levels").GetArrayElementAtIndex(i).objectReferenceValue != null, "Scene campaign reference");
            if (scene.name != "MainMenu")
            {
                Check(flow.FindProperty("level").objectReferenceValue != null, "Scene level reference");
                var combat = new SerializedObject(UnityEngine.Object.FindAnyObjectByType<PlayerCombat>());
                Check(combat.FindProperty("inputActions").objectReferenceValue != null, "Scene combat input reference");
                for (int i = 0; i < 3; i++) Check(combat.FindProperty("weapons").GetArrayElementAtIndex(i).objectReferenceValue != null, "Scene weapon reference");
                var controller = new SerializedObject(UnityEngine.Object.FindAnyObjectByType<WaveController>());
                Check(controller.FindProperty("eggPrefab").objectReferenceValue != null && controller.FindProperty("giftPrefab").objectReferenceValue != null, "Scene wave reference");
            }
        }
        Debug.Log("PART1_EDITOR_CHECKS_PASS");
    }
}
