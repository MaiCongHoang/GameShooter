using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float maxSpeed = 5f;
    float shipBoundaryRadius = 0.5f;

    [SerializeField] GameObject lazer;

    void Start()
    {
        
    }

    void Update()
    {
float moveX = Input.GetAxis("Horizontal") * maxSpeed * Time.deltaTime;
float moveY = Input.GetAxis("Vertical") * maxSpeed * Time.deltaTime;

Vector3 pos = transform.position;
pos.x += moveX;
pos.y += moveY;

transform.position = pos;


        if(pos.y+shipBoundaryRadius > Camera.main.orthographicSize) {
            pos.y = Camera.main.orthographicSize - shipBoundaryRadius;
        }
        if(pos.y-shipBoundaryRadius < -Camera.main.orthographicSize) {
            pos.y = -Camera.main.orthographicSize + shipBoundaryRadius;
        }

        float screenRatio = (float)Screen.width / (float)Screen.height;
        float widthOrtho = Camera.main.orthographicSize * screenRatio;

        if(pos.x+shipBoundaryRadius > widthOrtho) {
            pos.x = widthOrtho - shipBoundaryRadius;
        }
        if(pos.x-shipBoundaryRadius < -widthOrtho) {
            pos.x = -widthOrtho + shipBoundaryRadius;
        }

        transform.position = pos;

        if (Input.GetButtonDown("FireLazer")) {
            Instantiate(lazer, transform.position, Quaternion.identity);
        }
        

    }
}
