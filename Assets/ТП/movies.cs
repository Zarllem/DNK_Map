
using UnityEngine;

public class movies : MonoBehaviour
{
    public GameObject Camera;
    public Transform a301;
    public Transform a305_1;
    public Transform a305_2;
    public Transform a305_3;
    public Transform a308;
    public Transform video;

    public GameObject mainMenu;
    public GameObject backButton;

    void Start()
    {
        Camera.transform.position = a301.position;
        BackToMenu();
    }

    public void BackToMenu()
    {
        mainMenu.SetActive(true);
        backButton.SetActive(false);
    }

    void OpenPanorama(Transform target)
    {
        Camera.transform.position = target.position;
        mainMenu.SetActive(false);
        backButton.SetActive(true);
    }

    public void A301()
    {
        OpenPanorama(a301);
    }

    public void A308()
    {
        OpenPanorama(a308);
    }

    public void A305_1()
    {
        OpenPanorama(a305_1);
    }

    public void A305_2()
    {
        OpenPanorama(a305_2);
    }

    public void A305_3()
    {
        OpenPanorama(a305_3);
    }

    public void Video()
    {
        OpenPanorama(video);
    }

public void ExitApp()
{
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
}

}
