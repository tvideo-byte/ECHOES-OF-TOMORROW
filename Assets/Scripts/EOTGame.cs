using System.Collections.Generic;
using UnityEngine;

public class EOTGame : MonoBehaviour
{
    public static EOTGame Instance;
    public Transform player;
    public Camera gameCamera;
    public float echoEnergy = 100f;
    public int memoriesFound;
    public string status = "THE WORLD REMEMBERS.";
    private readonly List<EOTMemoryNode> memories = new List<EOTMemoryNode>();

    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
    }

    private void Start()
    {
        BuildWorld();
    }

    private Material Mat(Color c, float metallic = 0f, float smooth = 0.25f)
    {
        Shader s = Shader.Find("Standard");
        Material m = new Material(s);
        m.color = c;
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Glossiness", smooth);
        return m;
    }

    private GameObject Cube(string n, Vector3 p, Vector3 scale, Material m)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = n;
        o.transform.position = p;
        o.transform.localScale = scale;
        if (m != null) o.GetComponent<Renderer>().material = m;
        return o;
    }

    private void BuildWorld()
    {
        Material asphalt = Mat(new Color(.105f,.12f,.14f));
        Material concrete = Mat(new Color(.25f,.29f,.31f));
        Material darkGlass = Mat(new Color(.035f,.12f,.16f), .7f, .8f);
        Material rust = Mat(new Color(.29f,.17f,.12f), .25f);
        Material moss = Mat(new Color(.12f,.22f,.15f));
        Material cyan = Mat(new Color(.08f,.65f,.78f), .25f, .8f);
        Material warm = Mat(new Color(.95f,.48f,.16f), .1f, .6f);

        Cube("Meridian ground", new Vector3(0,-.6f,0), new Vector3(180,1,180), asphalt);
        for (int i=0;i<13;i++)
        {
            for (int j=0;j<13;j++)
            {
                if (i==6 || j==6) continue;
                float x=(i-6)*12f, z=(j-6)*12f;
                float h=Random.Range(7f,25f);
                GameObject b=Cube("Abandoned tower",new Vector3(x,h*.5f,z),
                    new Vector3(Random.Range(6f,9f),h,Random.Range(6f,9f)),
                    Random.value>.25f?concrete:darkGlass);
                b.transform.rotation=Quaternion.Euler(0,Random.Range(-3f,3f),0);
                for(int k=0;k<3;k++)
                {
                    Cube("Broken facade panel",new Vector3(x+Random.Range(-3f,3f),Random.Range(2f,h),z-4.56f),
                        new Vector3(Random.Range(.5f,1.4f),Random.Range(.7f,2f),.08f),darkGlass);
                }
                if(Random.value>.45f)
                    Cube("Overgrowth",new Vector3(x+Random.Range(-4f,4f),.35f,z+Random.Range(-4f,4f)),
                        new Vector3(2f,.7f,2f),moss);
            }
        }

        // A broken boulevard, transit trench and distant signal mast.
        Cube("Central boulevard",new Vector3(0,-.03f,0),new Vector3(9,.08f,180),Mat(new Color(.07f,.08f,.09f)));
        for(int z=-70;z<=70;z+=12)
            Cube("Road marker",new Vector3(0,.03f,z),new Vector3(.18f,.03f,4f),warm);
        Cube("Transit trench",new Vector3(30,-2f,0),new Vector3(8,3f,150),Mat(new Color(.025f,.04f,.05f)));
        Cube("Signal mast",new Vector3(0,22,72),new Vector3(1.2f,44,1.2f),rust);
        GameObject beacon=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        beacon.name="Distant signal";
        beacon.transform.position=new Vector3(0,45,72);
        beacon.transform.localScale=Vector3.one*3;
        beacon.GetComponent<Renderer>().material=cyan;
        Light beaconLight=beacon.AddComponent<Light>();
        beaconLight.type=LightType.Point; beaconLight.range=38; beaconLight.intensity=3; beaconLight.color=cyan.color;

        // Research Facility 07 — starting location.
        Cube("Facility 07 shell",new Vector3(0,2, -18),new Vector3(18,5,12),concrete);
        Cube("Facility entrance",new Vector3(0,1,-11.9f),new Vector3(4,3,.2f),darkGlass);
        Cube("Facility sign",new Vector3(0,4.8f,-11.7f),new Vector3(5,.5f,.2f),cyan);

        GameObject p=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name="Explorer";
        p.transform.position=new Vector3(0,1.2f,-28);
        p.GetComponent<Renderer>().material=Mat(new Color(.16f,.2f,.23f),.2f);
        CapsuleCollider old=p.GetComponent<CapsuleCollider>();
        Destroy(old);
        CharacterController cc=p.AddComponent<CharacterController>();
        cc.height=1.8f; cc.radius=.38f; cc.center=new Vector3(0,0,0);
        EOTExplorer controller=p.AddComponent<EOTExplorer>();
        player=p.transform;

        GameObject cam=new GameObject("Third Person Camera");
        gameCamera=cam.AddComponent<Camera>();
        gameCamera.fieldOfView=65;
        cam.tag="MainCamera";
        EOTCamera follow=cam.AddComponent<EOTCamera>();
        follow.target=p.transform;

        for(int i=0;i<6;i++)
        {
            Vector3 pos=new Vector3((i%2==0?1:-1)*Random.Range(5f,10f),1.2f, -2f+i*17f);
            GameObject orb=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.name="Lost memory "+(i+1);
            orb.transform.position=pos;
            orb.transform.localScale=Vector3.one*.75f;
            orb.GetComponent<Renderer>().material=cyan;
            SphereCollider sc=orb.GetComponent<SphereCollider>();
            sc.isTrigger=true;
            EOTMemoryNode node=orb.AddComponent<EOTMemoryNode>();
            node.memoryId="meridian_memory_"+(i+1);
            memories.Add(node);
        }

        GameObject terminal=Cube("Research terminal",new Vector3(4,1.1f,-16),new Vector3(1.2f,2.2f,.8f),warm);
        terminal.AddComponent<EOTTerminal>();
        RenderSettings.ambientLight=new Color(.24f,.27f,.3f);
        RenderSettings.fog=true;
        RenderSettings.fogColor=new Color(.12f,.16f,.19f);
        RenderSettings.fogMode=FogMode.Exponential;
        RenderSettings.fogDensity=.006f;
        Light sun=new GameObject("Overcast daylight").AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=.65f;
        sun.transform.rotation=Quaternion.Euler(35,-25,0);
        status="FACILITY 07 // YEAR 2236";
    }

    public void EchoScan()
    {
        if(echoEnergy<25f){status="ECHO LENS: RECHARGING";return;}
        echoEnergy-=25f;
        int revealed=0;
        foreach(EOTMemoryNode m in memories)
        {
            if(m!=null && !m.collected && Vector3.Distance(player.position,m.transform.position)<22f)
            {m.Reveal(); revealed++;}
        }
        status=revealed>0?"ECHO TRACE DETECTED":"NO MEMORY TRACE IN RANGE";
    }

    private void Update(){echoEnergy=Mathf.Min(100f,echoEnergy+5f*Time.deltaTime);}

    private void OnGUI()
    {
        GUI.color=new Color(.55f,.9f,1f);
        GUI.Label(new Rect(18,14,500,34),"ECHOES OF TOMORROW  //  THE WORLD REMEMBERS");
        GUI.color=Color.white;
        GUI.Label(new Rect(18,42,400,28),"MEMORIES  "+memoriesFound+"/6     ECHO  "+Mathf.RoundToInt(echoEnergy)+"%");
        GUI.Label(new Rect(18,68,500,28),status);
        GUI.color=new Color(.2f,.8f,1f,.9f);
        if(GUI.Button(new Rect(Screen.width-150,Screen.height-115,128,72),"ECHO SCAN"))
            EchoScan();
        GUI.color=Color.white;
        GUI.Label(new Rect(18,Screen.height-34,Screen.width-36,25),
            "MOVE: LEFT SIDE DRAG     LOOK: RIGHT SIDE DRAG     TAP ECHO SCAN");
    }
}

