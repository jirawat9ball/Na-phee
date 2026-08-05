using UnityEngine;

public interface IPickupable
{
    void Pickup(GameObject interactor);
    string GetPickupPrompt();
}
