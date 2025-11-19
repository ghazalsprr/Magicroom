using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SmartObjectPanel : MonoBehaviour
{
    public static SmartObjectPanel instance;

    public SmartObjectController controlledObject = null;

    public Text objectName;
    public Dropdown RFIDreaders;
    public Dropdown Tags;
    public Dropdown TouchPoint;

    public Toggle IsStream;
    public Toggle IsEvent;

    // Start is called before the first frame update
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else {
            DestroyImmediate(this);
        }
        transform.GetChild(1).gameObject.SetActive(false);  
    }

    // Update is called once per frame
    void Update()
    {
        if (controlledObject != null) {
            IsEvent.isOn = controlledObject.eventActive;
            if (controlledObject.eventActive)
            {
                ColorBlock cb = IsEvent.colors;
                cb.disabledColor = Color.green;
                IsEvent.colors = cb;
            }
            else {
                ColorBlock cb = IsEvent.colors;
                cb.disabledColor = Color.red;
                IsEvent.colors = cb;
            }
            IsStream.isOn = controlledObject.streamActive;
            if (controlledObject.streamActive)
            {
                ColorBlock cb = IsStream.colors;
                cb.disabledColor = Color.green;
                IsStream.colors = cb;
            }
            else
            {
                ColorBlock cb = IsStream.colors;
                cb.disabledColor = Color.red;
                IsStream.colors = cb;
            }
        }
    }

    public void startPanel(SmartObjectController controller) {


        controlledObject = controller;
        transform.GetChild(1).gameObject.SetActive(true);
        objectName.text = controlledObject.Configuration["name"].ToString();

        if (controlledObject.Configuration["sensors"]["rfids"] != null)
        {
            Tags.ClearOptions();
            List<string> opt = new List<string>();
            opt.AddRange(SmartToyManagement.tags.Values);
            Tags.AddOptions(opt);

            RFIDreaders.ClearOptions();
            opt = new List<string>();
            JObject obj = controlledObject.Configuration["sensors"] as JObject;
            foreach (JToken s in obj["rfids"])
            {
                Debug.Log(s);
                opt.Add(s.ToString());
            }
            RFIDreaders.AddOptions(opt);
        }
        else {
            RFIDreaders.transform.parent.gameObject.SetActive(false);
        }

        if (controlledObject.Configuration["sensors"]["capacitives"] != null)
        {
           
            TouchPoint.ClearOptions();
            List<string> opt = new List<string>();
            opt = new List<string>();
            JObject obj = controlledObject.Configuration["sensors"] as JObject;
            foreach (JToken s in obj["capacitives"])
            {
                Debug.Log(s);
                opt.Add(s.ToString());
            }
            TouchPoint.AddOptions(opt);
        }
        else
        {
            TouchPoint.transform.parent.gameObject.SetActive(false);
        }
    }

    public void Unselect()
    {
        controlledObject = null;
        transform.GetChild(1).gameObject.SetActive(false);
    }

    float RFIDtime = -1;
    public void sendTag() {
        if (RFIDtime != -1) {
            releaseTag();
        }
        JObject o = new JObject();
        o["type"] = "rfid";
        o["id"] = RFIDreaders.options[RFIDreaders.value].text;
        o["value"] = SmartToyManagement.tags.FirstOrDefault(x => x.Value == Tags.options[Tags.value].text).Key;
        o["semValue"] = Tags.options[Tags.value].text;
        o["isRead"] = 1;
        o["duration"] = 0;
        RFIDtime = Time.time;
        Debug.Log(o.ToString());
        Debug.Log("HI");
        controlledObject.SendEventToObject(o);
 
    }

    public void releaseTag()
    {
        JObject o = new JObject();
        o["type"] = "rfid";
        o["id"] = RFIDreaders.options[RFIDreaders.value].text;
        o["value"] = "";
        o["semValue"] = "";
        o["isRead"] = 0;
        o["duration"] = Time.time - RFIDtime;
        RFIDtime = -1;
        controlledObject.SendEventToObject(o);

    }


    float Touchtime = -1;
    public void sendTouch()
    {
        if (Touchtime != -1)
        {
            releaseTouch();
        }
        JObject o = new JObject();
        o["type"] = "touch";
        o["id"] = TouchPoint.options[RFIDreaders.value].text;
        o["isRead"] = 0;
        o["duration"] = 0;
        Touchtime = Time.time;
        controlledObject.SendEventToObject(o);

    }

    public void releaseTouch()
    {
        JObject o = new JObject();
        o["type"] = "touch";
        o["id"] = TouchPoint.options[RFIDreaders.value].text;
        o["isRead"] = 1;
        o["duration"] = Time.time - Touchtime;
        Touchtime = -1;
        controlledObject.SendEventToObject(o);

    }

    public void setStream(string name, bool active) {
        if (controlledObject != null) {
            if (controlledObject.Configuration["id"].ToString() == name) {
                IsStream.isOn = active;
                
            }
        }
    }
    public void setEvent(string name, bool active)
    {
        if (controlledObject != null)
        {
            if (controlledObject.Configuration["name"].ToString() == name)
            {
                IsEvent.isOn = active;
            }
        }
    }
}
