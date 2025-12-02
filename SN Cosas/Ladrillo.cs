using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ladrillo : MonoBehaviour
{
    public GameObject bolaPrefab;
    public bool duplicaBola = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Bola"))
        {
            if (duplicaBola && bolaPrefab != null)
            {
                GameObject nuevaBola = Instantiate(bolaPrefab, transform.position, Quaternion.identity);
                Bola bolaScript = nuevaBola.GetComponent<Bola>();
                if (bolaScript != null)
                {
                    
                }
            }

            FindObjectOfType<Añañin>().BIENESTARMOD();
            Destroy(gameObject);
        }

    }
}
