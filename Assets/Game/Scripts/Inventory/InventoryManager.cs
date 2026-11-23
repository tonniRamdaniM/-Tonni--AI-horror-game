using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{

    private List<ItemData> _item = new List<ItemData>();
    public List<ItemData> Items => _item;
     

    //public List<ItemData> Items { get; } = new List<ItemData>();

    public void AddItems(ItemData item)
    {
        Items.Add(item);
    }

    public bool CheckItem(string id)
    {
        return Items.Exists(itemData => string.Equals(itemData.ID, id));
    }

    public void RemoveItem(ItemData item)
    {
        Items.Remove(item);
    }


}
