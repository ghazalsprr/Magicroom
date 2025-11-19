using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class SmartToyManagement : MonoBehaviour
{
    public static Dictionary<string, string> tags;

    public SmartObject[] smartObjects;

    private int Port;

    private HttpListener _listener;

    private string id = "";
    private JArray effecttoapply = new JArray();
    private string address = "";
    private List<SmartObjectController> toysConfig;

    private void Awake()
    {
        Port = 7081;
    }

    private Dictionary<string, string> GetTagList()
    {
        Dictionary<string, string> result = new Dictionary<string, string>();
        string s = File.ReadAllText(Application.streamingAssetsPath + Path.DirectorySeparatorChar + "Rooms" + Path.DirectorySeparatorChar + "IdentifiableTagsList.json");
        JArray obj = JArray.Parse(s);
        foreach (JObject o in obj)
        {
            result.Add(o["tag"].ToString(), o["alias"].ToString());
        }
        return result;
    }

    // Start is called before the first frame update
    public void SetUp()
    {
        //tags = new Dictionary<string, string>();
        //tags.Add("tag1", "code1");
        //tags.Add("tag2", "code2");
        tags = GetTagList();
        toysConfig = new List<SmartObjectController>();
        foreach (SmartObject s in smartObjects)
        {
            s.prefab = Instantiate(Resources.Load("Models/" + s.name, typeof(GameObject))) as GameObject;
            //GameObject g = GameObject.Instantiate(s.prefab);
            Vector3 pos = UnityEngine.Random.insideUnitSphere;
            pos.y = -3.57f;
            s.prefab.transform.position = pos;
            s.prefab.transform.parent = transform;
            s.prefab.name = s.name;
            s.prefab.GetComponent<SmartObjectController>().SetUp("Era");
            toysConfig.Add(s.prefab.GetComponent<SmartObjectController>());
        }
        _listener = new HttpListener();
        _listener.Prefixes.Add("http://localhost:" + Port.ToString() + "/");
        _listener.Prefixes.Add("http://" + GetLocalIPAddress() + ":" + Port.ToString() + "/");
        _listener.Start();
        _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
    }

    private void OnDestroy()
    {
        if (_listener != null)
        {
            _listener.Close();
        }
    }

    private void Update()
    {
        if (id != "")
        {
            foreach (SmartObjectController soc in toysConfig)
            {
                if (soc.Configuration["id"].ToString() == id)
                {
                    soc.ExecuteCommand(effecttoapply);
                    id = "";
                    effecttoapply = new JArray();
                    break;
                }
            }
        }
    }

    private string GetLocalIPAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                return ip.ToString();
            }
        }
        throw new Exception("No network adapters with an IPv4 address in the system!");
    }

    private void ListenerCallback(IAsyncResult result)
    {
        HttpListener listener = (HttpListener)result.AsyncState;
        HttpListenerContext context = listener.EndGetContext(result);
        HttpListenerRequest request = context.Request;
        string contentread = new StreamReader(request.InputStream).ReadToEnd();
        Debug.LogError(contentread);
        HttpListenerResponse response = context.Response;

        try
        {
            JObject comm = JObject.Parse(contentread);
            Debug.Log(comm["action"]);
            Debug.Log(comm["address"]);
            Debug.Log(comm["id"]);
            Debug.Log(comm["type"]);
            if (comm["action"].ToString() == "subscribeEvent")
            {
                /*{
                "action": "subscribeEvent",
  "id": "1934415",
  "address": "http://localhost:7007/ReceiveEvent",
  "type": "TCP"
}*/
                foreach (SmartObjectController soc in toysConfig)
                {
                    if (soc.Configuration["id"].ToString() == comm["id"].ToString())
                    {
                        soc.EventActive(comm["address"].ToString(), comm["type"].ToString());
                        break;
                    }
                }

                SetResponse(response, "ok", 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["action"].ToString() == "unsubscribeEvent")
            {
                foreach (SmartObjectController soc in toysConfig)
                {
                    if (soc.Configuration["id"].ToString() == comm["id"].ToString())
                    {
                        soc.EventClose(comm["address"].ToString(), comm["type"].ToString());
                        break;
                    }
                }

                SetResponse(response, "ok", 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["action"].ToString() == "registerApp")
            {
                dynamic responsecontent = new ExpandoObject();
                //return the list of all smart toys
                //{ "status":"ok","rfids":{"21fea619":"terminator","11111111":"lukebadge","81f59a49":"I","d150e219":"Mat18"},"toys":[{"actuators":{"lights":[{"Brightness":0,"Color":"","Id":"leds hasn't an associate name"}],"motors":[],"sounds":{"buzzers":{"ids":[],"sounds":[]},"speakers":{"ids":[],"sounds":[]}}},"commands":[{"name":"light","parameters":{"type":"object","properties":{"id":{"type":["string","null"]},"color":{"type":"string"},"brightness":{"type":"integer"}}}},{"name":"sequencedColor","parameters":{"type":"object","properties":{"color":{"type":"string"},"speed":{"type":"integer"}}}},{"name":"fadeContinuous","parameters":{"type":"object","properties":{"color":{"type":"string"},"speed":{"type":"integer"}}}},{"name":"fadeIn","parameters":{"type":"object","properties":{"speed":{"type":"integer"},"color":{"type":"string"}}}},{"name":"fadeOut","parameters":{"type":"object","properties":{"speed":{"type":"integer"}}}},{"name":"rainbow","parameters":{"type":"object","properties":{"period":{"type":"integer"}}}},{"name":"oneledpath","parameters":{"type":"object","properties":{"color":{"type":"string"}},"required":["color"]}}],"effects":[],"sensors":{"buttons":[],"capacitives":[],"kinematics":[],"rfids":[{"Code":"","Id":"0"}]},"Id":"1934415","Information":{"deviceState":{"battery":0,"eventChannel":{"url":"0.0.0.0:0"},"freeHeap":21032,"network":{"availableCredentials":["myfilessid","I3Lab","CRC-Stanza","I3Lab-IoT","PallaMagica","MAGIKA"],"ip":"192.168.100.171","ssid":"I3Lab"},"stateChannel":{"frequency":0,"url":"0.0.0.0:0"},"uptime":9869},"information":{"deviceModel":"Luminous Oracle","id":"1934415","mdnsAddress":"lumioracle_4415","mdnsService":"smartobject","productId":"123456_smartobject_ABCDEF","softwareVersion":{"arduinoCore":"2_6_3","compiledAt":"Jul 16 2020 09:31:22","espSdk":"2.2.2-dev(38a443e)","smartifier":"0.3.0-75-gd71891d-dirty"}}},"Ip":"http://192.168.100.171","Name":"Luminous Oracle"}]}
                responsecontent.status = "ok";
                /*string rfids = "{";
                foreach (string s in tags.Keys) {
                    rfids = rfids + "'" + s + "':'" + tags[s] + "',";
                }
                if (tags.Count > 0) {
                    rfids = rfids.Substring(0, rfids.Length - 1);
                }
                rfids += "}";
                responsecontent["rfids"] = rfids;*/
                responsecontent.rfids = tags;
                JArray toys = new JArray();
                foreach (SmartObjectController o in toysConfig)
                {
                    toys.Add(o.State);
                }
                responsecontent.toys = toys;
                SetResponse(response, JsonConvert.SerializeObject(responsecontent), 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["action"].ToString() == "unregisterApp")
            {
                SetResponse(response, "ok", 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["action"].ToString() == "sendCommand")
            {
                //perform an action over a smart object
                /*
                 * {
  "action": "sendCommand",
  "id": "1934415",
  "effects": [
    {
      "name": "rainbow",
      "parameters": {
        "period": 30
      }
    }
  ]
}
                 */
                id = comm["id"].ToString();
                effecttoapply = comm["effects"] as JArray;

                SetResponse(response, "ok", 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["action"].ToString() == "updateStatus")
            {
                //return the state of a single smart object

                /*
                 * {"toys":[{"actuators":{"lights":[{"Brightness":0,"Color":"","Id":"leds hasn't an associate name"}],"motors":[],"sounds":{"buzzers":{"ids":[],"sounds":[]},"speakers":{"ids":[],"sounds":[]}}},"commands":[{"name":"light","parameters":{"type":"object","properties":{"id":{"type":["string","null"]},"color":{"type":"string"},"brightness":{"type":"integer"}}}},{"name":"sequencedColor","parameters":{"type":"object","properties":{"color":{"type":"string"},"speed":{"type":"integer"}}}},{"name":"fadeContinuous","parameters":{"type":"object","properties":{"color":{"type":"string"},"speed":{"type":"integer"}}}},{"name":"fadeIn","parameters":{"type":"object","properties":{"speed":{"type":"integer"},"color":{"type":"string"}}}},{"name":"fadeOut","parameters":{"type":"object","properties":{"speed":{"type":"integer"}}}},{"name":"rainbow","parameters":{"type":"object","properties":{"period":{"type":"integer"}}}},{"name":"oneledpath","parameters":{"type":"object","properties":{"color":{"type":"string"}},"required":["color"]}}],"effects":[{"EffectName":"rainbow","Id":9,"Target":["-1"]}],"sensors":{"buttons":[],"capacitives":[],"kinematics":[],"rfids":[{"Code":"","Id":"0"}]},"Id":"1934415","Information":{"deviceState":{"battery":0,"eventChannel":{"url":"0.0.0.0:0"},"freeHeap":20968,"network":{"availableCredentials":["myfilessid","I3Lab","CRC-Stanza","I3Lab-IoT","PallaMagica","MAGIKA"],"ip":"192.168.100.171","ssid":"I3Lab"},"stateChannel":{"frequency":0,"url":"0.0.0.0:0"},"uptime":10586},"information":{"deviceModel":"Luminous Oracle","id":"1934415","mdnsAddress":"lumioracle_4415","mdnsService":"smartobject","productId":"123456_smartobject_ABCDEF","softwareVersion":{"arduinoCore":"2_6_3","compiledAt":"Jul 16 2020 09:31:22","espSdk":"2.2.2-dev(38a443e)","smartifier":"0.3.0-75-gd71891d-dirty"}}},"Ip":"http://192.168.100.171","Name":"Luminous Oracle"}]}
                 */

                JObject responsecontent = new JObject();
                JArray ar = new JArray();

                foreach (SmartObjectController soc in toysConfig)
                {
                    if (soc.Configuration["id"].ToString() == comm["id"].ToString())
                    {
                        ar.Add(soc.State);
                        break;
                    }
                }

                responsecontent["toys"] = ar;

                SetResponse(response, responsecontent.ToString(Newtonsoft.Json.Formatting.None), 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else
            {
                throw new Exception("Wrong format");
            }
        }
        catch (Exception ex)
        {
            Debug.Log(ex.Message);
            SetResponse(response, "not found ", 404);
            response.Close();
            _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
        }
    }

    private void SetResponse(HttpListenerResponse response, string body, int status)
    {
        response.StatusCode = status;
        string responseString = body;
        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
        response.ContentLength64 = buffer.Length;
        Stream output = response.OutputStream;
        output.Write(buffer, 0, buffer.Length);
    }
}

[Serializable]
public class SmartObject
{
    public string name;
    public bool isstreaming;
    public bool iseventopen;
    public GameObject prefab;
}