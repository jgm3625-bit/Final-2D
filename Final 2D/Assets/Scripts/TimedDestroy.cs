using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _lifetime = 1.0f;
    private float _timeRemaining;
    private void Start()
    {
        _timeRemaining = _lifetime;
    }
    private void Update()
    {
        _timeRemaining -= Time.deltaTime;
        if (_timeRemaining <= 0.0f)
        {
            Destroy(gameObject);
        }
    }
}
