using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 5f;
    public Vector3 direction_right = new Vector3(1, 0, 0);
    public Vector3 direction_left= new Vector3(-1, 0, 0);
    public Vector3 direction_down= new Vector3(0, 1, 0);
  

    void Start()
    {
        
    }

    void Update()
    {
        // Moves automatically in the specified direction
        transform.Translate(direction_right * speed * Time.deltaTime);
        transform.Translate(direction_left * speed * Time.deltaTime);
        transform.Translate(direction_left * speed * Time.deltaTime);
        transform.Translate(direction_right * speed * Time.deltaTime);
        transform.Translate(direction_down * speed * Time.deltaTime);
        transform.Translate(direction_down * speed * Time.deltaTime);
        
    }
}
