using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{

    private Rigidbody2D rb2d;
    
    public Animator playerAnim;
    
    [SerializeField] private LayerMask groundMask;

    private Collider2D[] colliders_1, colliders_2;
    public Transform[] groundCheck; //posição do objeto que vai checar colisão com o chão

    // slopes system -------------------------------------------------
    public PhysicsMaterial2D noFriction, friction;
    public float slopeCheckDistance;
    private float slopeAngle;
    private bool onSlope;

    // slide ----------------
    [Header("Slide System ----------- ")]
    public Transform wallCheck; // confere colisao com a parede
    private bool isColliderwall;
    public float wallCheckDistance;
    private bool isSliding;
    [Header("velocidade queda parede")]
    public float wallSlideSpeed;
    [Header("velocidade pulo parede")]
    public float wallJumpForce;

    private bool onSliding; // indica que está pulando fora da parede



    public float jumpForce;
    private float groundCheckRadius = 0.036f; //tamanho do circulo do pé do player
    private float moveInput;
    public float moveSpeed;

    private bool wasOnGround;
    private bool isJumping;

    [SerializeField]
    private bool onGround;


    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
    
        InputSystem();
        checkGround();
        Animations();
        Slopes();
        Slide();
    
    }


    private void FixedUpdate()
    {
        Move();
    }


    private void Move(){

        if(onSlope && !isJumping){
            // movimento no slope/rampa
            rb2d.gravityScale =20f;
            if(rb2d.velocity.y < -2f){
                rb2d.velocity = new Vector2(moveInput * moveSpeed, -9f);
            }
            else{
               rb2d.velocity = new Vector2(moveInput * moveSpeed, rb2d.velocity.y); 
            }
             
        
        }
        else{
          // movimento padrão
            rb2d.velocity = new Vector2(moveInput * moveSpeed, rb2d.velocity.y);
            rb2d.gravityScale = 3f;
        
        }
        moveInput = Input.GetAxisRaw("Horizontal");
        
    }


    private void InputSystem()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // vira player na direção que está andando
        if (moveInput != 0f)
        {
            transform.localScale = new Vector3(moveInput, 1f, 1f);
     }
        if (Input.GetKeyDown(KeyCode.Space) && onGround){
            Jump();
        }
    
    }


    void checkGround()
    {
        colliders_1 = Physics2D.OverlapCircleAll(groundCheck[0].position, groundCheckRadius, groundMask);
        colliders_2 = Physics2D.OverlapCircleAll(groundCheck[1].position, groundCheckRadius, groundMask);

        if(onGround && !wasOnGround){isJumping = false;};

        wasOnGround = onGround;

        if (colliders_1.Length > 0 || colliders_2.Length > 0)
        {
            onGround = true;
        }
        else
        {
            onGround = false;
        }

    }



    private void Jump(){
       rb2d.velocity = new Vector2(rb2d.velocity.x, jumpForce);
       rb2d. gravityScale =3f;
       isJumping = true; 
    }

    private void Slopes(){
       Debug.DrawRay(transform.position, Vector2.down * slopeCheckDistance, Color.red);
    
       RaycastHit2D hitSlope = Physics2D.Raycast(transform.position, Vector2.down, slopeCheckDistance,groundMask);

        if (hitSlope){
            slopeAngle = Vector2.Angle(hitSlope.normal, Vector2.up); // Pega o ângulo do slope

            print(slopeAngle);   
        
            onSlope = slopeAngle != 0;

            if (onSlope && moveInput == 0){
                rb2d.sharedMaterial = friction;
            } else {
                rb2d.sharedMaterial = noFriction;
            }
        
        
        }
    
    }

        private void Slide(){
            isColliderwall = Physics2D.Raycast(wallCheck.position, wallCheck.TransformDirection(Vector2.right), wallCheckDistance, groundMask);
            Debug.DrawRay(wallCheck.position, wallCheck.TransformDirection(Vector2.right) * wallCheckDistance, Color.red);
            if(isColliderwall && !onGround && rb2d.velocity.y < 0 && moveInput != 0){
                isSliding = true;
        }
        else{
            isSliding = false;
        }
        
        // faz slide na parede caindo
        if (isSliding && rb2d.velocity.y < -wallSlideSpeed){
                rb2d.velocity = new Vector2(rb2d.velocity.x, -wallSlideSpeed); 
        }
        }



    private void Animations(){
      playerAnim.SetFloat("SpeedX", Mathf.Abs(moveInput));
      playerAnim.SetFloat("SpeedY", rb2d.velocity.y);
      playerAnim.SetBool("OnGround", onGround);
      playerAnim.SetBool("iSliding", isSliding);
    }

}







