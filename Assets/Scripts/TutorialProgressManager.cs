using UnityEngine;

public class TutorialProgressManager : MonoBehaviour
{
    [Header("Tutorial Barrier")]
    [SerializeField] private GameObject tutorialBarrier;

    private bool classicCompleted = false;
    private bool faceCompleted = false;

    public bool ClassicCompleted => classicCompleted;
    public bool FaceCompleted => faceCompleted;

    public bool AllTutorialsCompleted =>
        classicCompleted && faceCompleted;

    public void CompleteClassicTutorial()
    {
        classicCompleted = true;

        Debug.Log("Classic tutorial completed!");

        CheckTutorialProgress();
    }

    public void CompleteFaceTutorial()
    {
        faceCompleted = true;

        Debug.Log("Face tutorial completed!");

        CheckTutorialProgress();
    }

    private void CheckTutorialProgress()
    {
        if (AllTutorialsCompleted)
        {
            if (tutorialBarrier != null)
                tutorialBarrier.SetActive(false);

            Debug.Log("All tutorials completed! Exit unlocked!");
        }
    }
}