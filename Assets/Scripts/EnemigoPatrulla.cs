using UnityEngine;

public class IA_Zombi : MonoBehaviour
{
    [Header("Detección y Velocidades")]
    public float radioDeteccion = 6f;
    public float velocidadDeambular = 1.2f; // Se mueve despacio usando Idle
    public float velocidadPersecucion = 3.5f; // Corre usando Run
    public float distanciaPatrulla = 3f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Transform jugador;

    private Vector2 puntoInicial;
    private int direccion = 1;
    private bool enSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        puntoInicial = transform.position;

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
            jugador = objJugador.transform;
    }

    void Update()
    {
        if (jugador == null) return;

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);
        bool jugadorDetectado = distanciaAlJugador <= radioDeteccion;

        if (jugadorDetectado)
        {
            // Perseguir al jugador
            direccion = (jugador.position.x > transform.position.x) ? 1 : -1;
            rb.linearVelocity = new Vector2(direccion * velocidadPersecucion, rb.linearVelocity.y);

            // Envía velocidad alta para activar la animación Run
            anim.SetFloat("Velocidad", 1f);
        }
        else
        {
            // Deambular lento de lado a lado
            if (transform.position.x >= puntoInicial.x + distanciaPatrulla)
                direccion = -1;
            else if (transform.position.x <= puntoInicial.x - distanciaPatrulla)
                direccion = 1;

            rb.linearVelocity = new Vector2(direccion * velocidadDeambular, rb.linearVelocity.y);

            // Envía 0 para que mantenga la animación Idle mientras camina despacio
            anim.SetFloat("Velocidad", 0f);
        }

        // Voltear sprite según dirección (invierte true/false si tu sprite mira a la izquierda por defecto)
        spriteRenderer.flipX = (direccion < 0);
        anim.SetBool("EnSuelo", enSuelo);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
            enSuelo = true;
        else if (!collision.gameObject.CompareTag("Player"))
            direccion *= -1;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
            enSuelo = false;
    }

    // Dibuja el círculo rojo de detección en la ventana Scene para que lo ajustes fácil
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}