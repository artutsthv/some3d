using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField]
    GameObject MenuCanvas;

    [SerializeField]
    GameObject ShopCanvas;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void BackToMenu()
    {
        MenuCanvas.SetActive(true);
        ShopCanvas.SetActive(false);
    }

    public void Shop()
    {
        MenuCanvas.SetActive(false);
        ShopCanvas.SetActive(true);
    }

    public void Exit()
    {
        Application.Quit();

        // Optional: Add a debug log to confirm the button works in the editor
        // Note: Application.Quit() is ignored in the editor
        Debug.Log("Game is exiting");

        // Optional: Use this code to stop playing in the Unity editor (for testing purposes)
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
        #endif

    }
}
