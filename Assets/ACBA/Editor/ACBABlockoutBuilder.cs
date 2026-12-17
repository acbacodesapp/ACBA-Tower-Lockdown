
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using ACBA;

public static class ACBABlockoutBuilder
{
    const string SceneFolder = "Assets/ACBA/Scenes";

    [MenuItem("ACBA/Build Chapter 1 Interior Blockout")]
    public static void BuildChapter1()
    {
        EnsureSceneFolder();

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.DefaultGameObjects,
            NewSceneMode.Single);

        GameObject level = new GameObject("ACBA Tower - Chapter 1");

        Material wall = MakeMaterial(new Color(0.42f, 0.43f, 0.45f));
        Material floor = MakeMaterial(new Color(0.25f, 0.22f, 0.19f));
        Material dark = MakeMaterial(new Color(0.055f, 0.06f, 0.075f));
        Material blue = MakeMaterial(new Color(0.035f, 0.22f, 0.48f));
        Material red = MakeMaterial(new Color(0.48f, 0.035f, 0.025f));
        Material glass = MakeMaterial(new Color(0.12f, 0.25f, 0.30f));

        MakeRoom(level.transform, "Lobby and Reception", new Vector3(0, 0, 0), new Vector2(18, 16), wall, floor);
        MakeRoom(level.transform, "Main Office", new Vector3(23, 0, 0), new Vector2(20, 16), wall, floor);
        MakeRoom(level.transform, "Computer and Control Room", new Vector3(48, 0, 0), new Vector2(20, 16), wall, dark);
        MakeRoom(level.transform, "Conference Room", new Vector3(0, 0, 23), new Vector2(22, 18), wall, floor);
        MakeRoom(level.transform, "Captain's Office", new Vector3(27, 0, 23), new Vector2(18, 16), wall, floor);
        MakeRoom(level.transform, "Electrical Room", new Vector3(50, 0, 23), new Vector2(16, 16), wall, dark);
        MakeRoom(level.transform, "Reactor and Machinery", new Vector3(0, 0, 49), new Vector2(22, 18), wall, dark);
        MakeRoom(level.transform, "Kitchen and Staff Area", new Vector3(27, 0, 49), new Vector2(18, 16), wall, floor);
        MakeRoom(level.transform, "Security and Exit", new Vector3(50, 0, 49), new Vector2(22, 18), wall, floor);

        MakeCube(level.transform, "Central corridor", new Vector3(25, -0.02f, 10), new Vector3(72, 0.2f, 4), floor);
        MakeCube(level.transform, "Cross corridor", new Vector3(36, -0.02f, 35), new Vector3(4, 0.2f, 54), floor);
        MakeCube(level.transform, "South corridor", new Vector3(36, -0.02f, 49), new Vector3(50, 0.2f, 4), floor);
        MakeCube(level.transform, "Red route marking", new Vector3(50, 0.10f, 51), new Vector3(18, 0.06f, 1.1f), red);
        MakeCube(level.transform, "Blue route marking", new Vector3(50, 0.11f, 53), new Vector3(18, 0.06f, 1.1f), blue);

        MakeCube(level.transform, "Conference table", new Vector3(0, 0.9f, 23), new Vector3(10, 0.25f, 2.2f), dark);

        for (int i = 0; i < 8; i++)
        {
            MakeCube(level.transform, "Meeting chair " + (i + 1),
                new Vector3(-4.8f + i * 1.35f, 0.55f, 20.7f),
                new Vector3(0.8f, 1.1f, 0.8f), blue);
        }

        MakeCube(level.transform, "Reception counter", new Vector3(0, 1, 5), new Vector3(6, 1.5f, 1.1f), dark);
        MakeDeskRow(level.transform, new Vector3(20, 0, -3), 5, floor);
        MakeDeskRow(level.transform, new Vector3(28, 0, 3), 5, floor);
        MakeCube(level.transform, "Control consoles", new Vector3(48, 1, 0), new Vector3(12, 1.2f, 1), dark);
        MakeCube(level.transform, "Electrical switchboard", new Vector3(50, 1, 23), new Vector3(7, 2, 0.3f), blue);
        MakeCube(level.transform, "Kitchen counter", new Vector3(27, 1, 49), new Vector3(8, 1.5f, 1), dark);
        MakeCube(level.transform, "Security monitor desk", new Vector3(50, 1, 49), new Vector3(9, 1.3f, 1), dark);

