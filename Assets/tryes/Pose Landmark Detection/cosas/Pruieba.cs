using UnityEngine;

public class Pruieba : MonoBehaviour
{
    public Transform leftUpperArm;

    void Update()
    {
        // Código temporal para probar que no da errores
        if (leftUpperArm != null)
        {
            leftUpperArm.Rotate(Vector3.up * 20f * Time.deltaTime);
        }
    }
}
