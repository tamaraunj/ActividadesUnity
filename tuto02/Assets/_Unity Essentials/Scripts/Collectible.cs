using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotateSpeed;
    public GameObject onCollectEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0); //Girar el objeto coleccionable 1 grado alrededor del eje Y, creando un efecto de rotación continua.
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Destruye el objeto coleccionable
            Destroy(gameObject);
            // instanciar el efecto de partículas
            Instantiate(onCollectEffect, transform.position, transform.rotation);
        }
    }
}
