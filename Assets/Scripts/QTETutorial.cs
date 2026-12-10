using UnityEngine;

public class QTETutorial : MonoBehaviour
{
    public enum TutorialType
    {
        Classic,
        Face
    }

    [Header("Tutorial Settings")]
    [SerializeField] private TutorialType tutorialType;
    [SerializeField] private BodyPartQTEManager bodyPartQTEManager;
    [SerializeField] private FaceQTEManager faceQTEManager;
    [SerializeField] private ItemData tutorialItem;
    [SerializeField] private float interactionRange = 2f;

    private Transform player;
    private bool tutorialStarted = false;

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (player == null || Time.timeScale == 0f)
            return;

        if (tutorialStarted)
            return;

        if (bodyPartQTEManager != null &&
            bodyPartQTEManager.IsQTEActive)
            return;

        if (faceQTEManager != null &&
            faceQTEManager.IsQTEActive)
            return;

        float distance = Vector3.Distance(
            transform.position, player.position);

        if (distance <= interactionRange)
        {
            StartTutorial();
        }
    }

    private void StartTutorial()
    {
        if (tutorialItem == null)
            return;

        if (tutorialType == TutorialType.Classic &&
            bodyPartQTEManager == null)
            return;

        if (tutorialType == TutorialType.Face &&
            faceQTEManager == null)
            return;

        tutorialStarted = true;

        PlayerMovement playerMovement =
            player.GetComponent<PlayerMovement>();

        PlayerController playerController =
            player.GetComponent<PlayerController>();

        if (playerMovement != null)
            playerMovement.controlsLocked = true;

        if (playerController != null)
            playerController.controlsLocked = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        switch (tutorialType)
        {
            case TutorialType.Classic:
                bodyPartQTEManager.StartTestQTE(
                    tutorialItem, null, true);
                break;

            case TutorialType.Face:
                faceQTEManager.StartTestQTE(
                    tutorialItem, true);
                break;
        }
    }
}