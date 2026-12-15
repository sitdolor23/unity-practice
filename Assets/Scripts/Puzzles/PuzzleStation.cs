using UnityEngine;

public class PuzzleStation : MonoBehaviour
{
    [SerializeField] private Color solvedColor = Color.green;
    [SerializeField] private PuzzleWindow window;

    private TaskTracker tracker;
    private SpriteRenderer spriteRenderer;
    private bool isSolved;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        tracker = GetComponentInParent<TaskTracker>();
    }

    public void Interact()
    {
        if (isSolved) return;
        window.Open(this);
    }

    public void MarkSolved()
    {
        isSolved = true;
        spriteRenderer.color = solvedColor;
        tracker.AddTask();
    }

}