using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    // Add a member variable to represent the timer.
    private float _timeRemaining;
    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer
        _timeRemaining = _lifetime;
    }

    private void Update()
    {
        _timeRemaining -= Time.deltaTime;
        if (_timeRemaining <= 0.0f)
        {
            gameObject.SetActive(false);
        }
    }
    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("2. Kick touched: " + other.name);
        Kickable item = other.GetComponent<Kickable>();
        if (item != null)
        {
            item.Kick(_kickAmount);
        }
    }
    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
}