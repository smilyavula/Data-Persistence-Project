using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Use TMPro if you are using TextMeshPro

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField nameInput; // Drag your InputField here

    public void StartNew()
    {
        DataManager.Instance.PlayerName = nameInput.text;
        SceneManager.LoadScene(1); // Load the Main Game scene
    }
}