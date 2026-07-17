using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [SerializeField]
    GameObject PauseScreen;
    public bool isPaused;
    void Start()
    {
        isPaused = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused) 
            {
                isPaused = true;
                PauseScreen.SetActive(true);
                Time.timeScale = 0;
                return;
            }
            if (isPaused)
            {
                Resume();
                return;
            }
        }        
    }

    public void Resume()
    {
        isPaused = false;
        PauseScreen.SetActive(false);
        Time.timeScale = 1;
    }
}
