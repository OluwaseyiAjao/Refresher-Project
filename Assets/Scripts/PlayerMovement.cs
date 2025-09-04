using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement: MonoBehaviour
{

    //movent values
    [Header("Movement Values")]
    [SerializeField] private float moveSpeed = 1.0f;
    [SerializeField] private float jumpSpeed = 10.0f;
    
    //references
    Rigidbody rb;
    public Animator animator;
    
    
    // variables 
    Vector3 movementVector;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
      animator.SetFloat("walkSpeed", movementVector.magnitude);
    }
       
    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
            rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
    }
     
    
    public void OnMovement(InputAction.CallbackContext ctx) 
    {
            Vector2 inputVector = ctx.ReadValue<Vector2>();
            movementVector = new Vector3(inputVector.x, 0, inputVector.y);
        
        animator.transform.forward = movementVector.normalized;
        
    }
    private void FixedUpdate()
    {
        rb.AddForce(movementVector * moveSpeed, ForceMode.Acceleration);
        
    }
  

}
