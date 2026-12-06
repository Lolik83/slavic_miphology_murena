using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;
    public int quantity = 1;

    private TMP_Text quantityText;
    private bool isInitialized = false;

    
    private void Awake()
    {
        // Пытаемся найти текст при создании
        quantityText = GetComponentInChildren<TMP_Text>(true);
    }

    private void Start()
    {
        // Повторная проверка на всякий случай, если Awake не сработал
        if (quantityText == null)
        {
            quantityText = GetComponentInChildren<TMP_Text>(true);
        }

        isInitialized = true;
        UpdateQuantityDisplay();
    }

    public void UpdateQuantityDisplay()
    {
        //if (!isInitialized) return; // Не обновляем, пока не прошла инициализация

        //if (quantityText != null)
        //{
        //    quantityText.text = quantity > 1 ? quantity.ToString() : "";
        //}
        //else
        //{
        //    // Если текста нет, выводим ошибку только один раз при старте
        //    Debug.LogError($"В префабе предмета {Name} (ID: {ID}) не найден компонент TMP_Text для отображения количества!", this);
        //}

        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
        }
    }

    public void AddToStack(int amount=1)
    {
        quantity += amount;
        UpdateQuantityDisplay();
    }
    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity);
        quantity-=removed;
        UpdateQuantityDisplay() ;
        return removed;
    }
    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();
        return clone;
    }

    public virtual void UseItem()
    {
        Debug.Log("Using item " + Name);
    }

    public virtual void ShowPopUp()
    {
        //Sprite itemIcon = GetComponent<SpriteRenderer>().sprite;
        //if (ItemPickUpUIController.Instance!=null)
        //{
        //    ItemPickUpUIController.Instance.ShowItemPickUp(Name, itemIcon);
        //}
        Sprite itemIcon = null;

        // 1. Пытаемся взять спрайт из Image (для UI)
        Image uiImage = GetComponent<Image>();
        if (uiImage != null)
        {
            itemIcon = uiImage.sprite;
        }
        // 2. Если это мирской объект, берем из SpriteRenderer
        else
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                itemIcon = spriteRenderer.sprite;
            }
        }

        if (ItemPickUpUIController.Instance != null && itemIcon != null)
        {
            ItemPickUpUIController.Instance.ShowItemPickUp(Name, itemIcon);
        }
    }
}
