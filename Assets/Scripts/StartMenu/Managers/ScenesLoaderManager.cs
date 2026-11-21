using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesLoaderManager : MonoBehaviour
{
    public void LoadScene(string sceneName, bool mode=false) //true - LoadSceneMode.Additive, false - LoadSceneMode.Single
    {
        if(mode)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
            return;
        }

        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        return;
    } 

    public void UploadScene(string sceneName) //true - LoadSceneMode.Additive, false - LoadSceneMode.Single
    {
        if(SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            SceneManager.UnloadSceneAsync(sceneName);
        }
    }
}
