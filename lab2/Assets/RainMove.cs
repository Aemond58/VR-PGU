using UnityEngine;

public class RainOnMove : MonoBehaviour
{
    public AudioSource rainSound;
    private Vector3 lastPos;

    void Start()
    {
        lastPos = transform.position;
        rainSound.Stop();
    }

    void Update()
    {
        // Проверяем движение
        if (Vector3.Distance(transform.position, lastPos) > 0.01f)
        {
            if (!rainSound.isPlaying)
                rainSound.Play();
        }
        else
        {
            if (rainSound.isPlaying)
                rainSound.Stop();
        }

        lastPos = transform.position;
    }
}
