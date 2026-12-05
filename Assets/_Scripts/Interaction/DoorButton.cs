using UnityEngine;

public class DoorButton : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private SlidingDoorController _doorController;

    private bool _isLocked;

    public void Interact()
    {
        if (_isLocked)
            return;

        _doorController.OpenDoor();
    }

    public string GetInteractionPrompt()
    {
        return "E  —  OPEN DOOR";
    }

    public void SetLocked(bool isLocked)
    {
        _isLocked = isLocked;
    }
}