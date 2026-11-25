using UnityEngine;

public class Battrey : Item
{
    [SerializeField]
    private float _battreyLevelAdded;
    public override void Pickup(PlayerCharacter character)
    {
        base.Pickup(character);
        character.FlashLight.AddBattreyLevel(_battreyLevelAdded);
    }
}
