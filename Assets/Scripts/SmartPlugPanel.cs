using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SmartPlugPanel : MonoBehaviour
{
    public Text SPName;
    public Toggle isActive;
    public SmartPlugCommander SelectedPlug;

    public static SmartPlugPanel instance;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            transform.GetChild(2).gameObject.SetActive(false);
        }
        else {
            DestroyImmediate(gameObject);
        }
    }

    // Start is called before the first frame update
    public void startPanel(SmartPlugCommander control)
    {
        SelectedPlug = control;
        SPName.text = control.name;
        isActive.isOn = control.isActive;
        transform.GetChild(2).gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (SelectedPlug != null) {
            isActive.isOn = SelectedPlug.isActive;
            if (SelectedPlug.isActive)
            {
                ColorBlock cb = isActive.colors;
                cb.disabledColor = Color.green;
                isActive.colors = cb;
            }
            else
            {
                ColorBlock cb = isActive.colors;
                cb.disabledColor = Color.red;
                isActive.colors = cb;
            }
        }
    }
    public void Unselect()
    {
        SelectedPlug = null;
        transform.GetChild(2).gameObject.SetActive(false);
    }
}
