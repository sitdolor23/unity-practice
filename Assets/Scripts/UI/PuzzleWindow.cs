using UnityEngine;

public class PuzzleWindow : MonoBehaviour
{

    private PuzzleStation station;


    public void Open(PuzzleStation openedBy)
    {
        station = openedBy;
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Solve()
    {
        gameObject.SetActive(false);
        station.MarkSolved();
    }
}