using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DoorOpen : MonoBehaviour
{
    [Tooltip("if empty everything is whitelisted")]
    public List<string> tagWhitelist;
    public UnityEvent onDoorOpen;
    public UnityEvent onDoorClosed;
    public Animator animator;


    private void OnTriggerEnter(Collider other)
    {
        if (tagWhitelist.Count == 0 || tagWhitelist.Contains(other.gameObject.tag))
        {
            onDoorOpen?.Invoke();
            animator.SetBool("isOpen", true);
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (tagWhitelist.Count == 0 || tagWhitelist.Contains(other.gameObject.tag))
        {
            onDoorClosed?.Invoke();
            animator.SetBool("isOpen", false);
        }
    }
}