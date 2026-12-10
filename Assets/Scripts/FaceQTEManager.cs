using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FaceQTEManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject faceQTEPanel;
    [SerializeField] private RectTransform leftItemsPanel;
    [SerializeField] private RectTransform rightItemsPanel;

    [Header("Prefab")]
    [SerializeField] private DraggableQTEItem draggableItemPrefab;

    [Header("QTE Timer")]
    [SerializeField] private Slider qteTimerSlider;
    [SerializeField] private float qteTime = 5f;

    [Header("Tutorial Settings")]
    [SerializeField] private List<ItemData> tutorialItems = new();
    [SerializeField] private TextMeshProUGUI tutorialInstruction;

    private float timeRemaining;
    private bool qteActive;
    private bool tutorialMode = false;
    public bool IsQTEActive => qteActive;

    private ItemData requiredItem;
    private DialogueManager dialogueManager;

    public void SetRequiredItem(ItemData item)
    {
        requiredItem = item;
    }
    public void SetDialogueManager(DialogueManager manager)
    {
        dialogueManager = manager;
    }

    public void CheckDroppedItem(ItemData selectedItem, FaceZone droppedZone, FaceZone correctZone)
    {
        if (!qteActive)
            return;

        bool success = selectedItem == requiredItem
            && droppedZone == correctZone;

        if (tutorialMode && !success)
        {
            Debug.Log("Wrong item or zone! Try again.");
            return;
        }

        FinishQTE(success);
    }

    private void Update()
    {

        if (!qteActive || tutorialMode)
            return;

        timeRemaining -= Time.unscaledDeltaTime;
        qteTimerSlider.value = Mathf.Max(0f, timeRemaining);

        if (timeRemaining <= 0f)
        {
            FinishQTE(false);
        }
    }
    public void StartTestQTE(ItemData item, bool tutorialMode = false)
    {
        this.tutorialMode = tutorialMode;

        if (tutorialMode)
        {
            dialogueManager = null;
        }

        SetRequiredItem(item);
        StartFaceQTE();
    }
    private void StartFaceQTE()
    {
        ClearItems();

        faceQTEPanel.SetActive(true);
        qteTimerSlider.gameObject.SetActive(!tutorialMode);

        if (tutorialInstruction != null)
        {
            tutorialInstruction.gameObject.SetActive(tutorialMode);

            if (tutorialMode && requiredItem != null)
            {
                tutorialInstruction.text =
                    "Drag the correct body part to its place:\n" +
                    requiredItem.itemName;
            }
        }

        qteActive = true;
        timeRemaining = qteTime;

        qteTimerSlider.minValue = 0f;
        qteTimerSlider.maxValue = qteTime;
        qteTimerSlider.value = qteTime;

        List<ItemData> items = new List<ItemData>();

        if (tutorialMode)
        {
            items.AddRange(tutorialItems);

            if (!items.Contains(requiredItem))
            {
                items.Add(requiredItem);
            }
        }
        else
        {
            foreach (InventoryItem inventoryItem in Inventory.Instance.inventory)
            {
                items.Add(inventoryItem.itemData);
            }
        }

        items.RemoveAll(item => item == null);

        for (int i = items.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            ItemData temp = items[i];
            items[i] = items[randomIndex];
            items[randomIndex] = temp;
        }

        List<Vector2> leftPositions = new List<Vector2>();
        List<Vector2> rightPositions = new List<Vector2>();

        for (int i = 0; i < items.Count; i++)
        {
            RectTransform parent =
                i % 2 == 0 ? leftItemsPanel : rightItemsPanel;

            DraggableQTEItem newItem =
                Instantiate(draggableItemPrefab, parent);

            ItemData data = items[i];

            Image image = newItem.GetComponent<Image>();
            image.sprite = data.icon;

            FaceZone zone = FaceZone.Middle;

            string itemName = data.itemName.ToLower();

            if (itemName.Contains("teeth"))
            {
                zone = FaceZone.Mouth;
            }
            else if (itemName.Contains("hair") || itemName.Contains("horn"))
            {
                zone = FaceZone.Forehead;
            }

            newItem.Setup(data, zone);

            RectTransform rect = newItem.GetComponent<RectTransform>();

            List<Vector2> usedPositions =
                i % 2 == 0 ? leftPositions : rightPositions;

            float padding = 45f;
            float minimumDistance = 90f;

            float halfWidth = parent.rect.width / 2f;
            float halfHeight = parent.rect.height / 2f;

            Vector2 randomPosition = Vector2.zero;
            bool foundPosition = false;

            for (int attempt = 0; attempt < 100; attempt++)
            {
                Vector2 candidate = new Vector2(
                    Random.Range(-halfWidth + padding, halfWidth - padding),
                    Random.Range(-halfHeight + padding, halfHeight - padding)
                );

                bool positionFree = true;

                foreach (Vector2 used in usedPositions)
                {
                    if (Vector2.Distance(candidate, used) < minimumDistance)
                    {
                        positionFree = false;
                        break;
                    }
                }

                if (positionFree)
                {
                    randomPosition = candidate;
                    foundPosition = true;
                    break;
                }
            }

            if (!foundPosition)
            {
                Debug.LogWarning("Not enough space for QTE items!");
            }

            rect.anchoredPosition = randomPosition;
            usedPositions.Add(randomPosition);
        }
    }
    private void ClearItems()
    {
        foreach (Transform child in leftItemsPanel)
            Destroy(child.gameObject);

        foreach (Transform child in rightItemsPanel)
            Destroy(child.gameObject);
    }

    private void FinishQTE(bool success)
    {
        if (!qteActive)
            return;

        qteActive = false;

        Debug.Log(success
            ? "Face QTE SUCCESS!"
            : "Face QTE FAILED!");

        faceQTEPanel.SetActive(false);
        ClearItems();

        if (tutorialMode)
        {
            tutorialMode = false;

            if (success)
            {
                TutorialProgressManager tutorialProgress =
                    FindAnyObjectByType<TutorialProgressManager>();

                if (tutorialProgress != null)
                {
                    tutorialProgress.CompleteFaceTutorial();
                }
            }

            PlayerMovement playerMovement =
                FindAnyObjectByType<PlayerMovement>();

            PlayerController playerController =
                FindAnyObjectByType<PlayerController>();

            if (playerMovement != null)
                playerMovement.controlsLocked = false;

            if (playerController != null)
                playerController.controlsLocked = false;

            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Debug.Log("Face Tutorial completed!");

            return;
        }

        if (dialogueManager != null)
        {
            if (success)
                dialogueManager.QTESucceeded();
            else
                dialogueManager.QTEFailed();
        }
    }
}
