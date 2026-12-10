using UnityEngine;

public class TutorialHighlight : MonoBehaviour
{
    [Header("Tutorial Settings")]
    [SerializeField] private QTETutorial.TutorialType tutorialType;
    [SerializeField] private TutorialProgressManager tutorialProgress;

    [Header("Highlight Settings")]
    [SerializeField] private Renderer mannequinRenderer;
    [SerializeField] private Color highlightColor = Color.yellow;
    [Header("Pulse Settings")]
    [SerializeField] private float minIntensity = 0.02f;
    [SerializeField] private float maxIntensity = 0.25f;
    [SerializeField] private float pulseSpeed = 2f;

    private float pulseOffset;

    private Material mannequinMaterial;
    private Color originalEmission;

    private void Start()
    {
        if (mannequinRenderer == null ||
            tutorialProgress == null)
            return;

        mannequinMaterial = mannequinRenderer.material;

        if (!mannequinMaterial.HasProperty("_EmissionColor"))
            return;

        originalEmission =
            mannequinMaterial.GetColor("_EmissionColor");

        mannequinMaterial.EnableKeyword("_EMISSION");

        pulseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        if (mannequinMaterial == null ||
            tutorialProgress == null)
            return;

        if (!mannequinMaterial.HasProperty("_EmissionColor"))
            return;

        bool completed =
            tutorialType == QTETutorial.TutorialType.Classic
            ? tutorialProgress.ClassicCompleted
            : tutorialProgress.FaceCompleted;

        if (completed)
        {
            mannequinMaterial.SetColor(
                "_EmissionColor", originalEmission);

            enabled = false;
            return;
        }

        float pulse = (Mathf.Sin(
            Time.time * pulseSpeed + pulseOffset) + 1f) / 2f;

        float intensity = Mathf.Lerp(
            minIntensity, maxIntensity, pulse);

        mannequinMaterial.SetColor(
            "_EmissionColor",
            originalEmission + highlightColor * intensity);
    }

    private void OnDestroy()
    {
        if (mannequinMaterial != null)
            Destroy(mannequinMaterial);
    }
}