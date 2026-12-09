using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameProgressManager : MonoBehaviour
{
    [Header("Required Monsters")]
    [SerializeField] private List<GuardAI> requiredMonsters = new();

    [Header("Game Ending")]
    [SerializeField] private UnityEvent onAllMonstersCompleted;

    private HashSet<GuardAI> completedMonsters = new();

    private bool gameCompleted = false;
    public GameObject character;

    public void RegisterCompletedMonster(GuardAI monster)
    {
        if (gameCompleted)
            return;

        if (!requiredMonsters.Contains(monster))
            return;

        if (!completedMonsters.Add(monster))
            return;

        Debug.Log("Monster completed: " + monster.name);

        Debug.Log("Progress: " + completedMonsters.Count
            + "/" + requiredMonsters.Count);

        if (completedMonsters.Count == requiredMonsters.Count)
        {
            gameCompleted = true;

            Debug.Log("All monsters completed!");

            onAllMonstersCompleted?.Invoke();

            if (character != null)
            {
                character.SetActive(true);
                character.GetComponent<Animator>().SetBool("EndingTrigger", true);
            }
        }
    }

    public void ResetProgress()
    {
        completedMonsters.Clear();

        gameCompleted = false;

        foreach (GuardAI monster in requiredMonsters)
        {
            if (monster != null)
            {
                monster.ResetGuard();
            }
        }

        Debug.Log("Game progress reset!");
    }
}