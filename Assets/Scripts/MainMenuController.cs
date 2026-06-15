using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject canvaMenuPrincipal;
    public GameObject canvaConfiguracion;
    public GameObject canvaCategorias;
    public GameObject canvaModosJuego;
    public GameObject canvaInstrucciones;

    void Start()  {
        canvaMenuPrincipal.SetActive(true);
        canvaConfiguracion.SetActive(false);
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
        cambiarCanva(canvaMenuPrincipal, canvaModosJuego);
    }

    public void seleccionarCategoria(){
        cambiarCanva(canvaModosJuego, canvaCategorias);
    }

    public void abrirOpciones()
    {
        cambiarCanva(canvaMenuPrincipal, canvaConfiguracion);
    }
    public void cerrarOpciones()
    {
        cambiarCanva(canvaConfiguracion, canvaMenuPrincipal);
    }

}
