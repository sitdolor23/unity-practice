using UnityEngine;

public class PuzzleStation : MonoBehaviour
{

    [SerializeField] private Color solvedColor = Color.green;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    
    public void Interact()
    {
        spriteRenderer.color = solvedColor;
    }

}
