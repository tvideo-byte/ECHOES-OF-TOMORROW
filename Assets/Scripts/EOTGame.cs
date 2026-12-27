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
    private EOTTerminal terminal;
    private GUIStyle titleStyle, bodyStyle, buttonStyle;

    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        Random.InitState(2189);
    }

    private void Start() { BuildWorld(); }

    private Material Mat(Color c, float metallic = 0f, float smooth = 0.25f)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        Material m = new Material(shader);
        m.color = c;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        return m;
    }

    private GameObject Cube(string n, Vector3 p, Vector3 scale, Material m)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = n;
        o.transform.position = p;
        o.transform.localScale = scale;
        if (m != null) o.GetComponent<Renderer>().sharedMaterial = m;
        return o;
    }

    private void BuildWorld()
    {
        Material asphalt=Mat(new Color(.075f,.09f,.105f));
        Material concrete=Mat(new Color(.22f,.25f,.27f),.12f,.35f);
        Material glass=Mat(new Color(.025f,.105f,.14f),.72f,.82f);
        Material rust=Mat(new Color(.25f,.13f,.09f),.3f);
        Material moss=Mat(new Color(.09f,.19f,.12f));
        Material cyan=Mat(new Color(.04f,.58f,.72f),.35f,.85f);
        Material amber=Mat(new Color(.9f,.36f,.1f),.15f,.65f);
        Material road=Mat(new Color(.045f,.052f,.06f));

        Cube("Meridian ground",new Vector3(0,-.6f,0),new Vector3(180,1,180),asphalt);
        for(int i=0;i<13;i++) for(int j=0;j<13;j++)
        {
            if(i==6||j==6) continue;
            float x=(i-6)*12f,z=(j-6)*12f,h=Random.Range(8f,27f);
            float sx=Random.Range(6f,9f),sz=Random.Range(6f,9f);
            GameObject b=Cube("Abandoned tower",new Vector3(x,h*.5f,z),new Vector3(sx,h,sz),Random.value>.28f?concrete:glass);
            b.transform.rotation=Quaternion.Euler(0,Random.Range(-3f,3f),0);
            for(int k=0;k<4;k++)
                Cube("Facade window",new Vector3(x+Random.Range(-sx*.38f,sx*.38f),Random.Range(2f,h-1f),z-sz*.501f),
                    new Vector3(Random.Range(.6f,1.5f),Random.Range(.7f,2f),.06f),glass);
            if(Random.value>.4f)
                Cube("Roof vegetation",new Vector3(x+Random.Range(-4f,4f),.35f,z+Random.Range(-4f,4f)),new Vector3(2.5f,.7f,2.5f),moss);
        }

        Cube("Central boulevard",new Vector3(0,-.03f,0),new Vector3(9,.08f,180),road);
        for(int z=-78;z<=78;z+=12)
            Cube("Road marker",new Vector3(0,.025f,z),new Vector3(.14f,.03f,3.8f),amber);
        Cube("Transit trench",new Vector3(30,-2f,0),new Vector3(8,3f,150),asphalt);
        Cube("Signal mast",new Vector3(0,22,72),new Vector3(1.2f,44,1.2f),rust);
        GameObject beacon=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        beacon.name="Distant signal"; beacon.transform.position=new Vector3(0,45,72);
        beacon.transform.localScale=Vector3.one*3; beacon.GetComponent<Renderer>().sharedMaterial=cyan;
        Light beaconLight=beacon.AddComponent<Light>();
        beaconLight.type=LightType.Point; beaconLight.range=38; beaconLight.intensity=2.4f; beaconLight.color=cyan.color;

        Cube("Facility 07 shell",new Vector3(0,2,-18),new Vector3(18,5,12),concrete);
        Cube("Facility entrance",new Vector3(0,1,-11.9f),new Vector3(4,3,.2f),glass);
        Cube("Facility sign",new Vector3(0,4.8f,-11.7f),new Vector3(5,.5f,.2f),cyan);
        Cube("Broken transport",new Vector3(-9,.8f,12),new Vector3(3,1.5f,6),rust);
        Cube("Collapsed transit shelter",new Vector3(14,1.2f,35),new Vector3(8,2.4f,3),concrete);

        GameObject p=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name="Explorer"; p.transform.position=new Vector3(0,1.1f,-28);
        p.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.13f,.17f,.2f),.25f,.4f);
        Destroy(p.GetComponent<CapsuleCollider>());
        CharacterController cc=p.AddComponent<CharacterController>();
        cc.height=1.8f; cc.radius=.38f; cc.center=new Vector3(0,0,0);
        p.AddComponent<EOTExplorer>(); player=p.transform;

        GameObject cam=new GameObject("Third Person Camera");
        gameCamera=cam.AddComponent<Camera>(); gameCamera.fieldOfView=65; cam.tag="MainCamera";
        EOTCamera follow=cam.AddComponent<EOTCamera>(); follow.target=p.transform;

        for(int i=0;i<6;i++)
        {
            Vector3 pos=new Vector3((i%2==0?1:-1)*Random.Range(5f,10f),1.2f,-2f+i*17f);
            GameObject orb=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.name="Lost memory "+(i+1); orb.transform.position=pos;
            orb.transform.localScale=Vector3.one*.75f; orb.GetComponent<Renderer>().sharedMaterial=cyan;
            orb.GetComponent<SphereCollider>().isTrigger=true;
            EOTMemoryNode node=orb.AddComponent<EOTMemoryNode>();
            node.memoryId="meridian_memory_"+(i+1); memories.Add(node);
        }
        GameObject t=Cube("Research terminal",new Vector3(4,1.1f,-16),new Vector3(1.2f,2.2f,.8f),amber);
        terminal=t.AddComponent<EOTTerminal>();

        RenderSettings.ambientLight=new Color(.24f,.27f,.3f);
        RenderSettings.fog=true; RenderSettings.fogColor=new Color(.12f,.16f,.19f);
        RenderSettings.fogMode=FogMode.Exponential; RenderSettings.fogDensity=.006f;
        Light sun=new GameObject("Overcast daylight").AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=.7f; sun.transform.rotation=Quaternion.Euler(35,-25,0);
        status="FACILITY 07 // YEAR 2189";
        memoriesFound=0;
        foreach(EOTMemoryNode m in memories) if(PlayerPrefs.GetInt(m.memoryId,0)==1) { m.collected=true; m.gameObject.SetActive(false); memoriesFound++; }
    }

    public void EchoScan()
    {
        if(echoEnergy<25f){status="ECHO LENS: RECHARGING";return;}
        echoEnergy-=25f; int revealed=0;
        foreach(EOTMemoryNode m in memories)
            if(m!=null&&!m.collected&&Vector3.Distance(player.position,m.transform.position)<28f){m.Reveal();revealed++;}
        status=revealed>0?"ECHO TRACE DETECTED":"NO MEMORY TRACE IN RANGE";
    }

    public void Interact()
    {
        if(terminal!=null&&Vector3.Distance(player.position,terminal.transform.position)<3.5f)
            terminal.Activate();
        else status="NOTHING TO INTERACT WITH";
    }

    private void Update(){echoEnergy=Mathf.Min(100f,echoEnergy+4f*Time.deltaTime);}

    private void OnGUI()
    {
        if(titleStyle==null)
        {
            titleStyle=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(14,Screen.height/42),fontStyle=FontStyle.Bold};
            bodyStyle=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(12,Screen.height/58)};
            buttonStyle=new GUIStyle(GUI.skin.button){fontSize=Mathf.Max(13,Screen.height/55),fontStyle=FontStyle.Bold};
        }
        GUI.color=new Color(.55f,.9f,1f);
        GUI.Label(new Rect(18,12,Screen.width*.8f,34),"ECHOES OF TOMORROW  //  THE WORLD REMEMBERS",titleStyle);
        GUI.color=Color.white;
        GUI.Label(new Rect(18,48,Screen.width*.7f,28),"MEMORIES  "+memoriesFound+"/6     ECHO  "+Mathf.RoundToInt(echoEnergy)+"%",bodyStyle);
        GUI.Label(new Rect(18,76,Screen.width*.78f,34),status,bodyStyle);
        float bw=Mathf.Clamp(Screen.width*.17f,112f,170f),bh=Mathf.Clamp(Screen.height*.13f,54f,82f);
        if(GUI.Button(new Rect(Screen.width-bw-18,Screen.height-bh*2-24,bw,bh),"ECHO SCAN",buttonStyle)) EchoScan();
        if(GUI.Button(new Rect(Screen.width-bw-18,Screen.height-bh-12,bw,bh),"INTERACT",buttonStyle)) Interact();
        GUI.Label(new Rect(18,Screen.height-30,Screen.width*.72f,24),"LEFT DRAG: MOVE   RIGHT DRAG: LOOK",bodyStyle);
    }
}

