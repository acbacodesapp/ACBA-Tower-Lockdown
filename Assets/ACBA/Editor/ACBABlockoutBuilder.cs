#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.IO;
using ACBA;

public static class ACBABlockoutBuilder
{
    const string Folder = "Assets/ACBA/Scenes";
    static Material wall, floor, dark, blue, red;
    static Transform root;

    [MenuItem("ACBA/Build Chapter 1 Interior Blockout")]
    public static void BuildChapter1()
    {
        Begin("ACBA Tower - Chapter 1");
        Room("Lobby and Reception", 0, 0, 18, 16);
        Room("Main Office", 23, 0, 20, 16);
        Room("Computer and Control Room", 48, 0, 20, 16);
        Room("Conference Room", 0, 23, 22, 18);
        Room("Captain's Office", 27, 23, 18, 16);
        Room("Electrical Room", 50, 23, 16, 16);
        Room("Reactor and Machinery", 0, 49, 22, 18);
        Room("Kitchen and Staff Area", 27, 49, 18, 16);
        Room("Security and Exit", 50, 49, 22, 18);
        Box("Central corridor", new Vector3(25,-.12f,10), new Vector3(72,.2f,4), floor);
        Box("Cross corridor", new Vector3(36,-.12f,35), new Vector3(4,.2f,54), floor);
        Box("South corridor", new Vector3(25,-.12f,49), new Vector3(50,.2f,4), floor);
        Box("Reception counter", new Vector3(0,1,5), new Vector3(6,1.5f,1.1f), dark);
        Desks(20, -3, 5); Desks(20, 3, 5);
        Box("Conference table", new Vector3(0,.9f,23), new Vector3(10,.25f,2.2f), dark);
        for(int i=0;i<8;i++) Box("Meeting chair", new Vector3(-4.8f+i*1.35f,.55f,20.7f), new Vector3(.8f,1.1f,.8f), blue);
        Box("Control consoles", new Vector3(48,1,0), new Vector3(12,1.2f,1), dark);
        Box("Electrical switchboard", new Vector3(50,1,23), new Vector3(7,2,.3f), blue);
        Box("Kitchen counter", new Vector3(27,1,49), new Vector3(8,1.5f,1), dark);
        Box("Security desk", new Vector3(50,1,49), new Vector3(9,1.3f,1), dark);
        Box("Red route", new Vector3(50,.025f,51), new Vector3(18,.03f,1), red, false);
        Box("Blue route", new Vector3(50,.025f,53), new Vector3(18,.03f,1), blue, false);
        Mark("Lobby security door", 9, 10); Mark("Conference entrance", 0, 14);
        Mark("Captain office entrance", 27, 15); Mark("Security exit", 61, 49);
        Player(new Vector3(0,1,2));
        Enemy(new Vector3(10,1,10), new Vector3[]{new Vector3(8,0,8),new Vector3(25,0,8),new Vector3(48,0,8),new Vector3(10,0,30),new Vector3(48,0,30),new Vector3(10,0,53),new Vector3(50,0,53)});
        Finish("ACBA_Chapter1_Blockout.unity", .20f);
    }

