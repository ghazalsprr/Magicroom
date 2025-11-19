using JetBrains.Annotations;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;

public class SmartObjectController : MonoBehaviour
{
    Camera maincamera;

    Animator anim;
    public JObject Configuration;
    public JObject State;

    Dictionary<string, List<string>> registeredEvents = new Dictionary<string, List<string>>();
    Dictionary<string, List<string>> registeredStreams = new Dictionary<string, List<string>>();
    public bool eventActive;
    public bool streamActive;

    public void EventActive(string v1, string v2)
    {
        if (registeredEvents == null) {
            registeredEvents = new Dictionary<string, List<string>>();
        }
        if (!registeredEvents.Keys.Contains(v1))
        {
            registeredEvents.Add(v1, new List<string>() { v2 });
        }
        else {
            registeredEvents[v1].Add(v2);
        }
        eventActive = true;
        SmartObjectPanel.instance.setEvent(Configuration["name"].ToString(), eventActive);
        State["Information"]["deviceState"]["eventChannel"]["url"] = v2;
    }
    public void EventClose(string v1, string v2)
    {
        if (registeredEvents.Keys.Contains(v1))
        {
            if (registeredEvents[v1].Contains(v2))
            {
                registeredEvents[v1].Remove(v2);
            }
        }
        
        eventActive = false;
        SmartObjectPanel.instance.setEvent(Configuration["name"].ToString(), eventActive);
        State["Information"]["deviceState"]["eventChannel"]["url"] = "0.0.0.0:0";
    }

    public void StreamActive(string v1, string v2)
    {
        if (registeredStreams == null)
        {
            registeredStreams = new Dictionary<string, List<string>>();
        }
        if (!registeredStreams.Keys.Contains(v1))
        {
            registeredStreams.Add(v1, new List<string>() { v2 });
        }
        else
        {
            registeredStreams[v1].Add(v2);
        }
        streamActive = true;
        SmartObjectPanel.instance.setStream(Configuration["name"].ToString(), streamActive);
        State["Information"]["deviceState"]["stateChannel"]["url"] = v2;
    }

    public void StreamClose(string v1, string v2)
    {
        if (registeredStreams.Keys.Contains(v1))
        {
            if (registeredStreams[v1].Contains(v2))
            {
                registeredStreams[v1].Remove(v2);
            }
        }

        streamActive = false;
        SmartObjectPanel.instance.setStream(Configuration["name"].ToString(), streamActive);
        State["Information"]["deviceState"]["stateChannel"]["url"] = "0.0.0.0:0";
    }


