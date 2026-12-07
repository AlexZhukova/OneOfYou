using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BodyPartQTEManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject qtePanel;
    [SerializeField] private Transform bodyPartsContainer;

    [Header("Prefab")]
    [SerializeField] private BodyPartQTEButton BodyPartQTEButtonPrefab;

    [Header("Tutorial Settings")]
    [SerializeField] private List<ItemData> tutorialItems = new();
    [SerializeField] private TextMeshProUGUI tutorialInstruction;

    [Header("QTE Timer")]
    [SerializeField] private Slider qteTimerSlider;
    [SerializeField] private float qteTime = 3f;

    private float timeRemaining;
    private bool qteActive;
    private bool tutorialMode = false;
    public bool IsQTEActive => qteActive;

    private ItemData correctItem;
    private DialogueManager dialogueManager;

    private void Update()
    {
        if (!qteActive || tutorialMode)
            return;

        timeRemaining -= Time.unscaledDeltaTime;
        qteTimerSlider.value = timeRemaining;

        if (timeRemaining <= 0f)
        {
            qteActive = false;

            Debug.Log("QTE FAILED! Time is over!");

            qtePanel.SetActive(false);
            ClearBodyParts();

            dialogueManager.QTEFailed();
        }
    }

    public void StartTestQTE(ItemData correctItem, DialogueManager dialogueManager, bool tutorialMode = false)
    {
        this.correctItem = correctItem;
        this.dialogueManager = dialogueManager;
        this.tutorialMode = tutorialMode;

        qtePanel.SetActive(true);

        qteTimerSlider.gameObject.SetActive(!tutorialMode);

        if (tutorialInstruction != null)
        {
            tutorialInstruction.gameObject.SetActive(tutorialMode);

            if (tutorialMode && correctItem != null)
            {
                tutorialInstruction.text =
                    "Select the correct body part:\n" +
                    correctItem.itemName;
            }
        }

        qteActive = true;
        timeRemaining = qteTime;

        qteTimerSlider.minValue = 0f;
        qteTimerSlider.maxValue = qteTime;
        qteTimerSlider.value = qteTime;

        List<Vector2> usedPositions = new List<Vector2>();
        List<ItemData> items = new List<ItemData>();

        if (tutorialMode)
        {
            items.AddRange(tutorialItems);

            if (!items.Contains(correctItem))
            {
                items.Add(correctItem);
            }
        }
        else
        {
            foreach (InventoryItem inventoryItem in Inventory.Instance.inventory)
            {
                items.Add(inventoryItem.itemData);
            }
        }

        foreach (ItemData item in items)
        {
            if (item == null)
                continue;

            BodyPartQTEButton newButton =
                Instantiate(BodyPartQTEButtonPrefab, bodyPartsContainer);

            newButton.Setup(item, OnBodyPartClicked);

            RectTransform buttonRect = newButton.GetComponent<RectTransform>();
            RectTransform containerRect = bodyPartsContainer.GetComponent<RectTransform>();

            float halfWidth = containerRect.rect.width / 2f;
            float halfHeight = containerRect.rect.height / 2f;

            Vector2 newPosition = Vector2.zero;

            float minimumDistance = 100f;

            for (int attempt = 0; attempt < 50; attempt++)
            {
                float x = Random.Range(-halfWidth + 50f, halfWidth - 50f);
                float y = Random.Range(-halfHeight + 50f, halfHeight - 50f);

                Vector2 testPosition = new Vector2(x, y);

                bool positionIsFree = true;

                foreach (Vector2 usedPosition in usedPositions)
                {
                    if (Vector2.Distance(testPosition, usedPosition) < minimumDistance)
                    {
                        positionIsFree = false;
                        break;
                    }
                }

                if (positionIsFree)
                {
                    newPosition = testPosition;
                    break;
                }
            }

            buttonRect.anchoredPosition = newPosition;
            usedPositions.Add(newPosition);
        }
    }
    private void OnBodyPartClicked(ItemData selectedItem)
    {
        if (!qteActive)
            return;

        if (tutorialMode)
        {
            if (selectedItem == correctItem)
            {
                qteActive = false;

                Debug.Log("Tutorial QTE completed!");

                TutorialProgressManager tutorialProgress = FindAnyObjectByType<TutorialProgressManager>();

                if (tutorialProgress != null)
                {
                    tutorialProgress.CompleteClassicTutorial();
                }

                qtePanel.SetActive(false);
                ClearBodyParts();

                tutorialMode = false;

                PlayerMovement playerMovement = FindAnyObjectByType<PlayerMovement>();

                PlayerController playerController =
                    FindAnyObjectByType<PlayerController>();

                if (playerMovement != null)
                    playerMovement.controlsLocked = false;

                if (playerController != null)
                    playerController.controlsLocked = false;

                Time.timeScale = 1f;

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                Debug.Log("Wrong item! Try again.");
            }

            return;
        }

        if (selectedItem == correctItem)
        {
            qteActive = false;

            Debug.Log("QTE SUCCESS! Correct body part: " + selectedItem.itemName);

            qtePanel.SetActive(false);
            ClearBodyParts();

            dialogueManager.QTESucceeded();
        }
        else
        {
            qteActive = false;

            Debug.Log("QTE FAILED! Wrong body part: " + selectedItem.itemName);

            qtePanel.SetActive(false);
            ClearBodyParts();

            dialogueManager.QTEFailed();
        }
    }
    private void ClearBodyParts()
    {
        foreach (Transform child in bodyPartsContainer)
        {
            Destroy(child.gameObject);
        }
    }
}
