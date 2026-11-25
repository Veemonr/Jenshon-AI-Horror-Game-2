using UnityEngine;
using UnityEngine.Events;

public class Item: MonoBehaviour, IInteractable, IPickable
{
    [SerializeField]
    private ItemData _itemData;

    [SerializeField]

    public UnityEvent OnItemPicked;

    public string Name => _itemData.Name;
    public string ID => _itemData.ID;

    public void Interact(PlayerCharacter character) {
        Pickup(character);
    }
    [ContextMenu("Interact Item")]
    public virtual void Pickup(PlayerCharacter character)
    {
        ItemData newData = new ItemData(_itemData.ID, _itemData.Name);
        character.Inventory.AddItems(newData);
        OnItemPicked.Invoke();
        Destroy(gameObject);
    }
}
