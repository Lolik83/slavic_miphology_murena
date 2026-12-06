using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveResetController : MonoBehaviour
{
    public void ResetSaveData()
    {
        // 1. Формируем путь к файлу так же, как в SaveController
        string saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");

        // 2. Проверяем, существует ли файл, и удаляем его
        if (File.Exists(saveLocation))
        {
            File.Delete(saveLocation);
            Debug.Log("Сохранение успешно удалено!");
        }
        else
        {
            Debug.LogWarning("Файл сохранения не найден.");
        }

        // 3. Перезагружаем текущую сцену, чтобы игра началась с чистого листа
        // (SaveController при старте увидит, что файла нет, и создаст новый с нуля)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
