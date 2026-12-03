using Unity.Hierarchy;
using UnityEngine;

public class Shadow : MonoBehaviour
{
    public GameObject player;

    public float rotation;
    public float orbitDistance = 0.8f;
    public float offset = 90;
    public Vector3 newRotation;

    public Vector2 playerPosRelativeToSelf;
    public Vector2 newPosition;

    public Vector2 startingPos;

    void Start()
    {
        startingPos = (Vector2)transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        playerPosRelativeToSelf = (Vector2) player.transform.position - startingPos;

        rotation = Mathf.Atan2(playerPosRelativeToSelf.y, playerPosRelativeToSelf.x) - offset;
        rotation *= Mathf.Rad2Deg;
        rotation = Mathf.Round(rotation % 360);
       

        newRotation = transform.eulerAngles;
        newRotation.z = rotation;
        transform.eulerAngles = newRotation;

         Debug.DrawLine(startingPos, (playerPosRelativeToSelf * -1).normalized + startingPos, Color.red);

        transform.position = (playerPosRelativeToSelf * -1).normalized + startingPos;
        

    }
}
