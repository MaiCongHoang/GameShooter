using UnityEngine;

public class Star : MonoBehaviour
{
    [SerializeField] float speed = 10f;

    [SerializeField] GameManager manager;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= new Vector3(0, speed, 0) * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameManager.instance.IncreaseScore(10);
            Destroy(gameObject);
        }

    }
}