    [MenuItem("ACBA/Build Chapter 2 Office Complex Blockout")]
    public static void BuildChapter2()
    {
        Begin("ACBA Office Complex - Chapter 2");
        const float h=4.2f;
        Box("Basement parking",new Vector3(0,-h-.15f,0),new Vector3(54,.3f,42),floor);
        for(int i=0;i<6;i++) Box("Parked car placeholder",new Vector3(-18+i*8,-h+.65f,7+(i%2)*10),new Vector3(2.2f,1.3f,4.2f),dark);
        string[] names={"Lobby and Security","Offices and Meeting Rooms","Management and Conference","IT Servers and Storage","Executive and Restricted"};
        for(int f=0;f<5;f++)
        {
            float y=f*h;
            Box("Floor "+(f+1)+" - "+names[f],new Vector3(0,y-.15f,0),new Vector3(54,.3f,42),floor);
            Box("North wall",new Vector3(0,y+2,21),new Vector3(54,4,.5f),wall);
            Box("West wall",new Vector3(-27,y+2,0),new Vector3(.5f,4,42),wall);
            Box("East wall",new Vector3(27,y+2,0),new Vector3(.5f,4,42),wall);
            if(f==0) {
                Box("Entrance left",new Vector3(-18,y+2,-21),new Vector3(18,4,.5f),wall);
                Box("Entrance right",new Vector3(18,y+2,-21),new Vector3(18,4,.5f),wall);
            } else Box("South wall",new Vector3(0,y+2,-21),new Vector3(54,4,.5f),wall);
            // Partition gaps allow walking between the corridor and offices.
            for(int side=-1;side<=1;side+=2)
                Box("Office partition",new Vector3(side*14,y+1.5f,4),new Vector3(.25f,3,20),wall);
            Box("Department counter",new Vector3(f%2==0?-20:20,y+.8f,-12),new Vector3(8,1.4f,1.2f),dark);
            for(int e=0;e<3;e++) {
                float x=-8+e*8;
                Box("Elevator shaft "+(e+1),new Vector3(x,y+2,18),new Vector3(3.2f,4,3.2f),dark);
                Box("Elevator door marker",new Vector3(x,y+1.4f,16.3f),new Vector3(2.6f,2.8f,.15f),blue);
            }
            for(int s=0;s<6;s++) Box("Stair placeholder",new Vector3(23,y+.25f+s*.22f,-17+s*.65f),new Vector3(3,.25f,.8f),wall);
            for(int side=-1;side<=1;side+=2)
                for(int d=0;d<3;d++) Box("Office desk",new Vector3(side*20,y+.75f,-5+d*5),new Vector3(3,.15f,1.2f),dark);
        }
        Box("Courtyard",new Vector3(0,-.15f,-34),new Vector3(60,.3f,24),floor);
        Box("Courtyard car placeholder",new Vector3(8,.7f,-35),new Vector3(2.4f,1.4f,4.5f),dark);
        Player(new Vector3(0,1,-12));
        Enemy(new Vector3(10,1,5),new Vector3[]{new Vector3(-20,0,-5),new Vector3(-8,0,0),new Vector3(8,0,0),new Vector3(20,0,10)});
        Finish("ACBA_Chapter2_OfficeComplex_Blockout.unity", .12f);
    }

