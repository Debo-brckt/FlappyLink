using UnityEngine;

public class PillarMouvement : MonoBehaviour
{
    // créer une variable pour la vitesses de deplacement du pilier sur l'axe X
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float DeadZone = -10.0f; 
    void Start()
    {
        
    }

    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
        if (transform.position.x < DeadZone)
        {
            Destroy(gameObject);
        }
    }
}
