using System.IO;
using UnityEngine;

public class TV : MonoBehaviour
{
    private Material tvMaterial;

    private WebCamTexture webcamTexture;

    int captureCounter = 1;

    private bool camaraIniciada = false;
    private bool camaraPausada = false;

    void Start()
    {
        // Obtenemos el material del objeto que representa la pantalla.
        Renderer pantallaRenderer = GetComponent<Renderer>();

        tvMaterial = pantallaRenderer.material;

        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No se ha encontrado ninguna cámara.");
            return;
        }

        // Obtenemos la primera cámara disponible.
        string cameraName = WebCamTexture.devices[0].name;

        // Inicializamos la textura de la webcam.
        webcamTexture = new WebCamTexture(cameraName, 640, 480, 30);

        Debug.Log("Cámara detectada: " + cameraName);
    }

    void Update()
    {
        // Tecla S: iniciar o reanudar la cámara.
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (webcamTexture != null)
            {
                if (!camaraIniciada)
                {
                    tvMaterial.mainTexture = webcamTexture;

                    // Iniciamos la captura.
                    webcamTexture.Play();

                    camaraIniciada = true;
                    camaraPausada = false;

                    Debug.Log("Cámara iniciada.");
                }
                else if (camaraPausada)
                {
                    // Reanudamos.
                    webcamTexture.Play();

                    camaraPausada = false;

                    Debug.Log("Cámara reanudada.");
                }
            }
        }

        // Tecla P: pausar la cámara.
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (camaraIniciada && !camaraPausada)
            {
                webcamTexture.Pause();

                camaraPausada = true;

                Debug.Log("Cámara pausada.");
            }
        }

        // Tecla X: tomar una fotografía.
        
        if (Input.GetKeyDown(KeyCode.X))
        {
            if (camaraIniciada && !camaraPausada && webcamTexture.didUpdateThisFrame && webcamTexture.width > 16)
            {
                // Crear una textura 2D con las dimensiones de la cámara.
                Texture2D snapshot = new Texture2D(webcamTexture.width,webcamTexture.height);

                snapshot.SetPixels(webcamTexture.GetPixels());

                snapshot.Apply();

                string savePath = Application.persistentDataPath + "/Foto_";

                // Guardar la imagen en formato PNG.
                File.WriteAllBytes(savePath + captureCounter.ToString() + ".png", snapshot.EncodeToPNG());

                Debug.Log("Fotografía guardada en: " + savePath + captureCounter + ".png");

                captureCounter++;

                // Liberar la textura temporal.
                Destroy(snapshot);
            }
        }

    }

    void OnDestroy()
    {
        if (webcamTexture != null)
        {
            webcamTexture.Stop();
        }
    }
}