    static void Begin(string name)
    {
        if(!AssetDatabase.IsValidFolder("Assets/ACBA")) AssetDatabase.CreateFolder("Assets","ACBA");
        if(!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/ACBA","Scenes");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        root=new GameObject(name).transform;
        wall=Mat(new Color(.42f,.43f,.45f)); floor=Mat(new Color(.25f,.22f,.19f));
        dark=Mat(new Color(.055f,.06f,.075f)); blue=Mat(new Color(.035f,.22f,.48f)); red=Mat(new Color(.48f,.035f,.025f));
        var light=new GameObject("Directional Light").AddComponent<Light>();
        light.type=LightType.Directional; light.intensity=.65f; light.transform.rotation=Quaternion.Euler(45,-30,0);
    }
    static Material Mat(Color c)
    {
        var shader=Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Diffuse");
        var m=new Material(shader); m.color=c; return m;
    }
    static void Box(string name,Vector3 p,Vector3 size,Material mat,bool navigation=true)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube); o.name=name;
        o.transform.SetParent(root); o.transform.position=p; o.transform.localScale=size;
        o.GetComponent<Renderer>().sharedMaterial=mat;
        if(navigation) GameObjectUtility.SetStaticEditorFlags(o,StaticEditorFlags.NavigationStatic);
    }
    static void Room(string name,float x,float z,float w,float d)
    {
        Box(name+" floor",new Vector3(x,-.15f,z),new Vector3(w,.3f,d),floor);
        // Leave a 3 m opening in each wall for connecting corridors.
        for(int side=-1;side<=1;side+=2) {
            float a=(w-3)/2, b=(d-3)/2;
            Box(name+" wall",new Vector3(x+side*(w+3)/4,2.5f,z+side*d/2),new Vector3(a,5,.35f),wall);
            Box(name+" wall",new Vector3(x-side*(w+3)/4,2.5f,z+side*d/2),new Vector3(a,5,.35f),wall);
            Box(name+" wall",new Vector3(x+side*w/2,2.5f,z+(d+3)/4),new Vector3(.35f,5,b),wall);
            Box(name+" wall",new Vector3(x+side*w/2,2.5f,z-(d+3)/4),new Vector3(.35f,5,b),wall);
        }
        Box(name+" ceiling",new Vector3(x,5.1f,z),new Vector3(w,.2f,d),wall,false);
    }
    static void Desks(float x,float z,int count) { for(int i=0;i<count;i++) Box("Desk",new Vector3(x+i*2.2f,.75f,z),new Vector3(1.8f,.15f,1.1f),floor); }
    static void Mark(string n,float x,float z) { var o=new GameObject(n+" marker"); o.transform.SetParent(root); o.transform.position=new Vector3(x,0,z); }
    static void Player(Vector3 p)
    {
        var o=new GameObject("Player"); o.tag="Player"; o.transform.position=p;
        var cc=o.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0);
        var controller=o.AddComponent<ACBAPlayerController>(); var interaction=o.AddComponent<ACBAInteraction>();
        o.AddComponent<ACBAPlayerCaught>(); o.AddComponent<ACBAHealthSystem>(); o.AddComponent<ACBAInventory>(); o.AddComponent<ACBAClipboard>(); o.AddComponent<ACBAPlayerTablet>();
        var cam=new GameObject("Player Camera"); cam.transform.SetParent(o.transform,false); cam.transform.localPosition=new Vector3(0,1.55f,0);
        var camera=cam.AddComponent<Camera>(); camera.fieldOfView=75; cam.AddComponent<AudioListener>();
        controller.cameraPivot=cam.transform; interaction.viewCamera=camera;
        var lamp=new GameObject("Flashlight"); lamp.transform.SetParent(cam.transform,false); lamp.transform.localPosition=new Vector3(.25f,-.2f,.35f);
        var light=lamp.AddComponent<Light>(); light.type=LightType.Spot; light.range=22; light.spotAngle=55;
        lamp.AddComponent<ACBAFlashlight>().beam=light;
        var systems=new GameObject("Game Systems"); systems.AddComponent<ACBATaskSystem>(); systems.AddComponent<ACBAGameFlow>();
        var ending=systems.AddComponent<ACBAEndingSystem>(); var alarm=systems.AddComponent<ACBASecurityAlarm>(); alarm.endingSystem=ending;
    }
    static void Enemy(Vector3 p,Vector3[] points)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Capsule); o.name="Rot3rc placeholder"; o.transform.position=p;
        o.AddComponent<NavMeshAgent>(); var ai=o.AddComponent<ACBARot3rcAI>();
        ai.patrolPoints=new Transform[points.Length]; var parent=new GameObject("Patrol Points");
        for(int i=0;i<points.Length;i++) { var pt=new GameObject("Patrol "+i); pt.transform.SetParent(parent.transform); pt.transform.position=points[i]; ai.patrolPoints[i]=pt.transform; }
    }
    static void Finish(string file,float ambient)
    {
        RenderSettings.ambientLight=new Color(ambient,ambient,ambient);
        // Bake a standalone NavMeshData asset without requiring AI Navigation package.
        var sources=new List<NavMeshBuildSource>(); var markups=new List<NavMeshBuildMarkup>();
        NavMeshBuilder.CollectSources(root,~0,NavMeshCollectGeometry.PhysicsColliders,0,markups,sources);
        // Exclude ceilings and visual route markers from the bake.
        sources.RemoveAll(s=>s.component!=null && s.component.name.Contains("ceiling"));
        var settings=NavMesh.GetSettingsByID(0);
        var bounds=new Bounds(new Vector3(20,8,20),new Vector3(180,60,180));
        var data=NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);
        if(data==null) throw new System.Exception("NavMesh bake failed");
        string path=Folder+"/"+Path.GetFileNameWithoutExtension(file)+"_NavMesh.asset";
        AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(data,path);
        var holder=new GameObject("Baked NavMesh"); holder.AddComponent<ACBANavMeshLoader>().data=data;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),Folder+"/"+file)) throw new System.Exception("Scene save failed");
        AssetDatabase.SaveAssets();
    }
}
#endif
