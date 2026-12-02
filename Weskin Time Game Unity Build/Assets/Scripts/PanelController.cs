using UnityEngine;
using UnityEngine.UI;
// Click button to show panel
// Game pauses
// Click anywhere to hide panel
// Game resumes

public class PanelController : MonoBehaviour
{

    public GameObject popupPanel;
    public Button clickCatcherOverlay;
    public Button openButton;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Make sure panel and overlay start hidden
        popupPanel.SetActive(false);
        clickCatcherOverlay.gameObject.SetActive(false);

        // Hook up button clicks
        openButton.onClick.AddListener(ShowPanel);
        clickCatcherOverlay.onClick.AddListener(HidePanel);
    }

  
    public void ShowPanel ()
    {
        popupPanel.SetActive(true);
        clickCatcherOverlay.gameObject.SetActive(true);
        
        // Pause the game
        Time.timeScale = 0f;
    }

    public void HidePanel()
    {
        popupPanel.SetActive(false);
        clickCatcherOverlay.gameObject.SetActive(false);

        //unpause the game 
        Time.timeScale = 1f;
    }


}
