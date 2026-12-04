using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.

    [SerializeField] private float _speed = 5.0f ;
    [SerializeField] private float _jump = 8.0f;
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private bool _facingLeft;
    private bool _isGrounded;


    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

    }
    private void Update()
    { 
        float horizontal = Input.GetAxis("Horizontal");
        _rb.linearVelocity = new Vector2(horizontal * _speed, _rb.linearVelocity.y);
        if (horizontal < 0.0f)
        {
            _facingLeft = true;
        }
        else if (horizontal > 0.0f)
        {
            _facingLeft = false;
        }
        _spriteRenderer.flipX = _facingLeft;
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jump);
            _isGrounded = false;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }
        _animator.SetBool("running", Mathf.Abs(horizontal) > 0.1f && _isGrounded);
        _animator.SetBool("jumping", !_isGrounded);
    }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        Debug.Log("1. Kick pressed, facingLeft = " + _facingLeft);
        _animator.SetTrigger("kick");
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }


        // Set animation parameter.

        // Either activate left or right kick based on character facing
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Platform"))
        {
            _isGrounded = false;
        }
    }
    private void CheckGround(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Platform"))
        {
            for(int i = 0; i < collision.contactCount; i++)
            {
               if (collision.GetContact(i).normal.y > 0.5f)
                {
                    _isGrounded = true;
                    return;
                }
            }
        }
    }
}
// ------------------------------------------------------------------------
// Use a built-in Unity method to detect COLLISION.
// Use this to avoid allowing the Player to double jump- they should
//      collide with an object with the Ground tag before being able to
//      jump again.

