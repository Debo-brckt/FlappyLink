using UnityEngine;

public class PillarMouvement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    void Start()
    {
        
    }

    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
    }
}
