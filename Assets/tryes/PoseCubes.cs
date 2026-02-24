using System.Collections.Generic;
using UnityEngine;
using Mediapipe.Tasks.Vision.PoseLandmarker;

public class PoseCubes : MonoBehaviour
{
    [Header("Visual Settings")]
    public GameObject cubePrefab;
    public float scaleMultiplier = 5f;
    public float depthOffset = 2.5f;
    public Vector3 rotationEuler = Vector3.zero;

    private List<GameObject> cubes = new List<GameObject>();
    private List<Vector3> currentLandmarkPositions = new List<Vector3>();
    private Camera mainCamera;

    void Awake()
    {
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("No MainCamera encontrada.");
            return;
        }

        for (int i = 0; i < 33; i++)
        {
            GameObject cube = Instantiate(cubePrefab, Vector3.zero, Quaternion.identity);
            cube.transform.SetParent(transform);
            cubes.Add(cube);

            currentLandmarkPositions.Add(Vector3.zero);
        }
    }

    public void UpdatePose(PoseLandmarkerResult result)
    {
        if (result.poseLandmarks == null || result.poseLandmarks.Count == 0)
            return;

        var landmarks = result.poseLandmarks[0];

        for (int i = 0; i < landmarks.landmarks.Count && i < cubes.Count; i++)
        {
            var lm = landmarks.landmarks[i];

            float x = lm.x * Screen.width;
            float y = (1f - lm.y) * Screen.height;
            float z = depthOffset + lm.z * scaleMultiplier;

            Vector3 screenPoint = new Vector3(x, y, z);
            Vector3 worldPoint = mainCamera.ScreenToWorldPoint(screenPoint);

            cubes[i].transform.position = worldPoint;
            currentLandmarkPositions[i] = worldPoint;
        }

        transform.rotation = Quaternion.Euler(rotationEuler);
    }

    // 🔥 ESTE ES EL MÉTODO QUE TE FALTABA
    public List<Vector3> GetLandmarks()
    {
        return currentLandmarkPositions;
    }
}