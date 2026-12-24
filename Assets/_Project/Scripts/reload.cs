using UnityEngine;
using UnityEngine.SceneManagement;

public class reload : MonoBehaviour
{
    void Start()
    {
        SceneManager.LoadSceneAsync(1);
    }
}