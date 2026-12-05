using UnityEngine;

public class TriggerScoreScript : MonoBehaviour
{
    private ScoreScript _scoreScript;

    private void Start()
    {
        _scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();
    }
    void OnTriggerEnter2D(Collider2D colliderInfo)
    {
        _scoreScript.AddScore();
    }
}
