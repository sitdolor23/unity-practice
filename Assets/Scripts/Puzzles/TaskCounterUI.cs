using UnityEngine;
using TMPro;

public class TaskCounterUI : MonoBehaviour
{
    [SerializeField] private TaskTracker tracker;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        tracker.Changed += Refresh;
    }

    private void OnDisable()
    {
        tracker.Changed -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (tracker.BossUnlocked)
        {
            label.text = "Boss door open!";
        }
        else
        {
            label.text = "Tasks: " + tracker.TasksDone + " / " + tracker.TasksNeeded;
        }
    }

}
