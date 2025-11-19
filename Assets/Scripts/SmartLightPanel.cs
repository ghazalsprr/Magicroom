using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SmartLightPanel : MonoBehaviour
{
    public Text Lightname;
    public Text LightIntensity;
    public Image LightColor;
    public LightController SelectedLight;

    public static SmartLightPanel instance;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            transform.GetChild(3).gameObject.SetActive(false);
        }
        else
        {
            DestroyImmediate(gameObject);
        }
    }

    // Start is called before the first frame update
    public void startPanel(LightController control)
    {
        SelectedLight = control;
        LightIntensity.text = control.LightElement.intensity.ToString();
        LightColor.color = control.LightElement.color;
        Lightname.text = control.name;
        transform.GetChild(3).gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (SelectedLight != null)
        {
            LightColor.color = SelectedLight.LightElement.color;
            LightIntensity.text = SelectedLight.LightElement.intensity.ToString();
        }
    }
    public void Unselect()
    {
        SelectedLight = null;
        transform.GetChild(3).gameObject.SetActive(false);
    }
}
