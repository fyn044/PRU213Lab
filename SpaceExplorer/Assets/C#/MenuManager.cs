using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject instructionPanel;
    public GameObject playButton;
    public GameObject instructionButton;

    public void PlayGame()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void ShowInstructions()
    {
        instructionPanel.SetActive(true);

        playButton.SetActive(false);
        instructionButton.SetActive(false);
    }

    public void HideInstructions()
    {
        instructionPanel.SetActive(false);

        playButton.SetActive(true);
        instructionButton.SetActive(true);
    }
}