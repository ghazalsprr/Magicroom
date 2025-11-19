using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class SmartPlugManagement : MonoBehaviour
{

    public SmartPlugDetail[] smartPlugs;

    private int Port;

    private HttpListener _listener;

    private string id = "";
    private string command = "";


    private void Awake()
    {
        Port = 7071;
    }


    // Start is called before the first frame update
    public void SetUp()
    {
        foreach (SmartPlugDetail l in smartPlugs)
        {
            l.prefab = Instantiate(Resources.Load("Models/" + l.name, typeof(GameObject))) as GameObject;
            //GameObject g = GameObject.Instantiate(l.prefab);

            l.prefab.transform.position = l.position;
            l.prefab.transform.parent = transform;
            l.prefab.name = l.name;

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
            GameObject g = GameObject.Find(id);
            if(g != null) {
                if (g.GetComponent<SmartPlugCommander>() != null) {
                    if (command == "ON") {
                        g.GetComponent<SmartPlugCommander>().TurnOn();
                    }
                    if (command == "OFF")
                    {
                        g.GetComponent<SmartPlugCommander>().TurnOff();
                    }
                }
            }


            id = "";
            command = "";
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
            Debug.Log(comm["type"]);
            Debug.Log(comm["command"]);
            Debug.Log(comm["id"]);
            if (comm["type"].ToString() == "SmartPlugCommand")
            {
                if (comm["id"] != null)
                {
                    id = comm["id"].ToString();
                    command = comm["command"].ToString().ToUpper();
                }
                SetResponse(response, "ok", 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["type"].ToString() == "SmartPlugDiscovery")
            {

                JObject responsecontent = new JObject();
                responsecontent["status"] = "ok";
                JArray arr = new JArray();
                foreach (SmartPlugDetail l in smartPlugs)
                {
                    arr.Add(l.name);
                }
                responsecontent["configuration"] = arr;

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
public class SmartPlugDetail
{
    public string name;
    public Vector3 position;
    public GameObject prefab;
}