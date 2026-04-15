using UnityEngine;

public class PickUpBlink : MonoBehaviour
{
    public float tiempoVisible = 2f;
    public float tiempoInvisible = 2f;

    private Renderer rend;
    private Collider col;

    void Start()
    {
        rend = GetComponent<Renderer>();
        col = GetComponent<Collider>();
        InvokeRepeating("CambiarEstado", tiempoVisible, tiempoInvisible);
    }

    void CambiarEstado()
    {
        bool activo = rend.enabled;

        rend.enabled = !activo;
        col.enabled = !activo;
    }
}