using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;



    void Awake()
    {
        instance ??= this;
        DontDestroyOnLoad(this);
    }

    // void Start()
    // {
    //     LoadScene("Loader");
    // }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }


}