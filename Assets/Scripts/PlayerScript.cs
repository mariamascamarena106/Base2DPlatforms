
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    Rigidbody2D rb;
    PlayerInput playerInput;
    SpriteRenderer sr;

    [Header("Variables")]
    [SerializeField] private float jumpForce;
    [SerializeField] private float movementForce;

    bool temporizadorActivo;
    bool caida;
    bool isGrounded;
    bool haGanado;
    public float temporizador;
    [SerializeField] private TMP_Text timer;
    [SerializeField] private GameObject Win;
    [SerializeField] private GameObject Candado;

    [Header("Vectores")]
    Vector2 DirecionForce;
    Vector2 movementInput;
    [SerializeField] Vector2 inicio;
    [SerializeField] Vector2 PrimerCheckpoint;
    [SerializeField] Vector2 SegundoCheckpoint;
    [SerializeField] Vector2 TercerCheckpoint;
    [SerializeField] Vector2 CuartoCheckpoint;
    [SerializeField] Vector2 NieveCP;
    Vector2 InicioInicial = new Vector2 (-2.94f, -1.67f);

    private InputAction mover;
    private InputAction saltar;


    private Animator animator;

 

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();

        temporizadorActivo = true;
        //no colisionar con mi propio collider
        Physics2D.queriesStartInColliders = false;

        mover = playerInput.actions["Move"];
        saltar = playerInput.actions["Jump"];



        temporizador = 20f;
        jumpForce = 3f;

        //transform.position = InicioInicial;
    }

    void Update()
    {
        if (temporizadorActivo)
        {
            temporizador -= Time.deltaTime;
        }


        timer.text = "Time:" + temporizador.ToString("F1");

        //Debug.Log(temporizador);

       if(transform.position.y <= -11.5f || temporizador <= 0f)
        {
            transform.position = inicio;
            temporizador = 15;
            rb.linearVelocity = new Vector2(0f, 0f);
        }



        if (movementInput.x != 0f)
        {
            if(movementInput.x > 0f)
            {
                sr.flipX = false;
            }
            else
            {
                sr.flipX = true;
            }
           
        }

        //Animación

        if(rb.linearVelocity != Vector2.zero)
        {
            animator.Play("Walk");
        }
        else
        {
            animator.Play("iddle");
        }

    }
    public void OnMovement(InputAction.CallbackContext context)
    {
        Vector2 entrada = context.ReadValue<Vector2>();
        Vector2 movement = context.ReadValue<Vector2>();

        Vector2 direccion = transform.right * entrada.x + transform.forward * entrada.y;

        direccion = Vector2.ClampMagnitude(direccion, 1f);
        movementInput = direccion * movementForce;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        //started


        //Performed
        if (context.performed && isGrounded)
        {
            Debug.Log("Jump");
            rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
        }


        //Canceled
      
    }

    private void FixedUpdate()
    {
        rb.AddForce(Vector2.right * movementInput.x * movementForce);

        //IsGrounded con Raycast
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.8f);

        isGrounded = hit.collider != null;

        if (caida)
        {
            if (rb.linearVelocity.y <= -3f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x,-3f);
            }
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("1-Checkpoint"))
        {
            inicio = PrimerCheckpoint;
            temporizador = 20;
            jumpForce = 6f;

        }

        if (other.CompareTag("2-Checkpoint"))
        {
            inicio = SegundoCheckpoint;
            temporizador = 25;

        }

        if (other.CompareTag("3-Checkpoint"))
        {
            inicio = TercerCheckpoint;
            temporizador = 35;
        }

        if (other.CompareTag("4-Checkpoint"))
        {
            inicio = CuartoCheckpoint;
            temporizador = 20;
            rb.gravityScale = 0.2f;
            caida = true;
        }


        if (other.CompareTag("Nieve-CP"))
        {
            inicio = NieveCP;
            temporizador = 20;
        }

        if (other.CompareTag("Morado"))
        {
            transform.position = inicio;
        }

        if (other.CompareTag("Win"))
        {
            Win.SetActive(true);
            rb.linearVelocity = Vector2.zero;
            temporizadorActivo = false;
        }

        if (other.CompareTag("Llave"))
        {
            Destroy(Candado);
        }
    }

    public void Restart()
    {
        inicio = InicioInicial;
        transform.position = InicioInicial;

        rb.linearVelocity = Vector2.zero;
        caida = false;
        rb.gravityScale = 1f;
        Win.SetActive(false);
        temporizadorActivo = true;
        temporizador = 15f;
    }






}
