using UnityEngine;

public class Meteor : MonoBehaviour
{
    [SerializeField] float speed = 10f;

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
            GameManager.instance.InitiateGameOver();
            Destroy(gameObject);
            Destroy(collision.gameObject);
        } 
        if (collision.gameObject.tag == "Lazer")
        {
            Destroy(gameObject);
            Destroy(collision.gameObject);
        } 

    }
}
