using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveByDragAndDrop : MonoBehaviour
{
    bool OnDrag = false;
    Camera maincamera;
    // Start is called before the first frame update
    void Start()
    {
        OnDrag = false;
        maincamera = Camera.main;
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
                if (Physics.Raycast(ray, out hit))
                {
                    Transform objectHit = hit.transform;
                    // Do something with the object that was hit by the raycast.
                    if (objectHit.gameObject == gameObject)
                    {
                        OnDrag = true;
                        gameObject.GetComponent<Rigidbody>().isKinematic = true;
                    }
                    else
                    {
                        OnDrag = false;
                        gameObject.GetComponent<Rigidbody>().isKinematic = false;

                    }
                }
            }
        }
        if (OnDrag) {
            if (Input.GetKey(KeyCode.UpArrow)) {
                transform.position = transform.position + Vector3.forward * 0.1f;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                transform.position = transform.position - Vector3.forward * 0.1f;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                transform.position = transform.position + Vector3.right * 0.1f;
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                transform.position = transform.position - Vector3.right * 0.1f;
            }
            if (Input.GetKey(KeyCode.PageUp))
            {
                transform.position = transform.position + Vector3.up * 0.1f;
            }
            if (Input.GetKey(KeyCode.PageDown))
            {
                transform.position = transform.position - Vector3.up * 0.1f;
            }
            if (Input.GetKey(KeyCode.W)) {
                transform.Rotate(transform.right, 1); 
            }
            if (Input.GetKey(KeyCode.S))
            {
                transform.Rotate(transform.right, -1);
            }
            if (Input.GetKey(KeyCode.A))
            {
                transform.Rotate(transform.forward, 1);
            }
            if (Input.GetKey(KeyCode.D))
            {
                transform.Rotate(transform.forward, -1);
            }

            if (GetComponent<SmartObjectController>() != null) { 
                //Send info through streaming
            }
        }
    }
}
