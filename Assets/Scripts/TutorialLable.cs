using UnityEngine;
using TMPro;

public class TutorialLabel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text label;
    [SerializeField] private Camera playerCamera;

    [Header("Pulse Settings")]
    [SerializeField] private Color textColor = Color.yellow;
    [SerializeField] private float pulseSpeed = 2f;

    [Range(0f, 1f)]
    [SerializeField] private float minAlpha = 0.4f;

    private void Start()
    {
        if (label == null)
            label = GetComponent<TMP_Text>();

        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void LateUpdate()
    {


        if (label != null)
        {
            float pulse =
                (Mathf.Sin(Time.unscaledTime * pulseSpeed) + 1f) / 2f;

            Color color = textColor;
            color.a = Mathf.Lerp(minAlpha, 1f, pulse);

            label.color = color;
        }
    }
}