using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LightController : MonoBehaviour
{

    public Light LightElement;
    public string lightname;

    Camera maincamera;

    private void Start()
    {
        maincamera = Camera.main;
    }

    // Start is called before the first frame update
    public void SetUp(string lname)
    {
        lightname = lname;
        name = lightname;
    }

    public void SetColor(Color c, float intensity) {
        LightElement.color = c;
        LightElement.intensity = intensity;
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
                if (Physics.Raycast(ray, out hit, 100000000000))
                {
                    Transform objectHit = hit.transform;
                    Debug.Log("Raycast hit " + objectHit.name);
                    // Do something with the object that was hit by the raycast.
                    if (objectHit.gameObject == gameObject)
                    {
                        SmartLightPanel.instance.startPanel(this);
                    }
                    else
                    {
                        if (objectHit.gameObject.GetComponent<LightController>() == null)
                        {
                            SmartLightPanel.instance.Unselect();
                        }
                    }
                }
            }
        }


    }
}
