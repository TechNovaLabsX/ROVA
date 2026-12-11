using UnityEngine;

namespace RovaStudio {
    // Two small districts in the same scene, joined by the Bay Bridge.
    public sealed class HarborDistrict : MonoBehaviour {
        readonly DriveCore drive = new DriveCore(0,-23);
        readonly Delivery mission = new Delivery();
        Transform car, follow, marker;
        Material asphalt, concrete, trim, glass, signal;
        Camera sceneCamera;
        string hint = "Pick up the parcel at the cyan beacon.";
        bool cutCamera;
        GUIStyle titleStyle, labelStyle;
        Material Make(string name, Color color) {
            Shader shader = Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
            var m = new Material(shader);
            m.name = name;
            m.color = color;
            return m;
        }
        GameObject Block(string label, Vector3 pos, Vector3 size, Material tex, Transform parent = null, PrimitiveType type = PrimitiveType.Cube) {
            GameObject p = GameObject.CreatePrimitive(type);
            p.name = label;
            if(parent) p.transform.SetParent(parent,false);
            else p.transform.SetParent(transform,false);
            p.transform.localPosition=pos;
            p.transform.localScale=size;
            p.GetComponent<Renderer>().sharedMaterial=tex;
            Collider collider=p.GetComponent<Collider>();
            if(collider) Destroy(collider);
            return p;
        }
        void Awake() {
            Application.targetFrameRate=60;
            asphalt=Make("Carbon asphalt",new Color(.12f,.15f,.19f));
            concrete=Make("Harbor stone",new Color(.43f,.49f,.51f));
            trim=Make("Pale road paint",new Color(.92f,.83f,.56f));
            glass=Make("Harbor windows",new Color(.19f,.48f,.59f));
            signal=Make("Delivery beacon",new Color(.1f,.9f,.76f));
            BuildDistrict();
            BuildCar();
            BuildCamera();
            marker=Block("Delivery beacon",new Vector3(0,2,DistrictMap.PickupZ),new Vector3(.8f,1.8f,.8f),signal,null,PrimitiveType.Cylinder).transform;
            Place();
        }
        void BuildDistrict() {
            var ground=Make("Waterfront fill",new Color(.16f,.23f,.25f));
            var dusk=Make("Dark ocean",new Color(.12f,.30f,.39f));
            var walls = new[]{Make("Oxide brick",new Color(.60f,.35f,.30f)),Make("Poured concrete",new Color(.44f,.52f,.57f)),Make("Salt-white panels",new Color(.70f,.72f,.65f))};
            Block("Water surround",new Vector3(0,-1.2f,130),new Vector3(720,1,720),dusk);
            Block("Island terrain",new Vector3(0,-.45f,0),new Vector3(200,.8f,200),ground);
            for(int p=-80;p<=80;p+=40) {
                Block("North road",new Vector3(p,-.05f,0),new Vector3(14,.1f,200),asphalt);
                Block("East road",new Vector3(0,-.04f,p),new Vector3(200,.1f,14),asphalt);
                for(int n=-90;n<100;n+=9) {
                    if(Mathf.Abs(n - Mathf.Round(n/40f)*40f)<8) continue;
                    Block("Street stripe",new Vector3(p,.023f,n),new Vector3(.14f,.02f,3.3f),trim);
                    Block("Street stripe",new Vector3(n,.025f,p),new Vector3(3.3f,.02f,.14f),trim);
                }
            }
            var seed=new System.Random(1702);
            for(int x=-60;x<=60;x+=40) for(int z=-60;z<=60;z+=40) {
                Block("Sidewalk",new Vector3(x,.16f,z),new Vector3(25,.32f,25),concrete);
                float height=7+seed.Next(13);
                int material=seed.Next(walls.Length);
                Block("Harbor block",new Vector3(x,height/2,z),new Vector3(14,height,16),walls[material]);
                Block("Window wall",new Vector3(x,height*.55f,z-8.03f),new Vector3(12,height*.55f,.1f),glass);
                Block("Roof detail",new Vector3(x,height+.34f,z),new Vector3(9,.68f,10),walls[material]);
            }
            foreach(int direction in new[]{-1,1})
                Block("Harbor quayside",new Vector3(direction*54,.35f,99),new Vector3(86,.8f,2),concrete);
            BuildRidgeAndBridge();
            var sun=new GameObject("West harbor daylight").AddComponent<Light>();
            sun.type=LightType.Directional; sun.color=new Color(1,.89f,.75f); sun.intensity=1.14f;
            sun.transform.rotation=Quaternion.Euler(44,-37,0);
            RenderSettings.ambientLight=new Color(.56f,.64f,.71f);
            RenderSettings.fog=true;RenderSettings.fogColor=new Color(.50f,.65f,.73f);RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=36;RenderSettings.fogEndDistance=175;
        }
        void BuildRidgeAndBridge() {
            float center=DistrictMap.RidgeCenterZ;
            var moss=Make("Ridge park",new Color(.25f,.36f,.29f));
            var clay=Make("Ridge clay",new Color(.52f,.37f,.32f));
            var cream=Make("Ridge limestone",new Color(.75f,.66f,.51f));
            var rail=Make("Bay Bridge rails",new Color(.59f,.66f,.71f));
            Block("Bay Bridge deck",new Vector3(0,-.10f,center*.5f),new Vector3(14,.2f,64),asphalt);
            foreach(int side in new[]{-1,1})
                Block("Bay Bridge guardrail",new Vector3(side*7.2f,.34f,center*.5f),new Vector3(.22f,.65f,61),rail);
            for(int z=108;z<159;z+=8)
                Block("Bridge center stripe",new Vector3(0,.025f,z),new Vector3(.16f,.02f,3.8f),trim);
            Block("Ridge terrain",new Vector3(0,-.45f,center),new Vector3(200,.8f,200),moss);
            for(int i=-80;i<=80;i+=40) {
                Block("Ridge north road",new Vector3(i,-.05f,center),new Vector3(14,.1f,200),asphalt);
                Block("Ridge east road",new Vector3(0,-.04f,center+i),new Vector3(200,.1f,14),asphalt);
            }
            for(int x=-60;x<=60;x+=40) for(int z=-60;z<=60;z+=40) {
                if(x>0&&z>0) {
                    Block("Ridge garden",new Vector3(x,.08f,center+z),new Vector3(24,.16f,23),moss);
                    continue;
                }
                float height=5+((Mathf.Abs(x)+Mathf.Abs(z))%9);
                Block("Ridge terrace",new Vector3(x,height*.5f,center+z),new Vector3(19,height,15),clay);
                Block("Ridge terrace roof",new Vector3(x,height+.18f,center+z),new Vector3(20,.36f,16),cream);
            }
        }
        void BuildCar() {
            car=new GameObject("Parcel coupe").transform;
            car.SetParent(transform,false);
            var paint=Make("Midnight coral paint",new Color(.83f,.18f,.095f));
            var tires=Make("Tire rubber",new Color(.065f,.079f,.091f));
            Block("Main body",new Vector3(0,.59f,0),new Vector3(1.8f,.6f,3.5f),paint,car);
            Block("Cabin",new Vector3(0,1.03f,-.22f),new Vector3(1.48f,.49f,1.65f),glass,car);
            Block("Tail",new Vector3(0,.61f,-1.76f),new Vector3(1.3f,.15f,.07f),trim,car);
            foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1}) {
                var tire=Block("Wheel",new Vector3(x*.87f,.43f,z*1.17f),new Vector3(.65f,.18f,.65f),tires,car,PrimitiveType.Cylinder);
                tire.transform.localRotation=Quaternion.Euler(0,0,90);
            }
        }
        void BuildCamera() {
            var cam = new GameObject("Chase camera");
            sceneCamera=cam.AddComponent<Camera>();
            follow=cam.transform;
            sceneCamera.clearFlags=CameraClearFlags.SolidColor;sceneCamera.backgroundColor=new Color(.52f,.67f,.76f);
            sceneCamera.fieldOfView=61;sceneCamera.nearClipPlane=.18f;sceneCamera.farClipPlane=180;
            cutCamera=true;
        }
        Rect Control(float x,float y,float width,float height) {
            return new Rect(Screen.width*x,Screen.height*y,Screen.width*width,Screen.height*height);
        }
        bool Over(Rect r,Vector2 position) {
            return r.Contains(new Vector2(position.x,Screen.height-position.y));
        }
        void ReadControls(out float throttle,out float steer,out bool brake) {
            throttle=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
            steer=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
            brake=Input.GetKey(KeyCode.Space);
            for(int i=0;i<Input.touchCount;i++){
                Touch t=Input.GetTouch(i);
                if(t.phase==TouchPhase.Canceled||t.phase==TouchPhase.Ended) continue;
                if(Over(Control(.04f,.76f,.14f,.19f),t.position)) steer=-1;
                if(Over(Control(.20f,.76f,.14f,.19f),t.position)) steer=1;
                if(Over(Control(.82f,.72f,.14f,.12f),t.position)) throttle=1;
                if(Over(Control(.82f,.85f,.14f,.12f),t.position)) throttle=-1;
                if(Over(Control(.65f,.83f,.14f,.12f),t.position)) brake=true;
            }
        }
        void FixedUpdate() {
            ReadControls(out float throttle,out float steer,out bool brake);
            drive.Tick(throttle,steer,brake,Time.fixedDeltaTime,DistrictMap.CanDrive);
            Place();
            if(mission.Tick(drive.X,drive.Z,drive.Speed)) {
                if(mission.Complete){hint="Delivery complete. Keep exploring or restart the route.";marker.gameObject.SetActive(false);}
                else{hint="Parcel aboard. Cross Bay Bridge to Ridge Heights.";marker.position=new Vector3(0,2,DistrictMap.DropoffZ);}
            }
            if(marker.gameObject.activeSelf) marker.rotation=Quaternion.Euler(0,Time.time*65,0);
        }
        void Place(){car.position=new Vector3(drive.X,.05f,drive.Z);car.rotation=Quaternion.Euler(0,drive.Heading,0);}
        void LateUpdate() {
            Vector3 target=car.position-car.forward*6.5f+Vector3.up*3.1f;
            follow.position=cutCamera?target:Vector3.Lerp(follow.position,target,1-Mathf.Exp(-Time.deltaTime*8f));
            cutCamera=false;
            follow.LookAt(car.position+car.forward*3+Vector3.up*.9f);
        }
        void Restart() {
            drive.Reset(0,-23);mission.Reset();marker.position=new Vector3(0,2,DistrictMap.PickupZ);marker.gameObject.SetActive(true);
            hint="Pick up the parcel at the cyan beacon.";cutCamera=true;Place();
        }
        void OnGUI() {
            if(titleStyle==null){
                titleStyle=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/17,22,44),fontStyle=FontStyle.Bold};
                titleStyle.normal.textColor=Color.white;
                labelStyle=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/31,13,26),wordWrap=true};
                labelStyle.normal.textColor=Color.white;
            }
            GUI.Box(Control(.025f,.025f,.51f,.31f),"");
            GUI.Label(Control(.04f,.03f,.45f,.08f),"ROVA Studio",titleStyle);
            GUI.Label(Control(.04f,.12f,.46f,.105f),DistrictMap.Area(drive.Z).ToUpperInvariant()+"  /  "+hint,labelStyle);
            float distance=mission.DistanceToStop(drive.X,drive.Z);
            string progress=mission.ProgressLabel;
            if(distance>=0f) progress+="  |  "+Mathf.RoundToInt(distance)+" m away (straight line)";
            GUI.Label(Control(.04f,.245f,.46f,.08f),progress,labelStyle);
            GUI.Box(Control(.80f,.025f,.17f,.09f),Mathf.RoundToInt(Mathf.Abs(drive.Speed)*3.6f)+" km/h");
            if(GUI.Button(Control(.80f,.13f,.17f,.09f),"Restart route")) Restart();
            if(Application.isMobilePlatform) {
                GUI.Box(Control(.04f,.76f,.14f,.19f),"LEFT");GUI.Box(Control(.20f,.76f,.14f,.19f),"RIGHT");
                GUI.Box(Control(.82f,.72f,.14f,.12f),"DRIVE");GUI.Box(Control(.82f,.85f,.14f,.12f),"REVERSE");
                GUI.Box(Control(.65f,.83f,.14f,.12f),"BRAKE");
            } else {
                GUI.Box(Control(.025f,.90f,.43f,.07f),"WASD / Arrows to drive  ·  Space to brake");
            }
        }
        void Update(){if(Input.GetKeyDown(KeyCode.R))Restart();}
    }
}
