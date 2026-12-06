using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEditor.Overlays;
using UnityEditor.U2D.Tooling.Analyzer;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;
    private HotbarController hotbarController;
    private Chest[] chests;

    public static SaveController Instance { get; private set; }
    void Start()
    {
        InitializeComponents();

        LoadGame();
    }
    private void InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindObjectOfType<InventoryController>();
        hotbarController = FindObjectOfType<HotbarController>();
        chests = FindObjectsOfType<Chest>();
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            currentSceneName = SceneManager.GetActiveScene().name,
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            mapBoundary = FindObjectOfType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name,
            inventorySaveData = inventoryController.GetInventoryItems(),
            hotbarSaveData = hotbarController.GetHotbarItems(),
            chestSaveData = GetChestState(),
            questProgressData = QuestController.Instance.activateQuests,
            handinQuestIDs = QuestController.Instance.handinQuestIDs,
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }
    private List<ChestSaveData> GetChestState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();

        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.ChestID,
                isOpened = chest.IsOpened,
            };
            chestStates.Add(chestSaveData);
        }
        return chestStates;
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            string currentScene = SceneManager.GetActiveScene().name;
            if (!string.IsNullOrEmpty(saveData.currentSceneName) && saveData.currentSceneName != currentScene)
            {

                SceneManager.LoadScene(saveData.currentSceneName);
                return;
            }

            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
            FindObjectOfType<CinemachineConfiner2D>().BoundingShape2D = 
                GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();

            MapController_Manual.Instance?.HightlightArea(saveData.mapBoundary);

            inventoryController.SetInventoryItems(saveData.inventorySaveData);
            hotbarController.SetHotbarItems(saveData.hotbarSaveData);

            LoadChestStates(saveData.chestSaveData);
            QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
            QuestController.Instance.handinQuestIDs=saveData.handinQuestIDs;
        }
        else
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                SaveGame();
                inventoryController.SetInventoryItems(new List<InventorySaveData>());
                hotbarController.SetHotbarItems(new List<InventorySaveData>());

                var confiner = FindObjectOfType<CinemachineConfiner2D>();
                if (confiner != null && confiner.BoundingShape2D != null)
                {
                    MapController_Manual.Instance?.HightlightArea(confiner.BoundingShape2D.gameObject.name);
                }
            }
            SaveGame();
            inventoryController.SetInventoryItems(new List<InventorySaveData>());
            hotbarController.SetHotbarItems(new List<InventorySaveData>());
            string initialBoundaryName = FindObjectOfType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name;
            MapController_Manual.Instance?.HightlightArea(initialBoundaryName);
        }
    }

    private void LoadChestStates(List<ChestSaveData> chestStates)
    {
        foreach(Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c=>c.chestID == chest.ChestID);

            if (chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }

}

