using UnityEngine;

public interface IInteractable
{
    void Interact(GameObject interactor);
    string GetInteractionPrompt();
    void ShowIndicator(bool show);
}

