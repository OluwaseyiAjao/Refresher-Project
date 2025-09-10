using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class PlayerMovement: MonoBehaviour
{

    //movent values
    [Header("Movement Values")]
    [SerializeField] private float moveSpeed = 1.0f;
    [SerializeField] private float jumpSpeed = 10.0f;
    public bool isShift = false;
    
    //references
    Rigidbody rb;
    public Animator animator;
    
    
    
    // variables 
    Vector3 movementVector;
    
    [SerializeField] UnityEvent onJumped;
    [SerializeField] UnityEvent OnCollided;
    
    [SerializeField] Health health;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>();
        health.RestoreHealth();
    }

    // Update is called once per frame
    void Update()
    {
      animator.SetFloat("walkSpeed", movementVector.magnitude);
      animator.SetFloat("isFalling", rb.linearVelocity.y);
      
    }
       
    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
            animator.SetTrigger("Yump");
        }
            
        
    }
     
    
    public void OnMovement(InputAction.CallbackContext ctx) 
    {
            Vector2 inputVector = ctx.ReadValue<Vector2>();
            movementVector = new Vector3(inputVector.x, 0, inputVector.y);
        
        animator.transform.forward = movementVector.normalized;
        
    }

    public void OnRun(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
            animator.SetBool("isShift", true);
            
        }
    }

    
    private void FixedUpdate()
    {
        rb.AddForce(movementVector * moveSpeed, ForceMode.Acceleration);
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        health.DecreaseHealth(3.5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        
    }

}
