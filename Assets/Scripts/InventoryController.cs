using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;

    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefabs;

    public static InventoryController Instance { get; private set; }
    Dictionary<int, int> itemsCountCache = new();
    public event Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
        RebuildItemCount();
        //for (int i = 0; i < slotCount; i++)
        //{
        //    Slot slot = Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<Slot>();
        //    if (i < itemPrefabs.Length)
        //    {
        //        GameObject item= Instantiate(itemPrefabs[i], slot.transform);
        //        item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        //        slot.currentItem = item;
        //    }
        //}

    }

    public void RebuildItemCount()
    {
        itemsCountCache.Clear();
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if(slot.currentItem != null )
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null)
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.quantity;
                }
            }
        }
        OnInventoryChanged?.Invoke();
    }

    public Dictionary<int, int> GetItemCount() => itemsCountCache;

    public bool AddItem(int itemID)
    {
        //проверка на наличие предмета в инвентаре
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();

            GameObject uiPrefab = itemDictionary.GetItemPrefab(itemID);

            if (slot != null && slot.currentItem != null)
            {
                if (uiPrefab != null)
                {

                    Item slotItem= slot.currentItem.GetComponent<Item>();
                    if (slotItem != null && slotItem.ID==itemID)
                    {
                        slotItem.AddToStack();
                        RebuildItemCount();
                        return true;
                    }
                }
                else
            {
                Debug.LogError($"Не найден UI-префаб для предмета с ID {itemID} в ItemDictionary!");
                return false;
            }
            }
        }
        //если пустой слот
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();

            GameObject uiPrefab = itemDictionary.GetItemPrefab(itemID);

            if (slot != null && slot.currentItem == null)
            {
                if (uiPrefab != null)
                {
                    GameObject newItem = Instantiate(uiPrefab, slot.transform);
                    newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    slot.currentItem = newItem;
                    RebuildItemCount();
                    return true;
                }
                else
            {
                Debug.LogError($"Не найден UI-префаб для предмета с ID {itemID} в ItemDictionary!");
                return false;
            }
            }
        }
        Debug.Log("Inventory is full");
        return false;
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData= new List<InventorySaveData>();
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem!=null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                invData.Add(new InventorySaveData 
                {
                    itemID = item.ID, 
                    slotIndex = slotTransform.GetSiblingIndex(),
                    quantity=item.quantity 
                });
            }
        }
        return invData;
    }

    public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    {
        foreach (Transform child in inventoryPanel.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot != null)
            {
                slot.currentItem = null;
                // Если внутри слота есть предмет, удаляем его
                foreach (Transform item in child) Destroy(item.gameObject);
            }
        }

        // Если слотов почему-то нет (например, загрузка без Start), создаем их
        if (inventoryPanel.transform.childCount == 0)
        {
            GenerateSlots();
        }

        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < slotCount)
            {
                Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition=Vector2.zero;

                    Item itemComponent = item.GetComponent<Item>();
                    if(itemComponent != null && data.quantity>1)
                    {
                        itemComponent.quantity = data.quantity;
                        itemComponent.UpdateQuantityDisplay();
                    }

                    slot.currentItem = item;
                }
            }
        }
        RebuildItemCount();
    }

    public void GenerateSlots()
    {
        // Очищаем старые слоты (на всякий случай)
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Создаем новые
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }
    }

    public void RemoveItemsFromInventory(int itemID, int amountToRemove)
    {
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            if (amountToRemove <= 0) break;

            Slot slot = slotTransform.GetComponent<Slot>();
            if(slot?.currentItem?.GetComponent<Item>() is Item item&& item.ID==itemID)
            {
                int removed = Mathf.Min(amountToRemove, item.quantity);
                item.RemoveFromStack(removed);
                amountToRemove-=removed;
                if (item.quantity==0)
                {
                    Destroy(slot.currentItem);
                    slot.currentItem=null;
                }
            }
        }
        RebuildItemCount();

    }
}
