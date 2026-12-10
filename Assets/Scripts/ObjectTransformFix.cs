using UnityEngine;

public class ObjectTransformFix : MonoBehaviour
{
    public Transform newTransform;
    public Transform targetObjectTransform;
    public void ChangeTransform()
    {
        if (targetObjectTransform != null && newTransform != null)
        {
            targetObjectTransform.position = newTransform.position;
            targetObjectTransform.rotation = newTransform.rotation;
            targetObjectTransform.localScale = newTransform.localScale;
        }
    }
}
