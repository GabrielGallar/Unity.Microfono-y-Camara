
using UnityEngine;

public class Microfono : MonoBehaviour
{
    private AudioSource audioSource;

    private AudioClip audioClip;

    private bool grabando = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Si no existe, lo añadimos.
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;

        audioSource.loop = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (!grabando)
            {
                IniciarMicrofono();
            }
            else
            {
                DetenerMicrofono();
            }
        }
    }

    void IniciarMicrofono()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No se ha detectado ningún micrófono.");
            return;
        }

        // Solicitamos permiso para utilizar el micrófono.
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            StartCoroutine(SolicitarPermiso());
            return;
        }

        IniciarGrabacion();
    }

    System.Collections.IEnumerator SolicitarPermiso()
    {
        yield return Application.RequestUserAuthorization(
            UserAuthorization.Microphone
        );

        if (Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            IniciarGrabacion();
        }
        else
        {
            Debug.LogError("No se ha concedido permiso para el micrófono.");
        }
    }

    void IniciarGrabacion()
    {
        // Capturamos el audio del micrófono.
        audioClip = Microphone.Start(
            Microphone.devices[0],
            true,
            10,
            44100
        );

        // Esperamos hasta que el micrófono comience a grabar.
        grabando = true;

        // Esperamos a que haya datos disponibles.
        StartCoroutine(EsperarAudio());
    }

    System.Collections.IEnumerator EsperarAudio()
    {
        while (Microphone.GetPosition(Microphone.devices[0]) <= 0)
        {
            yield return null;
        }

        audioSource.clip = audioClip;

        audioSource.Play();
    }

    
    void DetenerMicrofono()
    {
        // Detenemos la reproducción.
        audioSource.Stop();

        // Detenemos la captura del micrófono.
        Microphone.End(null);

        grabando = false;

        Debug.Log("Micrófono detenido.");
    }

}
