using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManger : MonoBehaviour
{

    private void Start()
    {
        Dropdown d = gameObject.GetComponentInChildren<Dropdown>();
        d.ClearOptions();
        List<string> rooms = new List<string>();

        string[] files = Directory.GetFiles(Application.streamingAssetsPath + Path.DirectorySeparatorChar + "Rooms", "*.json");
        foreach (string s in files) {
            string roomname = s.Split(Path.DirectorySeparatorChar).Last().Split('.')[0];
            rooms.Add(roomname);
        }

        d.AddOptions(rooms);
        UIManagement.Instance.roomname = rooms[0];
    }
    public void setRoom(Dropdown me) {
        UIManagement.Instance.roomname = me.options[me.value].text;
    }

    public void StartSimultation() {
        SceneManager.LoadSceneAsync(2);
    }
}
