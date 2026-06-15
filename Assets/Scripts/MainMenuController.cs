using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject canvaOpcionesPrincipales;
    public GameObject canvaOpciones;
    public GameObject canvaCategorias;
    public GameObject canvaModosJuego;
    public GameObject canvaInstrucciones;

    void Start()  {
        canvaOpcionesPrincipales.SetActive(true);
        canvaOpciones.SetActive(false);
        canvaCategorias.SetActive(false);
        canvaModosJuego.SetActive(false);
        canvaInstrucciones.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void cambiarCanva(GameObject canvaOcultar, GameObject canvaMostrar)
    {
        canvaOcultar.SetActive(false);
        canvaMostrar.SetActive(true);
    }

    public void seleccionarModoJuego()
    {
        cambiarCanva(canvaOpcionesPrincipales, canvaModosJuego);
    }

    public void seleccionarCategoria(){
        cambiarCanva(canvaModosJuego, canvaCategorias);
    }
}
