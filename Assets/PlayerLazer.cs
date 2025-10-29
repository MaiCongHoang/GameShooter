using UnityEngine;

public class PlayerLazer : MonoBehaviour
{
    [SerializeField] float lazerSpeed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0, lazerSpeed, 0) * Time.deltaTime;
    }
}
