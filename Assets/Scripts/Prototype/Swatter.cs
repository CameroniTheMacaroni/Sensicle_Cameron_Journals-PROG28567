using System.Net.Http.Headers;
using UnityEngine;
using UnityEngine.InputSystem;

public class Swatter : MonoBehaviour
{
    public Vector3 mousePos;
    public float zPos = -1;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePos.z = zPos;
        transform.position = mousePos;

    }
}
