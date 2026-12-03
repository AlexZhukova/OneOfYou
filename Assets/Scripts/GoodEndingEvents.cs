using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GoodEndingEvents : MonoBehaviour
{
    public Image imageToChange; // Reference to the UI Image component
    public Sprite[] sprites; // Array of sprites to cycle through`
    public AudioSource audioSource;

    private int currentSpriteIndex = 0;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
        if (imageToChange == null || sprites == null || sprites.Length < 6)
        {
            Debug.LogError("ImageToChange or Sprites are not assigned or Sprites array has fewer than 6 elements.");
            return;
        }

        // Initialize with the first sprite
        imageToChange.sprite = sprites[currentSpriteIndex];
    }

    void Update()
    {
        // Check if the left mouse button is pressed
        if (Input.GetMouseButtonDown(0))
        {
            // Move to the next sprite in the array
            currentSpriteIndex++;

            // Ensure we do not exceed the array bounds
            if (currentSpriteIndex >= sprites.Length)
            {
                currentSpriteIndex = 0; // Reset to the first sprite if the end is reached
            }

            // Change the image sprite to the next one in the array
            imageToChange.sprite = sprites[currentSpriteIndex];
        }
    }
}
