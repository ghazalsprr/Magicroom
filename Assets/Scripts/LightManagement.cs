using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class LightManagement : MonoBehaviour
{
    public GameObject LightPrefabFix;
    public GameObject LightPrefabPortable;

    public LightDetail[] lights;

    private int Port;

    private HttpListener _listener;

    private string colorstring = "";
    private string id = "";
    private string location = "";
    private float intensity = -1;


    private void Awake()
    {
        Port = 7070;
    }


    // Start is called before the first frame update
    public void SetUp()
    {
        int index = 0;
        foreach (LightDetail l in lights) {
            if (l.fixedPosition)
            {
                GameObject g = GameObject.Instantiate(LightPrefabFix);
                float posx = 0;
                float posy = 0;
                float posz = 0;
                switch (l.posx)
                {
                    case LocHorizontal.right:
                        posx = 5;
                        break;
                    case LocHorizontal.middle:
                        posx = 0;
                        break;
                    case LocHorizontal.left:
                        posx = -5;
                        break;
                }
                switch (l.posy)
                {
                    case LocVertical.bottom:
                        posy = -3.57f;
                        break;
                    case LocVertical.middle:
                        posy = 0;
                        break;
                    case LocVertical.top:
                        posy = 3.57f;
                        break;
                }
                switch (l.posz)
                {
                    case LocDepth.front:
                        posz = 2.5f;
                        break;
                    case LocDepth.middle:
                        posz = 0;
                        break;
                    case LocDepth.back:
                        posz = -2.5f;
                        break;
                }
                g.transform.position = new Vector3(posx, posy, posz);
                g.transform.parent = transform;
                g.GetComponent<LightController>().SetUp(l.name);
            }
            else {
                GameObject g = GameObject.Instantiate(LightPrefabPortable);
                g.transform.position = new Vector3(-6 + index, -3.57f, 0);
                g.transform.parent = transform;
                g.GetComponent<LightController>().SetUp(l.name);
            }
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
        if (colorstring != "") {
            Color c = Color.black;
            ColorUtility.TryParseHtmlString(colorstring, out c);
            List<GameObject> selectedLights = new List<GameObject>();
            Debug.Log(location);
            if (location == null || location == "")
            {
                selectedLights.Add(GameObject.Find(id));
            }
            else
            {
                /*string[] loc = location.ToString().ToLower().Split(';');
                LocHorizontal lh = (LocHorizontal)Enum.Parse(typeof(LocHorizontal), loc[0]);
                LocVertical lv = (LocVertical)Enum.Parse(typeof(LocVertical), loc[2]);
                LocDepth ld = (LocDepth)Enum.Parse(typeof(LocDepth), loc[1]);*/

                Location loc = JsonConvert.DeserializeObject<Location>(location.ToString());

                LocHorizontal lh = loc.horizontal;
                LocVertical lv = loc.vertical;
                LocDepth ld = loc.depth;

                foreach (LightDetail l in lights)
                {
                    if (lh != LocHorizontal.all && lh != l.posx)
                    {
                        continue;
                    }
                    if (lv != LocVertical.all && lv != l.posy)
                    {
                        continue;
                    }
                    if (ld != LocDepth.all && ld != l.posz)
                    {
                        continue;
                    }
                    if (!selectedLights.Contains(GameObject.Find(l.name)))
                    {
                        selectedLights.Add(GameObject.Find(l.name));
                    }
                }
            }

            foreach (GameObject g in selectedLights)
            {
                g.GetComponentInChildren<LightController>().SetColor(c, intensity);
            }

            location = "";
            id = "";
            colorstring = "";
            intensity = -1;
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
            Debug.Log(comm["color"]);
            Debug.Log(comm["brightness"]);
            Debug.Log(comm["id"]);
            Debug.Log(comm["location"]);
            if (comm["action"].ToString() == "lightCommand")
            {
                if (comm["id"] != null)
                {
                    id = comm["id"].ToString();
                }
                if (comm["location"] != null)
                {
                    location = comm["location"].ToString();
                }
                intensity = 0.5f * float.Parse(comm["brightness"].ToString()) / 100;
                colorstring = comm["color"].ToString();
                
                

                SetResponse(response, "ok", 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["action"].ToString() == "getConfiguration") {

                JObject responsecontent = new JObject();
                responsecontent["status"] = "ok";
                JArray arr = new JArray();
                foreach (LightDetail l in lights) {
                    JObject o = new JObject();
                    o["id"] = l.name;
                    o["location"] = new JObject();
                    o["location"]["horizontal"] = l.posx.ToString();
                    o["location"]["vertical"] = l.posy.ToString();
                    o["location"]["depth"] = l.posz.ToString();
                    arr.Add(o);
                }
                responsecontent["configuration"] = arr;

                SetResponse(response, responsecontent.ToString(Newtonsoft.Json.Formatting.None), 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else {
                throw new Exception("Wrong format");
            } 
        }
        catch(Exception ex)
        {
            SetResponse(response, "not found", 404);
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
public class LightDetail {
    public string name;
    public string id;
    public LocHorizontal posx;
    public LocVertical posy;
    public LocDepth posz;
    public bool fixedPosition = true;
}

[Serializable]
public class LightCommand
{
    public string action;
    public string color;
    public int brightness;
    public Location location = null;
    public string id = null;
}

[Serializable]
public class Location
{
    public LocVertical vertical;
    public LocHorizontal horizontal;
    public LocDepth depth;
}

public enum LocVertical { top, middle, bottom, all}
public enum LocHorizontal { right, middle, left, all}
public enum LocDepth { front, middle, back, all}