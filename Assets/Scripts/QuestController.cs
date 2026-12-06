using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }
    public List<QuestProgress> activateQuests = new();
    private QuestUIController questUI;
    public string sceneName;


    public List<string> handinQuestIDs = new();


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindObjectOfType<QuestUIController>();
        InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests;

    }
    
    public void AcceptQuest(Quest quest)
    {
        if (IsQuestActive(quest.questID)) return;


        activateQuests.Add(new QuestProgress(quest));
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();

    }

    public bool IsQuestActive(string questID)=>activateQuests.Exists(q=>q.QuestID == questID);
    public void CheckInventoryForQuests()
    {
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCount();
        foreach(QuestProgress quest in activateQuests)
        {
            foreach(QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type!= ObjectiveType.CollectItem) continue;
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue;

                int newAmound = (int)(itemCounts.TryGetValue(itemID, out int count) ? MathF.Min(count, questObjective.requiredAmount) : 0);
                if (questObjective.currentAmount!=newAmound)
                {
                    questObjective.currentAmount=newAmound;
                }
            }
        }
        questUI.UpdateQuestUI();
    }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activateQuests.Find(q=>q.QuestID==questID);
        return quest != null && quest.objectives.TrueForAll(o => o.isCompleted);
    }

    public void HandInQuest(string questID)
    {
        if(!RemoveRequiredItemsFromInventory(questID))
        {
            return;
        }
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        Quest questData = quest.quest;
        if (quest!=null )
        {
            handinQuestIDs.Add(questID);
            activateQuests.Remove(quest);
            questUI.UpdateQuestUI();


            if (RewardsController.Instance != null)
            {
                RewardsController.Instance.GiveQuestReward(questData);
            }
            // 3. НОВОЕ: Проверяем, нужно ли показать катсцену
            if (questData.showCutsceneOnComplete)
            {
                // Вызываем катсцену
                if (CutsceneController.Instance != null)
                {
                    CutsceneController.Instance.ShowCutscene();
                }
                LoadSceneByName(sceneName);
            }
        }

    }
   

    public bool IsQuestHandedIn(string questID)
    {
        return handinQuestIDs.Contains(questID);
    }
    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        if (quest ==null) return false;
        Dictionary<int, int> requiredItems = new();
        foreach(QuestObjective objective in quest.objectives)
        {
            if(objective.type==ObjectiveType.CollectItem&& int.TryParse(objective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount;
            }
        }

        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCount();
        foreach(var item in requiredItems)
        {
            if (itemCounts.GetValueOrDefault(item.Key)<item.Value)
            {
                return false;
            }
        }    
        foreach(var itemRequirement in requiredItems)
        {
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value);

        }
        return true;
    }

    public void LoadQuestProgress(List<QuestProgress> saveQuests)
    {
        activateQuests = saveQuests ?? new();
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }

    public void LoadSceneByName(string sceneName)
    {
        // Проверяем, существует ли такая сцена в Build Settings
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"Сцена с именем '{sceneName}' не найдена");
        }
    }

    // Метод для загрузки сцены по её индексу (номеру в Build Settings)
    public void LoadSceneByIndex(int sceneIndex)
    {
        if (sceneIndex >= 0 && sceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(sceneIndex);
        }
        else
        {
            Debug.LogError($"Сцена с индексом {sceneIndex} не найдена");
        }
    }
    
}