public class EOTExplorer : MonoBehaviour
{
    private CharacterController cc;
    private float yaw;
    private float pitch=12f;
    private Vector2 moveInput;
    private int moveFinger=-1, lookFinger=-1;
    private Vector2 lastLook;
    private float speed=5.2f;

    private void Start(){cc=GetComponent<CharacterController>();}
    private void Update()
    {
        moveInput=Vector2.zero;
        if(Application.isMobilePlatform)
        {
            for(int i=0;i<Input.touchCount;i++)
            {
                Touch t=Input.GetTouch(i);
                if(t.position.x<Screen.width*.48f)
                {
                    if(t.phase==TouchPhase.Began) moveFinger=t.fingerId;
                    if(t.fingerId==moveFinger)
                    {
                        Vector2 d=t.deltaPosition/Mathf.Max(1f,Screen.height*.12f);
                        moveInput=new Vector2(Mathf.Clamp(d.x,-1,1),Mathf.Clamp(d.y,-1,1));
                        if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled) moveFinger=-1;
                    }
                }
                else
                {
                    if(t.phase==TouchPhase.Began){lookFinger=t.fingerId;lastLook=t.position;}
                    if(t.fingerId==lookFinger)
                    {
                        Vector2 d=t.position-lastLook;
                        yaw+=d.x*.16f; pitch=Mathf.Clamp(pitch-d.y*.08f,-5f,35f);
                        lastLook=t.position;
                        if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled) lookFinger=-1;
                    }
                }
            }
        }
        else
        {
            moveInput=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            yaw+=Input.GetAxis("Mouse X")*2f;
            pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y"),-5f,35f);
            if(Input.GetKeyDown(KeyCode.E) && EOTGame.Instance!=null) EOTGame.Instance.EchoScan();
        }
        Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
        Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
        Vector3 move=(forward*moveInput.y+right*moveInput.x);
        if(move.sqrMagnitude>1)move.Normalize();
        cc.SimpleMove(move*speed);
        transform.rotation=Quaternion.Euler(0,yaw,0);
    }
}

