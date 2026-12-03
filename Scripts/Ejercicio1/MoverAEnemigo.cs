using UnityEngine;

public class MoverAEnemigo : MonoBehaviour
{
    private GameObject Enemigo;
    public float speed;
    public AudioSource audioSource;
    public AudioClip sonidoLlegada;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 1.5f;
        Enemigo = GameObject.Find("Enemigo");
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Enemigo.transform.position);
        transform.position = Vector3.MoveTowards(transform.position, Enemigo.transform.position, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, Enemigo.transform.position) <= 1.0f)
        {
            if (audioSource != null && sonidoLlegada != null)
            {
                audioSource.PlayOneShot(sonidoLlegada);
            }
        }
    }
}
