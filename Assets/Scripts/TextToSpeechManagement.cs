using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TextToSpeechManagement : MonoBehaviour
{
    public Voice[] voices;
    public bool mute = false;
    public Button mutebutton;

    private int Port;

    private HttpListener _listener;

    private string id = "";
    private string text = "";
    private string address = "";

    private void Awake()
    {
        Port = 7073;
        ColorBlock c = mutebutton.colors;
        c.normalColor = Color.grey;
        mutebutton.colors = c;
    }

    // Start is called before the first frame update
    public void SetUp()
    {
        foreach (Voice v in voices) {
            v.standardSentence = Resources.Load<AudioClip>("Audio/AudioTTS_" + v.name);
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
            Debug.Log(id);
            foreach (Voice v in voices)
            {
                if (v.alias == id || v.name == id)
                {
                    Debug.Log("Found" + v.alias);
                    id = "";
                    GetComponent<AudioSource>().clip = v.standardSentence;
                    GetComponent<AudioSource>().Play();
                    GetComponentInChildren<Text>().text = text;
                    text = "";
                    StartCoroutine(SendMessage(v.standardSentence.length));
                    return;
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
            Debug.Log(comm["activityAddress"]);
            Debug.Log(comm["text"]);
            Debug.Log(comm["voice"]);
            if (comm["action"].ToString() == "speechSynthesis")
            {
                if (comm["voice"] != null)
                {
                    id = comm["voice"].ToString();
                    address = comm["activityAddress"].ToString();
                    text = comm["text"].ToString();

                    Debug.Log(id);
                    Debug.Log(address);
                    Debug.Log(text);
                    Debug.Log("Hi");
                }
                SetResponse(response, "ok", 200);
                response.Close();
                _listener.BeginGetContext(new AsyncCallback(ListenerCallback), _listener);
                return;
            }
            else if (comm["action"].ToString() == "getVoicesList")
            {
                JObject responsecontent = new JObject();
                JArray arr = new JArray();
                foreach (Voice v in voices)
                {
                    JObject o = new JObject();
                    o["name"] = v.name;
                    o["alias"] = v.alias;
                    o["language"] = v.language;
                    o["gender"] = v.gender;
                    arr.Add(o);
                }
                responsecontent["voices"] = arr;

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

    private IEnumerator SendMessage(float delay)
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("Send Ack for endspeech at " + address);
        WWWForm form = new WWWForm();
        form.AddField("status", "OK");
        UnityWebRequest www = UnityWebRequest.Post(address, form);
        yield return www.SendWebRequest();

        address = "";
        if (www.isNetworkError || www.isHttpError)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log("Send Back Ack for successful end speak");
        }
        GetComponentInChildren<Text>().text = text;
    }

    public void muteaudio() {
        mute = !mute;
        if (mute)
        {
            ColorBlock c = mutebutton.colors;
            c.selectedColor = Color.red;
            mutebutton.colors = c;
            GetComponent<AudioSource>().volume = 0;
        }
        else {
            ColorBlock c = mutebutton.colors;
            c.selectedColor = Color.grey;
            mutebutton.colors = c;
            GetComponent<AudioSource>().volume = 1;
        }
    }
}

[Serializable]
public class Voice
{
    public string name;
    public string language;
    public string gender;
    public string alias;
    public AudioClip standardSentence;
}