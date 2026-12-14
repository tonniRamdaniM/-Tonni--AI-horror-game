using UnityEngine;

public class Battery : Item
{
    [SerializeField]
    private float _batteryLevel;

    public override void Pickup(PlayerCharacter character)
    {
        base.Pickup(character);
        character.Flashlight.RefillBatteryLevel(_batteryLevel);
    }
}
