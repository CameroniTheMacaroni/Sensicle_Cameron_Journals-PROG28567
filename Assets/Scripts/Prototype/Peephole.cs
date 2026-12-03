using UnityEngine;
using UnityEngine.InputSystem;

public class Peephole : MonoBehaviour
{
    public Vector2 mousepos;
    public float rotation;
    public Vector3 newRotation;

    public GameObject player;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        mousepos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        //mousepos = Camera.main.WorldToScreenPoint(Mouse.current.position.ReadValue()).normalized;

        mousepos -= (Vector2) player.transform.position;

        rotation = Mathf.Atan2(mousepos.y, mousepos.x) - 90;
        rotation *= Mathf.Rad2Deg;

        newRotation = transform.eulerAngles;
        newRotation.z = rotation;
        transform.eulerAngles = newRotation;

    }
}
