using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractions : MonoBehaviour
{
    private PuzzleStation nearbyStation;

    private void Update()
    {
        if (nearbyStation == null) return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            nearbyStation.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PuzzleStation station)) nearbyStation = station;   
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PuzzleStation station) && station == nearbyStation)
        {
            nearbyStation = null;
        }
    }
}
