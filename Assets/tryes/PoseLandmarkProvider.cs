using System.Collections.Generic;
using UnityEngine;
using Mediapipe.Tasks.Vision.PoseLandmarker;
using Mediapipe.Unity.Sample.PoseLandmarkDetection;

public class PoseLandmarkProvider : MonoBehaviour
{
    public PoseLandmarkerRunner runner;

    public Vector3[] landmarks = new Vector3[33];

    void Start()
    {
        runner.OnPoseUpdated += OnPoseResult;
    }

    void OnPoseResult(PoseLandmarkerResult result)
    {
        if (result.poseLandmarks == null || result.poseLandmarks.Count == 0)
            return;

        var lm = result.poseLandmarks[0].landmarks;

        for (int i = 0; i < lm.Count; i++)
        {
            landmarks[i] = new Vector3(
                lm[i].x - 0.5f,
                0.5f - lm[i].y,
                -lm[i].z
            );
        }
    }

    public Vector3 GetLandmark(int index)
    {
        return landmarks[index];
    }
}