        MakeDoorMarker(level.transform, "Lobby security door", new Vector3(9, 1.2f, 10), glass);
        MakeDoorMarker(level.transform, "Conference entrance", new Vector3(0, 1.2f, 14), glass);
        MakeDoorMarker(level.transform, "Captain office entrance", new Vector3(27, 1.2f, 15), glass);
        MakeDoorMarker(level.transform, "Security exit door", new Vector3(61, 1.2f, 49), glass);

        AddPlayerAndSystems(new Vector3(0, 1, 2), true);

        AddEnemyPlaceholder(new Vector3(10, 1, 10), new Vector3[]
        {
            new Vector3(8, 0, 8),
            new Vector3(25, 0, 8),
            new Vector3(48, 0, 8),
            new Vector3(10, 0, 30),
            new Vector3(48, 0, 30),
            new Vector3(10, 0, 53),
            new Vector3(50, 0, 53)
        });

        SetLighting(0.20f);

        SaveScene(scene, "ACBA_Chapter1_Blockout.unity");

        EditorUtility.DisplayDialog(
            "Chapter 1 Blockout Created",
            "Created the Chapter 1 tower greybox. Player systems and a Rot3rc AI placeholder have been added. Door markers are visual placeholders. Bake a NavMesh before testing enemy navigation.",
            "OK");
    }

    [MenuItem("ACBA/Build Chapter 2 Office Complex Blockout")]
    public static void BuildChapter2()
    {
        EnsureSceneFolder();

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.DefaultGameObjects,
            NewSceneMode.Single);

        GameObject root = new GameObject("ACBA Office Complex - Chapter 2");

        Material wall = MakeMaterial(new Color(0.43f, 0.44f, 0.46f));
        Material floor = MakeMaterial(new Color(0.22f, 0.23f, 0.25f));
        Material dark = MakeMaterial(new Color(0.045f, 0.055f, 0.07f));
        Material accent = MakeMaterial(new Color(0.035f, 0.22f, 0.48f));
        Material hazard = MakeMaterial(new Color(0.52f, 0.06f, 0.035f));
        Material outdoor = MakeMaterial(new Color(0.10f, 0.16f, 0.12f));

        const float floorHeight = 4.2f;
        const float width = 54f;
        const float depth = 42f;

        BuildFloorPlate(root.transform, "Basement Parking", -floorHeight, width, depth, floor);

        MakeCube(root.transform, "Parking basement back wall",
            new Vector3(0, -floorHeight + 2, 21),
            new Vector3(width, 4, 0.5f), wall);

        MakeCube(root.transform, "Parking basement left wall",
            new Vector3(-27, -floorHeight + 2, 0),
            new Vector3(0.5f, 4, depth), wall);

        MakeCube(root.transform, "Parking basement right wall",
            new Vector3(27, -floorHeight + 2, 0),
            new Vector3(0.5f, 4, depth), wall);

        for (int i = 0; i < 6; i++)
        {
            float x = -20 + i * 8;

            MakeCube(root.transform, "Parking bay line " + (i + 1),
                new Vector3(x, -floorHeight + 0.03f, 0),
                new Vector3(0.08f, 0.04f, 30), hazard);

            MakeCube(root.transform, "Parked car placeholder " + (i + 1),
                new Vector3(x + 2, -floorHeight + 0.65f, 7 + (i % 2) * 10),
                new Vector3(2.2f, 1.3f, 4.2f), dark);
        }

        MakeCube(root.transform, "Basement vehicle exit",
            new Vector3(0, -floorHeight + 1.5f, -20.5f),
            new Vector3(8, 3, 0.4f), accent);

        string[] floorNames =
        {
            "Floor 1 - Lobby and Security",
            "Floor 2 - Offices and Meeting Rooms",
            "Floor 3 - Management and Conference",
            "Floor 4 - IT, Servers and Storage",
            "Floor 5 - Executive and Restricted"
        };

        for (int f = 0; f < 5; f++)
        {
            float y = f * floorHeight;

            BuildFloorPlate(root.transform, floorNames[f], y, width, depth, floor);

            MakeCube(root.transform, "F" + (f + 1) + " north wall",
                new Vector3(0, y + 2, 21),
                new Vector3(width, 4, 0.5f), wall);

            MakeCube(root.transform, "F" + (f + 1) + " west wall",
                new Vector3(-27, y + 2, 0),
                new Vector3(0.5f, 4, depth), wall);

            MakeCube(root.transform, "F" + (f + 1) + " east wall",
                new Vector3(27, y + 2, 0),
                new Vector3(0.5f, 4, depth), wall);

            if (f == 0)
            {
                MakeCube(root.transform, "Lobby front wall left",
                    new Vector3(-18, y + 2, -21),
                    new Vector3(18, 4, 0.5f), wall);

                MakeCube(root.transform, "Lobby front wall right",
                    new Vector3(18, y + 2, -21),
                    new Vector3(18, 4, 0.5f), wall);

                MakeCube(root.transform, "Lobby entrance header",
                    new Vector3(0, y + 3.6f, -21),
                    new Vector3(18, 0.8f, 0.5f), wall);
            }
            else
            {
                MakeCube(root.transform, "F" + (f + 1) + " south wall",
                    new Vector3(0, y + 2, -21),
                    new Vector3(width, 4, 0.5f), wall);
            }

            MakeCube(root.transform, "F" + (f + 1) + " central corridor floor marking",
                new Vector3(0, y + 0.025f, 0),
                new Vector3(4, 0.05f, 39), accent);

            MakeCube(root.transform, "F" + (f + 1) + " west office partition",
                new Vector3(-14, y + 1.5f, 0),
                new Vector3(0.25f, 3, 28), wall);

            MakeCube(root.transform, "F" + (f + 1) + " east office partition",
                new Vector3(14, y + 1.5f, 0),
                new Vector3(0.25f, 3, 28), wall);

            MakeCube(root.transform, floorNames[f] + " reception or department counter",
                new Vector3(f % 2 == 0 ? -20 : 20, y + 0.8f, -12),
                new Vector3(8, 1.4f, 1.2f), dark);

            for (int d = 0; d < 4; d++)
            {
                float x = (d < 2) ? -20 : 20;
                float z = (d % 2 == 0) ? -5 : 10;

                MakeDeskRow(root.transform, new Vector3(x, y, z), 3, dark);
            }

            string zoneName =
                f == 0 ? "Reception and Security" :
                f == 1 ? "Office and Meeting Rooms" :
                f == 2 ? "Management and Conference" :
                f == 3 ? "IT Department and Server Rooms" :
                "Executive and Restricted Offices";

            MakeCube(root.transform, "F" + (f + 1) + " " + zoneName + " sign",
                new Vector3(0, y + 2.7f, 18),
                new Vector3(9, 0.5f, 0.2f), hazard);

            for (int e = 0; e < 3; e++)
            {
                float x = -8 + e * 8;

                string elevatorName =
                    e == 0 ? "A" : e == 1 ? "B" : "C";

                MakeCube(root.transform, "F" + (f + 1) + " Elevator " + elevatorName + " shaft",
                    new Vector3(x, y + 2, 16),
                    new Vector3(3.2f, 4, 3.2f), dark);

                MakeCube(root.transform, "F" + (f + 1) + " Elevator " + elevatorName + " doors",
                    new Vector3(x, y + 1.4f, 14.35f),
                    new Vector3(2.6f, 2.8f, 0.15f), accent);

                MakeCube(root.transform, "F" + (f + 1) + " Elevator " + elevatorName + " call panel",
                    new Vector3(x + 2, y + 1.3f, 14.1f),
                    new Vector3(0.25f, 0.8f, 0.12f), hazard);
            }

            MakeCube(root.transform, "F" + (f + 1) + " stairwell landing",
                new Vector3(23, y + 0.15f, -14),
                new Vector3(6, 0.3f, 8), dark);

            for (int s = 0; s < 6; s++)
            {
                MakeCube(root.transform, "F" + (f + 1) + " stair step " + (s + 1),
                    new Vector3(23, y + 0.25f + s * 0.22f, -17 + s * 0.65f),
                    new Vector3(3, 0.25f, 0.8f), wall);
            }
        }

        MakeCube(root.transform, "Outdoor courtyard ground",
            new Vector3(0, -0.12f, -34),
            new Vector3(60, 0.2f, 24), outdoor);

        MakeCube(root.transform, "Courtyard hedge left",
            new Vector3(-20, 0.8f, -34),
            new Vector3(7, 1.6f, 2), outdoor);

        MakeCube(root.transform, "Courtyard hedge right",
            new Vector3(20, 0.8f, -34),
            new Vector3(7, 1.6f, 2), outdoor);

        MakeCube(root.transform, "Courtyard parked car placeholder",
            new Vector3(8, 0.7f, -35),
            new Vector3(2.4f, 1.4f, 4.5f), dark);

        MakeCube(root.transform, "Elevator core marker A",
            new Vector3(-8, 10.5f, 16),
            new Vector3(3.4f, 21, 3.4f), dark);

        MakeCube(root.transform, "Elevator core marker B",
            new Vector3(0, 10.5f, 16),
            new Vector3(3.4f, 21, 3.4f), dark);

        MakeCube(root.transform, "Elevator core marker C",
            new Vector3(8, 10.5f, 16),
            new Vector3(3.4f, 21, 3.4f), dark);

        // Chapter 2 receives its ending and security alarm systems.
        AddPlayerAndSystems(new Vector3(0, 1, -12), true, true);

        AddEnemyPlaceholder(new Vector3(10, 1, 5), new Vector3[]
        {
            new Vector3(-20, 0, -5),
            new Vector3(-8, 0, 0),
            new Vector3(8, 0, 0),
            new Vector3(20, 0, 10),
            new Vector3(0, 4.2f, 0),
            new Vector3(0, 8.4f, 0),
            new Vector3(0, 12.6f, 0),
            new Vector3(0, 16.8f, 0)
        });

        SetLighting(0.12f);

        SaveScene(scene, "ACBA_Chapter2_OfficeComplex_Blockout.unity");

        EditorUtility.DisplayDialog(
            "Chapter 2 Blockout Created",
            "Created the five-floor office-complex greybox with basement parking, courtyard, elevator placeholders, stairwell placeholders, player systems, ending system and security alarm. Elevator, stair, door and escape logic still needs implementation.",
            "OK");
    }

    static void EnsureSceneFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ACBA"))
            AssetDatabase.CreateFolder("Assets", "ACBA");

        if (!AssetDatabase.IsValidFolder(SceneFolder))
            AssetDatabase.CreateFolder("Assets/ACBA", "Scenes");
    }

    static void SaveScene(Scene scene, string fileName)
    {
        EditorSceneManager.SaveScene(
            scene,
            SceneFolder + "/" + fileName);

        AssetDatabase.SaveAssets();
    }

    static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");

        Material material = new Material(shader);
        material.color = color;

        return material;
    }

    static void MakeCube(
        Transform parent,
        string name,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

        cube.name = name;
        cube.transform.SetParent(parent);
        cube.transform.position = position;
        cube.transform.localScale = scale;

        Renderer renderer = cube.GetComponent<Renderer>();

        if (renderer != null)
            renderer.sharedMaterial = material;
    }

    static void MakeRoom(
        Transform parent,
        string name,
        Vector3 origin,
        Vector2 size,
        Material wall,
        Material floor)
    {
        GameObject room = new GameObject(name);
        room.transform.SetParent(parent);
        room.transform.position = origin;

        MakeCube(room.transform, "Floor",
            new Vector3(0, -0.15f, 0),
            new Vector3(size.x, 0.3f, size.y), floor);

        MakeCube(room.transform, "North wall",
            new Vector3(0, 2.5f, size.y / 2),
            new Vector3(size.x, 5, 0.35f), wall);

        MakeCube(room.transform, "South wall",
            new Vector3(0, 2.5f, -size.y / 2),
            new Vector3(size.x, 5, 0.35f), wall);

        MakeCube(room.transform, "West wall upper",
            new Vector3(-size.x / 2, 2.5f, 3),
            new Vector3(0.35f, 5, size.y - 6), wall);

        MakeCube(room.transform, "East wall upper",
            new Vector3(size.x / 2, 2.5f, 3),
            new Vector3(0.35f, 5, size.y - 6), wall);

        MakeCube(room.transform, "Ceiling",
            new Vector3(0, 5.1f, 0),
            new Vector3(size.x, 0.2f, size.y), wall);

        GameObject label = new GameObject("Room label - " + name);
        label.transform.SetParent(room.transform);
        label.transform.localPosition = new Vector3(0, 5.6f, 0);
    }

    static void BuildFloorPlate(
        Transform parent,
        string name,
        float y,
        float width,
        float depth,
        Material floor)
    {
        MakeCube(parent, name + " floor slab",
            new Vector3(0, y - 0.15f, 0),
            new Vector3(width, 0.3f, depth), floor);
    }

    static void MakeDeskRow(
        Transform parent,
        Vector3 start,
        int count,
        Material material)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 p = start + new Vector3(i * 2.2f, 0.75f, 0);

            MakeCube(parent, "Desk " + (i + 1),
                p, new Vector3(1.8f, 0.15f, 1.1f), material);

            MakeCube(parent, "Desk leg " + (i + 1),
                p + new Vector3(0, -0.42f, 0),
                new Vector3(0.12f, 0.8f, 0.12f), material);
        }
    }

    static void MakeDoorMarker(
        Transform parent,
        string name,
        Vector3 position,
        Material material)
    {
        MakeCube(parent, name + " - placeholder door",
            position, new Vector3(1.6f, 2.4f, 0.18f), material);
    }

    static void AddPlayerAndSystems(
        Vector3 spawn,
        bool addFlashlight,
        bool addChapter2EndingSystems = false)
    {
        GameObject player = new GameObject("Player");

        player.tag = "Player";
        player.transform.position = spawn;

        CharacterController characterController =
            player.AddComponent<CharacterController>();

        characterController.height = 1.8f;
        characterController.radius = 0.32f;
        characterController.center = new Vector3(0, 0.9f, 0);

        player.AddComponent<ACBAPlayerController>();
        player.AddComponent<ACBAInteraction>();
        player.AddComponent<ACBAPlayerCaught>();
        player.AddComponent<ACBAHealthSystem>();

        // Player gameplay systems.
        player.AddComponent<ACBAHealthSystem>();
        player.AddComponent<ACBAInventory>();
        player.AddComponent<ACBAClipboard>();
        player.AddComponent<ACBAPlayerTablet>();

        GameObject cameraObject = new GameObject("Player Camera");

        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition =
            new Vector3(0, 1.55f, 0);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 75;

        cameraObject.AddComponent<AudioListener>();

        player.GetComponent<ACBAPlayerController>().cameraPivot =
            cameraObject.transform;

        player.GetComponent<ACBAInteraction>().viewCamera = camera;

        if (addFlashlight)
        {
            GameObject lamp = new GameObject("Flashlight");

            lamp.transform.SetParent(cameraObject.transform);
            lamp.transform.localPosition =
                new Vector3(0.25f, -0.2f, 0.35f);

            Light light = lamp.AddComponent<Light>();

            light.type = LightType.Spot;
            light.range = 22;
            light.spotAngle = 55;

            lamp.AddComponent<ACBAFlashlight>().beam = light;
        }

        GameObject systems = new GameObject("Game Systems");

        systems.AddComponent<ACBATaskSystem>();
        systems.AddComponent<ACBAGameFlow>();

        // Only Chapter 2 receives these systems.
        if (addChapter2EndingSystems)
        {
            systems.AddComponent<ACBAEndingSystem>();
            systems.AddComponent<ACBASecurityAlarm>();
        }
    }

    static void AddEnemyPlaceholder(
        Vector3 spawn,
        Vector3[] patrolPositions)
    {
        GameObject enemy =
            GameObject.CreatePrimitive(PrimitiveType.Capsule);

        enemy.name =
            "Rot3rc - AI placeholder (replace with character model)";

        enemy.transform.position = spawn;

        enemy.AddComponent<NavMeshAgent>();

        ACBARot3rcAI ai = enemy.AddComponent<ACBARot3rcAI>();

        GameObject patrolRoot =
            new GameObject("Rot3rc Patrol Points");

        ai.patrolPoints =
            new Transform[patrolPositions.Length];

        for (int i = 0; i < patrolPositions.Length; i++)
        {
            GameObject point =
                new GameObject("Patrol Point " + (i + 1));

            point.transform.SetParent(patrolRoot.transform);
            point.transform.position = patrolPositions[i];

            ai.patrolPoints[i] = point.transform;
        }
    }

    static void SetLighting(float ambient)
    {
        GameObject sun = GameObject.Find("Directional Light");

        if (sun != null)
        {
            sun.transform.rotation =
                Quaternion.Euler(45, -30, 0);

            Light light = sun.GetComponent<Light>();

            if (light != null)
                light.intensity = 0.65f;
        }

        RenderSettings.ambientLight =
            new Color(ambient, ambient, ambient);
    }
}
#endif
