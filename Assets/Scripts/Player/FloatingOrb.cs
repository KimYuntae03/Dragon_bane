using UnityEngine;

[DisallowMultipleComponent]
public class FloatingOrb : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float floatHeight = 0.12f;
    [SerializeField] private float floatSpeed = 2f;

    private Vector3 restingOffset;

    private void Awake()
    {
        restingOffset = visualRoot != null
            ? visualRoot.InverseTransformPoint(transform.position)
            : transform.localPosition;
    }

    private void LateUpdate()
    {
        Vector3 restingPosition = visualRoot != null
            ? visualRoot.TransformPoint(restingOffset)
            : transform.parent.TransformPoint(restingOffset);

        transform.position = restingPosition +
            Vector3.up * (Mathf.Sin(Time.time * floatSpeed) * floatHeight);
    }
}
