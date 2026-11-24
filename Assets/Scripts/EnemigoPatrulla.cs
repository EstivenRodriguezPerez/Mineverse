using UnityEngine;

public class EnemigoPatrulla : MonoBehaviour
{
    [Header("Ajustes de Patrulla")]
    public float velocidad = 2.5f;
    public float distanciaPatrulla = 4f; // Cuántos metros camina antes de darse la vuelta

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private Vector2 puntoInicial;
    private int direccion = 1; // 1 = derecha, -1 = izquierda
    private bool enSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        puntoInicial = transform.position;
    }

    void Update()
    {
        // Cambiar de dirección al alcanzar el límite de patrulla
        if (transform.position.x >= puntoInicial.x + distanciaPatrulla)
        {
            direccion = -1;
        }
        else if (transform.position.x <= puntoInicial.x - distanciaPatrulla)
        {
            direccion = 1;
        }

        // Voltear el sprite según hacia dónde camine
        // (Si tu sprite del zombi mira por defecto a la izquierda, invierte true y false)
        spriteRenderer.flipX = (direccion < 0);

        // Enviar parámetros a tu Animator ya configurado
        anim.SetFloat("Velocidad", Mathf.Abs(direccion * velocidad));
        anim.SetBool("EnSuelo", enSuelo);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            enSuelo = true;
        }
        // Si choca de frente con una pared o bloque, también se da la vuelta
        else if (!collision.gameObject.CompareTag("Player"))
        {
            direccion *= -1;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            enSuelo = false;
        }
    }
}