    // Start is called before the first frame update
    void Start()
    {
        maincamera = Camera.main;
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (Input.GetMouseButton(0))
            {
                Ray ray = maincamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out hit, 100))
                {
                    Transform objectHit = hit.transform;
                    // Do something with the object that was hit by the raycast.
                    if (objectHit.gameObject == gameObject)
                    {
                        SmartObjectPanel.instance.startPanel(this);
                    }
                    else
                    {
                        SmartObjectPanel.instance.Unselect();
                    }
                }
            }
        }

        
    }

    public void SendEventToObject(JObject message) {
        JObject mex = new JObject();
        mex["id"] = Configuration["id"];
        mex["action"] = "receiveEvent";
        JArray arr = new JArray();
        arr.Add(message);
        mex["events"] = arr;

        Debug.Log(mex.ToString());
        if (eventActive)
        {
            string address = "";
            foreach (string s in registeredEvents.Keys)
            {
                Debug.Log(s);
                foreach (string a in registeredEvents[s]) {
                    Debug.Log(a);
                }
                if (registeredEvents[s].Contains(getMessageType(message["type"].ToString())))
                {
                    address = s;
                    break;
                }
            }
            Debug.Log(address);
            string msg = mex.ToString(Newtonsoft.Json.Formatting.None);
            if (address != "")
            {
                Debug.Log(msg);
                Debug.Log(address);
                StartCoroutine(SendMsg(msg, address));
            }
        }
        else {
            Debug.LogError("NO channel Open");
        }

        

        JArray modification = new JArray();
        switch (message["type"].ToString()) {
            case "rfid":
                foreach (JToken t in Configuration["sensors"]["rfids"])
                {
                    JObject elem = new JObject();
                    if (t.ToString() == message["id"].ToString())
                    {
                        elem["Code"] = message["value"];
                    }
                    else {
                        elem["Code"] = "";
                    }
                    elem["Id"] = t;
                    modification.Add(elem);
                }
                State["sensors"]["rfids"] = modification;
                break;
        }
    }

    public string getMessageType(string message) {
        string[] availableMessages = new string[] { "rfid", "touch" };
        return availableMessages.Contains(message)? "TCP" : "UDP";
    }


    private IEnumerator SendMsg(string message, string address)
    {
        Debug.Log("Send to activity " + address);
        Debug.Log(message);
        //UnityWebRequest www = UnityWebRequest.Post(address, utf8.GetString(messagestring));
        //yield return www.SendWebRequest();

        var request = new UnityWebRequest(address, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(message);
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();


        address = "";
        if (request.isNetworkError || request.isHttpError)
        {
            Debug.Log(request.error);
        }
        else
        {
            Debug.Log("Send Back Ack ");
        }
    }

    public JObject SetUp(string name)
    {
        TextAsset asset = (TextAsset)Resources.Load<TextAsset>("Configuration/" + name);
        Configuration = new JObject();
        Configuration = JObject.Parse(asset.text);
        gameObject.name = Configuration["id"].ToString();




        State = new JObject();
        State["Name"] = Configuration["name"];
        State["Ip"] = "localhost";
        State["Id"] = Configuration["id"];
        State["information"] = new JObject();
        State["information"]["deviceModel"] = "MockupModel";
        State["information"]["id"] = "1234567";
        State["information"]["mdnsAddress"] = "mockup_4567";
        State["information"]["mdnsService"] = "smartobject";
        State["information"]["productId"] = "123456_smartobject_ABCDEF";
        State["information"]["softwareVersion"] = new JObject();
        State["information"]["softwareVersion"]["arduinoCore"] = "2_6_3";
        State["information"]["softwareVersion"]["compiledAt"] = "Jul 16 2020 09:31:22";
        State["information"]["softwareVersion"]["espSdk"] = "2.2.2-dev(38a443e)";
        State["information"]["softwareVersion"]["smartifier"] = "0.3.0-75-gd71891d-dirty";
        State["Information"] = new JObject();
        State["Information"]["deviceState"] = new JObject();
        State["Information"]["deviceState"]["battery"] = 0;
        State["Information"]["deviceState"]["freeHeap"] = 20968;
        State["Information"]["deviceState"]["uptime"] = 10586;
        State["Information"]["deviceState"]["eventChannel"] = new JObject();
        State["Information"]["deviceState"]["network"] = new JObject();
        State["Information"]["deviceState"]["stateChannel"] = new JObject();
        State["Information"]["deviceState"]["eventChannel"]["url"] = "0.0.0.0:0";
        State["Information"]["deviceState"]["network"]["availableCredentials"] = new JArray() { "myfilessid", "I3Lab", "CRC-Stanza", "I3Lab-IoT", "PallaMagica", "MAGIKA" };
        State["Information"]["deviceState"]["network"]["ip"] = "192.168.100.171";
        State["Information"]["deviceState"]["network"]["ssid"] = "I3Lab";
        State["Information"]["deviceState"]["stateChannel"]["frequency"] = 0;
        State["Information"]["deviceState"]["stateChannel"]["url"] = "0.0.0.0:0";



        State["effects"] = new JArray();  //"effects":[{ "EffectName":"rainbow","Id":9,"Target":["-1"]}],


        State["actuators"] = new JObject();
        JArray comps = new JArray();
        foreach (JToken t in Configuration["actuators"]["lights"]) {
            JObject o = new JObject();
            o["Brightness"] = 0;
            o["Color"] = "";
            o["Id"] = t.ToString(); ;
            comps.Add(o);
        }
        State["actuators"]["lights"] = comps;
        comps = new JArray();
        if (Configuration["actuators"]["motors"] != null)
        {
            foreach (JToken t in Configuration["actuators"]["motors"])
            {
                JObject o = new JObject();
                o["Id"] = t.ToString(); ;
                comps.Add(o);
            }
        }
        State["actuators"]["sound"] = new JObject();
        JObject buz = new JObject();
        comps = new JArray();
        if (Configuration["actuators"]["sounds"] != null) { 
            if (Configuration["actuators"]["sounds"]["buzzers"] != null)
            {
                foreach (JToken t in Configuration["actuators"]["sounds"]["buzzers"])
                {
                    comps.Add(t.ToString());
                }
            } 
        }
        buz["ids"] = comps;
        comps = new JArray();
        if (Configuration["actuators"]["sounds"] != null)
        {
            if (Configuration["actuators"]["sounds"]["buzzers"] != null)
            {
                foreach (JToken t in Configuration["actuators"]["sounds"]["buzzers"])
                {
                    comps.Add(t.ToString());
                }
            }
        }
        buz["sounds"] = comps;
        State["actuators"]["sound"]["buzzers"] = buz;
        JObject spk = new JObject();
        comps = new JArray();
        if (Configuration["actuators"]["sounds"] != null)
        {
            if (Configuration["actuators"]["sounds"]["speakers"] != null)
            {
                foreach (JToken t in Configuration["actuators"]["sounds"]["speakers"])
                {
                    comps.Add(t.ToString());
                }
            }
        }
        spk["ids"] = comps;
        comps = new JArray();
        if (Configuration["actuators"]["sounds"] != null)
        {
            if (Configuration["actuators"]["sounds"]["speakers"] != null)
            {
                foreach (JToken t in Configuration["actuators"]["sounds"]["speakers"])
                {
                    comps.Add(t.ToString());
                }
            }
        }
        spk["sounds"] = comps;
        State["actuators"]["sound"]["speakers"] = spk;


        JArray cmd = new JArray();
        if (Configuration["commands"] != null)
        {
            foreach (JToken t in Configuration["commands"])
            {
                JObject o = new JObject();
                o["name"] = t["name"];
                o["parameters"] = new JObject();
                o["parameters"] = t["schema"];
                cmd.Add(o);
            }
        }
        State["commands"] = cmd;


        State["sensors"] = new JObject();
        comps = new JArray();
        if (Configuration["sensors"]["buttons"] != null)
        {
            foreach (JToken t in Configuration["sensors"]["buttons"])
            {
                comps.Add(t.ToString());
            }
        }
        State["sensors"]["buttons"] = comps;
        comps = new JArray();
        if (Configuration["sensors"]["capacitives"] != null)
        {
            foreach (JToken t in Configuration["sensors"]["capacitives"])
            {
                comps.Add(t.ToString());
            }
        }
        State["sensors"]["capacitives"] = comps;
        comps = new JArray();
        if (Configuration["sensors"]["kinematics"] != null)
        {
            foreach (JToken t in Configuration["sensors"]["kinematics"])
            {
                comps.Add(t.ToString());
            }
        }
        State["sensors"]["kinematics"] = comps;
        comps = new JArray();
        if (Configuration["sensors"]["rfids"] != null)
        {
            foreach (JToken t in Configuration["sensors"]["rfids"])
            {
                JObject o = new JObject();
                o["Id"] = t.ToString();
                o["Code"] = "";
                comps.Add(o);
            }
        }
        State["sensors"]["rfids"] = comps;

        return Configuration;

        /*{ "sensors":{ "buttons":[],"capacitives":[],"kinematics":[],"rfids":[{ "Code":"","Id":"0"}]},"Id":"1934415","Information":{ "deviceState":{ "battery":0,"eventChannel":{ "url":"0.0.0.0:0"},"freeHeap":20968,"network":{ "availableCredentials":["myfilessid","I3Lab","CRC-Stanza","I3Lab-IoT","PallaMagica","MAGIKA"],"ip":"192.168.100.171","ssid":"I3Lab"},"stateChannel":{ "frequency":0,"url":"0.0.0.0:0"},"uptime":10586},"information":{ "deviceModel":"Luminous Oracle","id":"1934415","mdnsAddress":"lumioracle_4415","mdnsService":"smartobject","productId":"123456_smartobject_ABCDEF","softwareVersion":{ "arduinoCore":"2_6_3","compiledAt":"Jul 16 2020 09:31:22","espSdk":"2.2.2-dev(38a443e)","smartifier":"0.3.0-75-gd71891d-dirty"}}},"Ip":"http://192.168.100.171","Name":"Luminous Oracle"}]}
            
        
         */
    }

    public void ExecuteCommand(JArray jArrays)
    {
        /*
         * [
    {
      "name": "rainbow",
      "parameters": {
        "period": 30
      }
    }
  ]
         */
        foreach (JToken t in Configuration["commands"]) {
            if (t["targetActuators"] != null) {
                anim.SetBool(t["name"].ToString(), false);
            }
        }

        foreach (JToken eff in jArrays) {
            JObject effect = eff as JObject;
            Debug.Log("EffectName " + effect["name"]);
            if (effect["name"].ToString() == "light") {
                GameObject locus = gameObject;
                if (effect["parameters"]["id"] != null)
                {
                    foreach(MeshRenderer mr in gameObject.GetComponentsInChildren<MeshRenderer>())
                    {
                        if (mr.name == effect["parameters"]["id"].ToString()) {
                            locus = mr.gameObject;
                            break;
                        }
                    }
                }
                else {
                    locus = gameObject;
                }
                Color c;
                ColorUtility.TryParseHtmlString(effect["parameters"]["color"].ToString(), out c);
                locus.GetComponent<MeshRenderer>().material.SetColor("_EmissionColor", c);
            }
            else if(effect["name"].ToString() == "sound") {
                AudioClip clp = Resources.Load<AudioClip>("Audio/" + effect["parameters"]["sounds"]);
                GetComponent<AudioSource>().PlayOneShot(clp);
            } else
            {
                anim.SetBool(effect["name"].ToString(), true);
                if (effect["parameters"]["period"] != null)
                {
                    anim.speed = 1 / float.Parse(effect["parameters"]["period"].ToString());
                } 
            }
        }
    }
}
