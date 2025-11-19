using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SmartPlugCommander : MonoBehaviour
{
    ParticleSystem particles;

    public bool isActive;

    Camera maincamera;
    // Start is called before the first frame update
    void Start()
    {
        maincamera = Camera.main;
        particles = GetComponent<ParticleSystem>();
        ParticleSystem.MainModule pm = particles.main;
        pm.playOnAwake = false;
        isActive = false;
    }

    public void TurnOn() {
        particles.Play();
        isActive = true;
    }
    public void TurnOff()
    {
        particles.Stop();
        isActive = true;
    }

    void Update()
    {
        RaycastHit hit;
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (Input.GetMouseButton(0))
            {
                Ray ray = maincamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray,out hit, 100))
                {
                    Transform objectHit = hit.transform;
                    // Do something with the object that was hit by the raycast.
                    if (objectHit.gameObject == gameObject)
                    {
                        SmartPlugPanel.instance.startPanel(this);
                    }
                    else
                    {
                        SmartPlugPanel.instance.Unselect();
                    }
                }
            }
        }


    }
}
