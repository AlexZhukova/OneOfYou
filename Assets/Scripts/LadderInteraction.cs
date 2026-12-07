using UnityEngine;

public class LadderInteraction : MonoBehaviour
{
    [Header("Ladder Settings")]
    [SerializeField] private Transform exitPoint;
    [SerializeField] private float interactionRange = 2f;

    [Header("Highlight Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Collider ladderCollider;
    [SerializeField] private Renderer ladderRenderer;
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private float highlightIntensity = 0.5f;

    private Transform player;
    private CharacterController characterController;

    private Material ladderMaterial;
    private Color originalEmission;

    private bool isHighlighted;

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;

            characterController =
                playerObject.GetComponent<CharacterController>();
        }

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (ladderRenderer != null)
        {
            ladderMaterial = ladderRenderer.material;

            originalEmission =
                ladderMaterial.GetColor("_EmissionColor");

            ladderMaterial.EnableKeyword("_EMISSION");
        }
    }

    private void Update()
    {
        if (player == null || exitPoint == null ||
            playerCamera == null || ladderCollider == null)
            return;

        if (Time.timeScale == 0f)
        {
            SetHighlight(false);
            return;
        }

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        bool lookingAtLadder = false;

        if (Physics.Raycast(ray, out RaycastHit hit,
            interactionRange))
        {
            lookingAtLadder = hit.collider == ladderCollider;
        }

        SetHighlight(lookingAtLadder);

        if (lookingAtLadder && Input.GetKeyDown(KeyCode.E))
        {
            SetHighlight(false);
            TeleportPlayer();
        }
    }

    private void SetHighlight(bool active)
    {
        if (ladderMaterial == null || isHighlighted == active)
            return;

        isHighlighted = active;

        ladderMaterial.SetColor(
            "_EmissionColor",
            active
                ? highlightColor * highlightIntensity
                : originalEmission);
    }

    private void TeleportPlayer()
    {
        if (characterController != null)
            characterController.enabled = false;

        player.position = exitPoint.position;

        if (characterController != null)
            characterController.enabled = true;

        Debug.Log("Player exited the bunker!");
    }

    private void OnDestroy()
    {
        if (ladderMaterial != null)
            Destroy(ladderMaterial);
    }
}