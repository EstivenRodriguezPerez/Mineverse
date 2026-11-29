
using UnityEngine;

public class IA_Enderman : MonoBehaviour
{
    [Header("Detección y Patrulla")]
    public float radioDeteccion = 7f;
    public float velocidadDeambular = 1f;
    public float distanciaPatrulla = 2.5f;

    [Header("Ajustes de Teletransporte")]
    public float tiempoEntreTeletransportes = 2.5f;
    public float distanciaAparicionDelJugador = 1.8f; // Qué tan cerca aparece de Mega Man
    public LayerMask capaSuelo; // Selecciona la capa del suelo en el Inspector

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Transform jugador;

    private Vector2 puntoInicial;
    private int direccion = 1;
    private bool enSuelo;
    private float temporizadorTP;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        puntoInicial = transform.position;
        temporizadorTP = tiempoEntreTeletransportes;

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
            // Se queda quieto mirando al jugador mientras carga el teletransporte
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            direccion = (jugador.position.x > transform.position.x) ? 1 : -1;

            // Activa la animación Run (pose agresiva / brazos abiertos)
            anim.SetFloat("Velocidad", 1f);

            temporizadorTP -= Time.deltaTime;
            if (temporizadorTP <= 0f)
            {
                TeletransportarCercaDelJugador();
                temporizadorTP = tiempoEntreTeletransportes;
            }
        }
        else
        {
            // Patrulla tranquila en Idle
            if (transform.position.x >= puntoInicial.x + distanciaPatrulla)
                direccion = -1;
            else if (transform.position.x <= puntoInicial.x - distanciaPatrulla)
                direccion = 1;

            rb.linearVelocity = new Vector2(direccion * velocidadDeambular, rb.linearVelocity.y);
            anim.SetFloat("Velocidad", 0f);
            temporizadorTP = tiempoEntreTeletransportes * 0.5f; // Reacciona rápido la primera vez
        }

        spriteRenderer.flipX = (direccion < 0);
        anim.SetBool("EnSuelo", enSuelo);
    }

    void TeletransportarCercaDelJugador()
    {
        // Elige aleatoriamente aparecer a la izquierda (-1) o a la derecha (1) del jugador
        int lado = (Random.value > 0.5f) ? 1 : -1;
        float destinoX = jugador.position.x + (lado * distanciaAparicionDelJugador);

        // Lanza un rayo hacia abajo desde arriba del destino para asegurarse de que haya suelo donde pisar
        Vector2 origenRayo = new Vector2(destinoX, jugador.position.y + 2f);
        RaycastHit2D impactoSuelo = Physics2D.Raycast(origenRayo, Vector2.down, 5f, capaSuelo);

        if (impactoSuelo.collider != null)
        {
            // Se teletransporta justo encima del bloque detectado
            transform.position = new Vector2(destinoX, impactoSuelo.point.y + 1f);
        }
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}