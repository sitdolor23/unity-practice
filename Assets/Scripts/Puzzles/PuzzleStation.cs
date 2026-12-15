using UnityEngine;

public class PuzzleStation : MonoBehaviour
{
    [SerializeField] private Color solvedColor = Color.green;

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

        isSolved = true;
        spriteRenderer.color = solvedColor;
        tracker.AddTask();
    }
}