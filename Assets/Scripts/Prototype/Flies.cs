using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class Flies : MonoBehaviour
{
    public Vector3 referencePoint;
    public Vector2 startPos;
    public Vector2 mousePos;
    public float cameraWidth = 0.4f;
    public float cameraHeight = 0.3f;
    public float speed;
    public bool isFacingRight;
    public float clickRange = 1f;

    public GameObject player;



    void Start()
    {
        referencePoint = player.transform.position;
        startMoving(referencePoint);
    }

    
    void Update()
    {
        referencePoint = player.transform.position;
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (isFacingRight)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }

        if (isFacingRight && transform.position.x >= referencePoint.x + cameraWidth)
        {
            isFacingRight = false;
        }
        else if (!isFacingRight && transform.position.x <= referencePoint.x + cameraWidth * -1)
        {
            isFacingRight =true;
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame && Vector2.Distance(transform.position, mousePos) < clickRange)
        {
            this.gameObject.SetActive(false);
        }

        Vector3 newPos = transform.position;
        newPos.z = -2;
        transform.position = newPos;
    }

    public void startMoving(Vector3 point)
    {
        startPos = new Vector2(Random.Range(cameraWidth * -1, cameraWidth), Random.Range(cameraHeight * -1, cameraHeight));
        isFacingRight = true;
        transform.position = (Vector3) startPos + point;
    }
}
