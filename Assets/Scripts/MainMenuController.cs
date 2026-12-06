using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private string saveLocation;

    private void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
    }

    public void OnContinueButtonClicked()
    {
        if (File.Exists(saveLocation))
        {

            string json = File.ReadAllText(saveLocation);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);

            if (!string.IsNullOrEmpty(saveData.currentSceneName))
            {

                SceneManager.LoadScene(saveData.currentSceneName);
            }
            else
            {

                SceneManager.LoadScene("GameScene");
            }
        }
        else
        {
            SceneManager.LoadScene("GameScene");
        }
    }
    public void OnExitButtonClicked()
    {

        // Если мы в редакторе Unity — останавливаем игру
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Если это собранная игра — закрываем приложение
        Application.Quit();
#endif

    }
}
