using UnityEngine;

public class CommunicationRoomEntry : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SlidingDoorController _doorController;
    [SerializeField] private DoorButton _doorButton;
    [SerializeField] private Collider _buttonInteractionCollider;

    private bool _hasPlayerEntered;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasPlayerEntered)
            return;

        if (!other.GetComponentInParent<CharacterController>())
            return;

        _hasPlayerEntered = true;

        // Lock the entrance button.
        _doorButton.SetLocked(true);

        // Stop detecting interactions with the button.
        _buttonInteractionCollider.enabled = false;

        // Close the entrance behind the player.
        _doorController.CloseDoor();
    }
}