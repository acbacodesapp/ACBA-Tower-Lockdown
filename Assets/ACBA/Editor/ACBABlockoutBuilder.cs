#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ACBA;

public static class ACBABlockoutBuilder
{
    const string Root = "Assets/ACBA/Scenes";
    [MenuItem("ACBA/Build Chapter 1 Interior Blockout")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets/ACBA", "Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
        var level=new GameObject("ACBA Tower — Chapter 1 Blockout");
        Material stone=Mat(new Color(.62f,.57f,.48f)); Material wood=Mat(new Color(.28f,.19f,.12f)); Material dark=Mat(new Color(.07f,.075f,.085f)); Material blue=Mat(new Color(.03f,.38f,.78f)); Material red=Mat(new Color(.65f,.04f,.035f)); Material green=Mat(new Color(.08f,.48f,.16f));
        Room(level.transform,"Lobby & Reception",new Vector3(0,0,0),new Vector3(18,5,16),stone,wood);
        Room(level.transform,"Main Office",new Vector3(23,0,0),new Vector3(20,5,16),stone,wood);
        Room(level.transform,"Computer / Control Room",new Vector3(48,0,0),new Vector3(20,5,16),stone,wood);
        Room(level.transform,"Conference Room",new Vector3(0,0,23),new Vector3(22,5,18),stone,wood);
        Room(level.transform,"Captain's Office",new Vector3(27,0,23),new Vector3(18,5,16),stone,wood);
        Room(level.transform,"Electrical Room",new Vector3(50,0,23),new Vector3(16,5,16),stone,wood);
        Room(level.transform,"Reactor / Machinery",new Vector3(0,0,49),new Vector3(22,5,18),stone,dark);
        Room(level.transform,"Kitchen & Staff Area",new Vector3(27,0,49),new Vector3(18,5,16),stone,wood);
        Room(level.transform,"Security & Exit Corridor",new Vector3(50,0,49),new Vector3(22,5,18),stone,wood);
        // Connective corridor strip and clearly marked route colour accents from the supplied screenshots.
        Cube(level.transform,"Main connecting corridor",new Vector3(25,0,10),new Vector3(72,.2f,3),wood);
        Cube(level.transform,"Red carpet route",new Vector3(50,.13f,51),new Vector3(18,.08f,1.4f),red);
        Cube(level.transform,"Green carpet route",new Vector3(50,.14f,53),new Vector3(18,.08f,1.4f),green);
        Cube(level.transform,"Blue conference chairs",new Vector3(-3,.7f,25),new Vector3(1.1f,1.4f,1.1f),blue);
        // Simple meeting table and office desks for first-pass scale/layout only.
        Cube(level.transform,"Conference table",new Vector3(0,.9f,23),new Vector3(10,.25f,2.2f),wood);
        for(int i=0;i<6;i++) Cube(level.transform,"Meeting chair",new Vector3(-4.5f+i*1.8f,.55f,20.7f),new Vector3(.8f,1.1f,.8f),blue);
        Cube(level.transform,"Reception counter",new Vector3(0,1,5),new Vector3(6,1.5f,1.1f),dark);
        Cube(level.transform,"Control consoles",new Vector3(48,1,0),new Vector3(12,1.2f,1),dark);
        Cube(level.transform,"Electrical switchboard",new Vector3(50,1,23),new Vector3(7,2,.3f),blue);
        // Player
        var player=new GameObject("Player"); player.tag="Player"; player.transform.position=new Vector3(0,1,2); var cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0); player.AddComponent<ACBAPlayerController>(); player.AddComponent<ACBAInteraction>(); player.AddComponent<ACBAPlayerCaught>();
        var cam=new GameObject("Player Camera"); cam.transform.SetParent(player.transform); cam.transform.localPosition=new Vector3(0,1.55f,0); var camera=cam.AddComponent<Camera>(); camera.fieldOfView=75; cam.AddComponent<AudioListener>();
        var controller=player.GetComponent<ACBAPlayerController>(); controller.cameraPivot=cam.transform; var interaction=player.GetComponent<ACBAInteraction>(); interaction.viewCamera=camera;
        var lamp=new GameObject("Flashlight"); lamp.transform.SetParent(cam.transform); lamp.transform.localPosition=new Vector3(.25f,-.2f,.35f); var light=lamp.AddComponent<Light>(); light.type=LightType.Spot; light.range=22; light.spotAngle=55; lamp.AddComponent<ACBAFlashlight>().beam=light;
        // Task/flow systems
        var systems=new GameObject("Game Systems"); systems.AddComponent<ACBATaskSystem>(); systems.AddComponent<ACBAGameFlow>();
        // Rot3rc placeholder: replace model with supplied avatar; NavMesh must be baked after opening the scene.
        var enemy=GameObject.CreatePrimitive(PrimitiveType.Capsule); enemy.name="Rot3rc — AI placeholder (replace with character model)"; enemy.transform.position=new Vector3(10,1,10); enemy.AddComponent<NavMeshAgent>(); var ai=enemy.AddComponent<ACBARot3rcAI>();
        var patrolRoot=new GameObject("Rot3rc Patrol Points");
        Vector3[] pts={new Vector3(8,0,8),new Vector3(25,0,8),new Vector3(48,0,8),new Vector3(10,0,30),new Vector3(48,0,30),new Vector3(10,0,53),new Vector3(50,0,53)};
        ai.patrolPoints=new Transform[pts.Length]; for(int i=0;i<pts.Length;i++){var p=new GameObject("Patrol Point "+(i+1));p.transform.SetParent(patrolRoot.transform);p.transform.position=pts[i];ai.patrolPoints[i]=p.transform;}
        // Directional and ambient light
        var sun=GameObject.Find("Directional Light"); if(sun){sun.transform.rotation=Quaternion.Euler(45,-30,0);sun.GetComponent<Light>().intensity=.65f;}
        RenderSettings.ambientLight=new Color(.42f,.42f,.42f);
        EditorSceneManager.SaveScene(scene,Root+"/ACBA_Chapter1_Blockout.unity"); AssetDatabase.SaveAssets();
        Selection.activeGameObject=level;
        EditorUtility.DisplayDialog("ACBA Blockout Created","Created a first-pass tower blockout using the room types visible in your reference screenshots. It is not a final measured reconstruction yet. Bake a NavMesh before testing Rot3rc.","OK");
    }
    static Material Mat(Color c){var m=new Material(Shader.Find("Standard"));m.color=c;return m;}
    static void Cube(Transform parent,string name,Vector3 pos,Vector3 scale,Material mat){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent);g.transform.position=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;}
    static void Room(Transform parent,string name,Vector3 origin,Vector3 size,Material wall,Material floor)
    {
        var root=new GameObject(name);root.transform.SetParent(parent);root.transform.position=origin;
        Cube(root.transform,"Floor",new Vector3(0,-.15f,0),new Vector3(size.x,.3f,size.z),floor);
        Cube(root.transform,"North wall",new Vector3(0,size.y/2,size.z/2),new Vector3(size.x,size.y,.35f),wall);
        Cube(root.transform,"South wall",new Vector3(0,size.y/2,-size.z/2),new Vector3(size.x,size.y,.35f),wall);
        Cube(root.transform,"West wall",new Vector3(-size.x/2,size.y/2,0),new Vector3(.35f,size.y,size.z),wall);
        Cube(root.transform,"East wall",new Vector3(size.x/2,size.y/2,0),new Vector3(.35f,size.y,size.z),wall);
        Cube(root.transform,"Ceiling",new Vector3(0,size.y,0),new Vector3(size.x,.25f,size.z),wall);
        var label=new GameObject("Room label — " + name);label.transform.SetParent(root.transform);label.transform.localPosition=new Vector3(0,size.y+.4f,0);
    }
}
#endif
