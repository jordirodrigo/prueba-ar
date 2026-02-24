using UnityEngine;
using System.Collections.Generic;

public class SimpleHumanoidRetarget : MonoBehaviour
{
    public PoseLandmarkProvider provider;
    public Animator animator;

    Dictionary<Transform, Quaternion> initialLocalRot = new Dictionary<Transform, Quaternion>();

    Transform lUpperArm, lLowerArm;
    Transform rUpperArm, rLowerArm;

    void Start()
    {
        lUpperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        lLowerArm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
        rUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        rLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);

        SaveInitial(lUpperArm);
        SaveInitial(lLowerArm);
        SaveInitial(rUpperArm);
        SaveInitial(rLowerArm);
    }

    void SaveInitial(Transform t)
    {
        initialLocalRot[t] = t.localRotation;
    }

    void Update()
    {
        ApplyBone(lUpperArm, 11, 13);
        ApplyBone(lLowerArm, 13, 15);
        ApplyBone(rUpperArm, 12, 14);
        ApplyBone(rLowerArm, 14, 16);
    }

    void ApplyBone(Transform bone, int startIdx, int endIdx)
    {
        Vector3 start = provider.GetLandmark(startIdx);
        Vector3 end = provider.GetLandmark(endIdx);

        Vector3 dir = (end - start).normalized;
        if (dir == Vector3.zero) return;

        // Convertimos dirección a espacio local del padre
        Vector3 localDir = bone.parent.InverseTransformDirection(dir);

        Quaternion target = Quaternion.FromToRotation(Vector3.forward, localDir);

        bone.localRotation = initialLocalRot[bone] * target;
    }
}