public class EOTCamera : MonoBehaviour
{
    public Transform target;
    private void LateUpdate()
    {
        if(target==null)return;
        Vector3 desired=target.position+new Vector3(0,3.2f,-6.5f);
        transform.position=Vector3.Lerp(transform.position,desired,Time.deltaTime*8f);
        transform.LookAt(target.position+Vector3.up*1.2f);
    }
}

public class EOTMemoryNode : MonoBehaviour
{
    public string memoryId;
    public bool collected;
    private bool revealed;
    private Renderer r;
    private void Start(){r=GetComponent<Renderer>();}
    public void Reveal(){revealed=true;if(r!=null)r.enabled=true;}
    private void Update()
    {
        transform.Rotate(0,45f*Time.deltaTime,0);
        if(r!=null)r.enabled=revealed;
        if(!collected && EOTGame.Instance!=null &&
           Vector3.Distance(transform.position,EOTGame.Instance.player.position)<1.7f)
        {
            collected=true;
            EOTGame.Instance.memoriesFound++;
            EOTGame.Instance.status="MEMORY RECOVERED // "+memoryId;
            gameObject.SetActive(false);
        }
    }
}

public class EOTTerminal : MonoBehaviour
{
    private void Update()
    {
        if(EOTGame.Instance==null)return;
        if(Vector3.Distance(transform.position,EOTGame.Instance.player.position)<2.5f &&
           (Input.GetKeyDown(KeyCode.F) || (Application.isMobilePlatform && Input.touchCount>0 &&
           Input.GetTouch(0).phase==TouchPhase.Began)))
            EOTGame.Instance.status="ARCHIVE LOG: HUMANITY LEFT NO BODIES. ONLY SIGNALS.";
    }
}
