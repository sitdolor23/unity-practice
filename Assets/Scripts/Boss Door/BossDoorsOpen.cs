using UnityEngine;

public class BossDoorOpen : MonoBehaviour
{
    [SerializeField] private TaskTracker tracker;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;


    private void Awake()
    {
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        tracker.Unlocked += Refresh;
    }

    private void OnDisable()
    {
        tracker.Unlocked -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (tracker.BossUnlocked)
        {
            col.enabled = false;
            spriteRenderer.enabled = false;
        }
    }
}
