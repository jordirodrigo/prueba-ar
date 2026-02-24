using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void CambiarEscena()
    {
        string escenaActual = SceneManager.GetActiveScene().name;

        if (escenaActual == "Pose Landmark Detection")
        {
            SceneManager.LoadScene("PoseToAvatar");
        }
        else
        {
            SceneManager.LoadScene("Pose Landmark Detection");
        }
    }
}
