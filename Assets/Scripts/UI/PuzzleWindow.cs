using UnityEngine;

public class PuzzleWindow : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;

    private PuzzleStation station;
    


    public void Open(PuzzleStation openedBy)
    {
        station = openedBy;
        movement.enabled = false;
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
        movement.enabled = true;
    }

    public void Solve()
    {
        Close();
        station.MarkSolved();
    }
}