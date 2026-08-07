using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public static event Action OnPlayerSeMurio;
    public static event Action OnMoneda;
    public FSM fsm;
    public PlayerInput playerInput { get; private set; }
    public Animator anim { get; private set; }
    private Rigidbody2D rb;
    private BoxCollider2D col;
    private SpriteRenderer spriteRenderer;

    [Header("Config del salto")]
    public float fuerzaSalto = 10f;
    public Transform suelo;
    public float rangoDetecccionSuelo = 0.2f;
    public LayerMask capaSuelo;

    [Header("Config de agacharse")]
    public Vector2 agacharseCollider = new Vector2(1f, 0.5f);
    public Vector2 agacharseOffset;
    private Vector2 colSize;
    private Vector2 colOfset;

    [Header("Config muerte")]
    public Vector2 muerteOffset;
    public float duracionEfecto = 1.5f;

    [Header("Capas")]
    public int layerObstaculosBajos = 6;
    public int layerObstaculosMedios = 7;
    public int layerObstaculosAltos = 8;
    public int layerMonedas = 13;




    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        playerInput = GetComponent<PlayerInput>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        colSize = col.size;
        colOfset = col.offset;

        fsm = new FSM(this);
    }

    private void Start()
    {
        playerInput.currentActionMap.Enable();
        fsm.Initialize(fsm.CorrerState);
    }

    private void Update()
    {
        fsm.CurrentState?.Update();
    }

    public void AplicarFuerzaSalto()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
    }

    public bool EstaEnElSuelo()
    {
        Vector2 origen = new Vector2(col.bounds.center.x, col.bounds.min.y);
        float distancia = 0.2f;
        RaycastHit2D hit = Physics2D.Raycast(origen, Vector2.down, distancia, capaSuelo);
        Debug.DrawRay(origen, Vector2.down * distancia, Color.red);
        //if (hit.collider != null && rb.linearVelocity.y <= -0.1f)
        //{
          //  Debug.Log("La puta colision es con:" + hit.collider.name);
            //Debug.Log("y la velocidad es de:" + rb.linearVelocity.y);
            //Debug.Break();
        //}
       
        return hit.collider != null && rb.linearVelocity.y <= -0.1f;
    }

    public void AchicarColision()
    {
        col.size = agacharseCollider;
        col.offset = agacharseOffset;
    }


    public void RestaurarColision()
    {
        col.size = colSize;
        col.offset = colOfset;
    }

    public void DetenerMovimiento()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void ActivarEfectoDisolucion()
    {
        StartCoroutine(RutinaDesvanecer());
    }

    private System.Collections.IEnumerator RutinaDesvanecer()
    {
        string propiedadShader = "_DisolvePorc";

        float tiempoPasado = 0f;
       
        Material mat = spriteRenderer.material;

        while (tiempoPasado < duracionEfecto)
        {
            tiempoPasado += Time.deltaTime;

            float valorActual = Mathf.Lerp(0f, 1f, tiempoPasado / duracionEfecto);
            mat.SetFloat(propiedadShader, valorActual);
            yield return null;
        }
        mat.SetFloat(propiedadShader, 1f);

        Debug.Log("Personaje totalmente desintegrado.");
    }

    public void NotificarMuerteJugador()
    {
        OnPlayerSeMurio?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == layerObstaculosBajos ||
            collision.gameObject.layer == layerObstaculosMedios ||
            collision.gameObject.layer == layerObstaculosAltos)
        {
            if (fsm.CurrentState != fsm.MuerteState)
            {
                col.offset = muerteOffset;
                fsm.ChangeState(fsm.MuerteState);
            }
        } else if (collision.gameObject.layer == layerMonedas)
        {
            OnMoneda?.Invoke();
        }

    }
}