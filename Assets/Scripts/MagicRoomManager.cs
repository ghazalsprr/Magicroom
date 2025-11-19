using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MagicRoomManager : MonoBehaviour
{
    JObject RoomElements;
    // Start is called before the first frame update
    void Start()
    {

        string s = "";
        if (UIManagement.Instance == null) {
            s = File.ReadAllText(Application.streamingAssetsPath + Path.DirectorySeparatorChar + "Rooms" + Path.DirectorySeparatorChar + "Default Room.json");
        }
        else
        {

            s = File.ReadAllText(Application.streamingAssetsPath + Path.DirectorySeparatorChar + "Rooms" + Path.DirectorySeparatorChar + UIManagement.Instance.roomname + ".json");
        }
        RoomElements = JObject.Parse(s);

        List<LightDetail> lights = new List<LightDetail>();
        foreach (JToken t in RoomElements["Lights"]) {
            JObject light = t as JObject;
            LightDetail d = new LightDetail();
            d.id = light["id"].ToString();
            d.name = light["name"].ToString();
            d.posx = (LocHorizontal)Enum.Parse(typeof(LocHorizontal), light["posx"].ToString().ToLower());
            d.posy = (LocVertical)Enum.Parse(typeof(LocVertical), light["posy"].ToString().ToLower());
            d.posz = (LocDepth)Enum.Parse(typeof(LocDepth), light["posz"].ToString().ToLower());
            d.fixedPosition = Boolean.Parse(light["fixed"].ToString());
            lights.Add(d);
        }
        gameObject.GetComponentInChildren<LightManagement>().lights = lights.ToArray();
        gameObject.GetComponentInChildren<LightManagement>().SetUp();


        List<SmartPlugDetail> sp = new List<SmartPlugDetail>();
        foreach (JToken t in RoomElements["SmartPlugs"])
        {
            JObject smartplug = t as JObject;
            SmartPlugDetail d = new SmartPlugDetail();
            d.name = smartplug["name"].ToString();
            d.position = new Vector3(float.Parse(smartplug["posx"].ToString()), float.Parse(smartplug["posy"].ToString()), float.Parse(smartplug["posz"].ToString()));
            sp.Add(d);
        }
        gameObject.GetComponentInChildren<SmartPlugManagement>().smartPlugs = sp.ToArray();
        gameObject.GetComponentInChildren<SmartPlugManagement>().SetUp();


        List<Voice> voices = new List<Voice>();
        foreach (JToken t in RoomElements["Voices"])
        {
            JObject voice = t as JObject;
            Voice d = new Voice();
            d.name = voice["Name"].ToString();
            d.language = voice["Language"].ToString();
            d.gender = voice["Gender"].ToString();
            d.alias = voice["Alias"].ToString();
            voices.Add(d);
        }
        gameObject.GetComponentInChildren<TextToSpeechManagement>().voices = voices.ToArray();
        gameObject.GetComponentInChildren<TextToSpeechManagement>().SetUp();


        List<SmartObject> sos = new List<SmartObject>();
        foreach (JToken t in RoomElements["SmartObects"])
        {
            SmartObject d = new SmartObject();
            d.name = t.ToString();
            d.iseventopen = false;
            d.isstreaming = false;
            sos.Add(d);
        }
        gameObject.GetComponentInChildren<SmartToyManagement>().smartObjects = sos.ToArray();
        gameObject.GetComponentInChildren<SmartToyManagement>().SetUp();
    }

    public void ExitSimulation() {
        SceneManager.LoadSceneAsync(1);
    }

}
