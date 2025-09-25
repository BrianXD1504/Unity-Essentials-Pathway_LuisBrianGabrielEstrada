using UnityEngine;

public class Collectible : MonoBehaviour
{
    public GameObject onCollectEffect; // ← Esta línea crea el campo en el Inspector

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Destruye el objeto coleccionable
            Destroy(gameObject);
            // Instanciar el efecto de partículas
            Instantiate(onCollectEffect, transform.position, transform.rotation);
        }
    }
}
