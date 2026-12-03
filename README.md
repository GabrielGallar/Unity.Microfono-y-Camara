# Unity.Microfono-y-Camara
Esta es la primera práctica de interfaces multimodales de la asignatura "Interfaces Inteligentes"

# Hitos Ejercicio 1 (MoverAEnemigo)
- Crear un componente AudioSource para reproducir sonidos.
- Asignar un AudioClip importado desde los recursos de Unity.
- Implementar un script para controlar el movimiento del guerrero hacia su objetivo.
- Hacer que el guerrero mire hacia el objetivo mientras se desplaza.
- Detectar cuándo alcanza al objetivo y reproducir el sonido mediante AudioSource.PlayOneShot().
<img width="1280" height="720" alt="Ejercicio1" src="https://github.com/user-attachments/assets/984db925-d81a-4004-b6be-f2d27eb19f71" />
Resultado: cuando el guerrero alcanza al otro, se reproduce automáticamente el sonido seleccionado.


# Hitos Ejercicio 2 (Microfono)
- Crear un espacio abierto con una pantalla y dos altavoces.
- Utilizar Microphone.devices para detectar los micrófonos disponibles.
- Utilizar Microphone.Start() para capturar el sonido del dispositivo.
- Obtener el audio mediante un AudioClip.
- Asignar el clip al componente AudioSource.
- Reproducir el sonido mediante AudioSource.Play().
- Implementar el control de reproducción y detención mediante la tecla R.
<img width="1280" height="720" alt="Ejercicio2" src="https://github.com/user-attachments/assets/faef192d-eaf4-42c9-8b39-618df69ae4cb" />
Resultado: al pulsar R comienza la captura y reproducción del sonido del micrófono. Al pulsarla nuevamente, se detienen ambas.

# Hitos Ejercicio 3-4-5 (TV)
- Detectar las cámaras disponibles mediante WebCamTexture.devices.
- Crear un objeto WebCamTexture para obtener los fotogramas de la cámara.
- Obtener el material de la pantalla mediante Renderer.material.
- Asignar la textura de la cámara a mainTexture.
- Iniciar la captura mediante WebCamTexture.Play().
- Utilizar WebCamTexture.Pause(), WebCamTexture.Play() y WebCamTexture.Stop() para pausar, reanudar y detener, la captura mediante la tecla P y S respectivamente.
- Detectamos la cámara mediante WebCamTexture.devices[0].name y la imprimimos por consola.
- Crear un objeto Texture2D con las dimensiones de WebCamTexture.
- Obtener los píxeles del fotograma mediante WebCamTexture.GetPixels().
- Copiar los píxeles a la textura mediante Texture2D.SetPixels() y los aplicamos mediante Texture2D.Apply().
- Convertimos a PNG mediante Texture2D.EncodeToPNG() y lo guardamos en un fichero mediante System.IO.File.WriteAllBytes().
- Utilizar un contador (captureCounter) para diferenciar las fotografías guardadas.
- Dicha captura y guardado de fotografías se realiza con la tecla X.
<img width="1280" height="720" alt="Ejercicio3-4-5" src="https://github.com/user-attachments/assets/62ddf4ce-8778-4842-aa32-3824014555c0" />

