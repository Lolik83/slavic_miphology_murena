using System.Collections;
using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    public static CutsceneController Instance { get; private set; }

    [Header("UI Settings")]
    public GameObject cutscenePanel; // Перетащите сюда ваш CutscenePanel
    public float displayDuration = 10f; // Сколько секунд показывать картинку

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Метод для запуска катсцены
    public void ShowCutscene()
    {
        StartCoroutine(CutsceneRoutine());
    }

    private IEnumerator CutsceneRoutine()
    {
        if (cutscenePanel == null) yield break;

        // 1. Включаем панель с картинкой
        cutscenePanel.SetActive(true);

        // 2. Ставим игру на паузу (опционально, если нужно)
        PauseController.SetPause(true);

        // 3. Ждем указанное время
        yield return new WaitForSeconds(displayDuration);

        // 4. Выключаем панель
        cutscenePanel.SetActive(false);

        // 5. Снимаем с паузы
        PauseController.SetPause(false);
    }
}
