using System;
using UnityEngine;

public class TaskTracker : MonoBehaviour
{
    [SerializeField] private int tasksNeeded = 3;

    public event Action Changed;
    public event Action Unlocked;

    public int TasksDone { get; private set; }
    public int TasksNeeded => tasksNeeded;
    public bool BossUnlocked => TasksDone >= tasksNeeded;

    public void AddTask()
    {
        TasksDone++;
        Changed?.Invoke();
        if (TasksDone >= tasksNeeded) Unlocked?.Invoke();
    }
}