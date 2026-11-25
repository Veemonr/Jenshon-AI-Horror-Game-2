using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    private List<ItemData> _item = new List<ItemData>();
    public List<ItemData> Items => _item;
    //public List<ItemData> Items { get; set; } = new List<ItemData>();

    public void AddItems(ItemData item)
    {
        Items.Add(item);
    }

    public bool CheckItem(string id)
    {
        bool ifExsist = Items.Exists(item => string.Equals(item.ID, id));
        return ifExsist;
    }

    public void RemoveItems(ItemData item)
    {

        Items.Remove(item);
    }
}
