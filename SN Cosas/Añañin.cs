using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Añañin : MonoBehaviour
{
    public int vidas = 3;

    public void PerderVida()
    {
        vidas--;
        if (vidas <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
        else
        {
            ResetLevel();
        }
    }
    public void ResetLevel()
    {
        FindObjectOfType<Bola>().ResetBola();
        FindObjectOfType<Jugador>().ResetJugador();
    }
    public void BIENESTARMOD()
    {
        if (transform.childCount <=1)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
