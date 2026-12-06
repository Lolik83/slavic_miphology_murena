using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IPointerClickHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;

    public GameObject worldPrefab;

    public float minDropDistance = 0.8f;
    public float maxDropDistance = 2f;
    private InventoryController inventoryController;

    

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        inventoryController = InventoryController.Instance;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;

    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1.0f;

        //Slot dropSlot = eventData.pointerEnter.GetComponent<Slot>();
        //if (dropSlot == null )
        //{
        //    GameObject dropItem = eventData.pointerEnter;
        //    if (dropItem != null )
        //    {
        //        dropSlot = dropItem.GetComponentInParent<Slot>();
        //    }
        //}
        Slot dropSlot = null;
        if (eventData.pointerEnter != null)
        {
            dropSlot = eventData.pointerEnter.GetComponent<Slot>();
            if (dropSlot == null)
            {
                dropSlot = eventData.pointerEnter.GetComponentInParent<Slot>();
            }
        }
        Slot originalSlot = originalParent.GetComponent<Slot>();

        if (dropSlot != null)
        {
            if (dropSlot.currentItem != null)
            {
                Item draggedItem = GetComponent<Item>();
                Item targetItem = dropSlot.currentItem.GetComponent<Item>();

                if (draggedItem.ID == targetItem.ID)
                {
                    targetItem.AddToStack(draggedItem.quantity);
                    originalSlot.currentItem = null;
                    Destroy(gameObject);
                }
                else
                {
                    //смена разных предметов
                    dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                    originalSlot.currentItem = dropSlot.currentItem;
                    dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    transform.SetParent(dropSlot.transform);
                    dropSlot.currentItem = gameObject;
                    GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                }


            }
            else
            {
                originalSlot.currentItem = null;
                transform.SetParent(dropSlot.transform);
                dropSlot.currentItem = gameObject;
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            }
        }
        else
        {
            Debug.Log("IsWithinInventory: " + IsWithinInventory(eventData.position));
            if (!IsWithinInventory(eventData.position))
            {
                DropItem(originalSlot);
            }
            else
            {
                transform.SetParent(originalParent);
                //RectTransform rt = GetComponent<RectTransform>();
                //rt.anchoredPosition = Vector2.zero;
                //rt.localScale = Vector3.one;
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            }
        }
        //if (gameObject!=null)
        //{
        //    //GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        //    RectTransform rt = GetComponent<RectTransform>();
        //    rt.anchoredPosition = Vector2.zero;
        //    rt.localScale = Vector3.one;

        //}
    }

    bool IsWithinInventory(Vector2 mousePosition)
    {
        RectTransform inventoryRect = originalParent.parent.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, mousePosition);

    }

    void DropItem(Slot originalSlot)
    {
        Item item = GetComponent<Item>();
        int quantity = item.quantity;

        if (quantity > 1)
        {
            item.RemoveFromStack();
            transform.SetParent(originalParent);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            quantity = 1;
        }
        else
        {
            originalSlot.currentItem = null;

        }


        Transform playerTranform = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTranform == null)
        {
            Debug.LogError("Missing player tag");
            return;
        }

        Vector2 dropOffset = Random.insideUnitCircle.normalized * Random.Range(minDropDistance, maxDropDistance);
        Vector2 dropPosition = (Vector2)playerTranform.position + dropOffset;

        //Instantiate(gameObject, dropPosition, Quaternion.identity);
        if (worldPrefab != null)
        {
            GameObject dropItem = Instantiate(worldPrefab, dropPosition, Quaternion.identity);
            Item droppedItem = dropItem.GetComponent<Item>();
            droppedItem.quantity = 1;
            dropItem.GetComponent<BounceEffect>().StartBounce();
        }
        else
        {
            Debug.LogError("World Prefab не назначен в инспекторе!");
        }
        if (quantity <= 1 && originalSlot.currentItem == null) 
        {
            Destroy(gameObject);
        }

        InventoryController.Instance.RebuildItemCount();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            SplitStack();
        }
    }

    private void SplitStack()
    {
        Item item = GetComponent<Item>();
        if (item == null || item.quantity<=1)
        {
            return;
        }
        int splitAmount = item.quantity / 2;
        if (splitAmount <= 0) return;

        item.RemoveFromStack(splitAmount);
        GameObject newItem = item.CloneItem(splitAmount);

        if (inventoryController==null|| newItem==null) return;
        foreach (Transform slotTransform in inventoryController.inventoryPanel.transform)
        {
            Slot slot =slotTransform.GetComponent<Slot>();
            if (slot != null&& slot.currentItem==null)
            {
                slot.currentItem=newItem;
                newItem.transform.SetParent(slot.transform);
                newItem.GetComponent<RectTransform>().anchoredPosition=Vector2.zero;
                return;
            }
        }
        item.AddToStack(splitAmount); ;
        Destroy(newItem);
    }
}
