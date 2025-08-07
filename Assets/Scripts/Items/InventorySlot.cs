using UnityEngine.UI;
using UnityEngine;
using TMPro;


// visual container for inventory
public class InventorySlot : MonoBehaviour
{
    [Header("UI elements")]
    [SerializeField] private Image spriteImage;
    [SerializeField] private TMP_Text countText;

    [Header("Other")]
    [SerializeField] private Sprite placeHolder;


    int count;

    void Awake()
    {
        ClearItem();
    }

    public void SetItem(Item item, int num)
    {
        count = num;
        spriteImage.sprite = item.sprite;
        UpdateCount();
    }

    public void ClearItem()
    {
        spriteImage.sprite = placeHolder;
        count = 0;
        UpdateCount();
    }

    public void UpdateCount()
    {
        if (count == 0)
        {
            countText.text = "";
        }
        else
        {
            countText.text = $"{count}";
        }
    }
}