public class EOTExplorer : MonoBehaviour
{
    private CharacterController cc;
    private float yaw,pitch=12f;
    private Vector2 moveInput,moveStart,lastLook;
    private int moveFinger=-1,lookFinger=-1;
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
                // Reserve the lower-right screen area for the on-screen action buttons.
                if(t.position.x>Screen.width*.78f&&t.position.y<Screen.height*.34f) continue;
                if(t.position.x<Screen.width*.48f)
                {
                    if(t.phase==TouchPhase.Began){moveFinger=t.fingerId;moveStart=t.position;}
                    if(t.fingerId==moveFinger)
                    {
                        Vector2 offset=(t.position-moveStart)/Mathf.Max(70f,Screen.height*.14f);
                        moveInput=Vector2.ClampMagnitude(offset,1f);
                        if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)moveFinger=-1;
                    }
                }
                else
                {
                    if(t.phase==TouchPhase.Began){lookFinger=t.fingerId;lastLook=t.position;}
                    if(t.fingerId==lookFinger)
                    {
                        Vector2 d=t.position-lastLook;
                        yaw+=d.x*.16f; pitch=Mathf.Clamp(pitch-d.y*.08f,-8f,38f); lastLook=t.position;
                        if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)lookFinger=-1;
                    }
                }
            }
        }
        else
        {
            moveInput=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            yaw+=Input.GetAxis("Mouse X")*2f; pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y"),-8f,38f);
            if(Input.GetKeyDown(KeyCode.E))EOTGame.Instance?.EchoScan();
            if(Input.GetKeyDown(KeyCode.F))EOTGame.Instance?.Interact();
        }
        Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
        Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
        Vector3 move=forward*moveInput.y+right*moveInput.x;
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
        Vector3 offset=Quaternion.Euler(0,target.eulerAngles.y,0)*new Vector3(0,3.1f,-6.4f);
        Vector3 desired=target.position+offset;
        transform.position=Vector3.Lerp(transform.position,desired,Time.deltaTime*9f);
        transform.LookAt(target.position+Vector3.up*1.25f);
    }
}

public class EOTMemoryNode : MonoBehaviour
{
    public string memoryId;
    public bool collected;
    private bool revealed;
    private Renderer rend;
    private void Start(){rend=GetComponent<Renderer>();if(rend!=null)rend.enabled=revealed&&!collected;}
    public void Reveal(){revealed=true;if(rend!=null)rend.enabled=true;}
    private void Update()
    {
        if(collected)return;
        transform.Rotate(0,48f*Time.deltaTime,0);
        if(rend!=null)rend.enabled=revealed;
        if(EOTGame.Instance!=null&&Vector3.Distance(transform.position,EOTGame.Instance.player.position)<1.7f)
        {
            collected=true;PlayerPrefs.SetInt(memoryId,1);PlayerPrefs.Save();
            EOTGame.Instance.memoriesFound++;
            EOTGame.Instance.status="MEMORY RECOVERED // "+memoryId;
            gameObject.SetActive(false);
        }
    }
}

public class EOTTerminal : MonoBehaviour
{
    public void Activate()
    {
        if(EOTGame.Instance!=null)EOTGame.Instance.status="ARCHIVE LOG: HUMANITY LEFT NO BODIES. ONLY SIGNALS.";
    }
}
