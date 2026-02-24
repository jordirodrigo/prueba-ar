using UnityEngine;

public class MixamoRetarget : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public PoseCubes poseCubes;

    [Header("Adjustments")]
    public float verticalOffset = -1f;
    public float scaleMultiplier = 1.8f;

    private Transform[] landmarkObjects;
    private bool initialized = false;

    void Update()
    {
        if (!initialized)
        {
            TryInitialize();
            return;
        }

        MoveRoot();
        OrientBody();
        ScaleCharacter();
    }

    void TryInitialize()
    {
        if (poseCubes == null) return;

        var landmarks = poseCubes.GetLandmarks();

        if (landmarks == null || landmarks.Length < 33)
            return;

        landmarkObjects = landmarks;
        initialized = true;
    }

    void MoveRoot()
    {
        Vector3 leftHip = landmarkObjects[23].position;
        Vector3 rightHip = landmarkObjects[24].position;

        Vector3 center = (leftHip + rightHip) * 0.5f;
        center.y += verticalOffset;

        animator.transform.position = center;
    }

    void ScaleCharacter()
    {
        float shoulderDist = Vector3.Distance(
            landmarkObjects[11].position,
            landmarkObjects[12].position
        );

        animator.transform.localScale = Vector3.one * shoulderDist * scaleMultiplier;
    }

    void OrientBody()
    {
        Vector3 leftShoulder = landmarkObjects[11].position;
        Vector3 rightShoulder = landmarkObjects[12].position;

        Vector3 shoulderDir = (rightShoulder - leftShoulder).normalized;

        Vector3 forward = Vector3.Cross(Vector3.up, shoulderDir).normalized;

        if (forward != Vector3.zero)
            animator.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
}