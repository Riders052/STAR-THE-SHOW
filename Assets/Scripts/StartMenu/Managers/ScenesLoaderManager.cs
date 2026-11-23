using System;
using System.Collections;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesLoaderManager : MonoBehaviour
{
    private bool isLoad = false;
    public IEnumerator LoadScene(string sceneName, bool mode) //true - LoadSceneMode.Additive, false - LoadSceneMode.Single
    {
        if(mode)
        {
            if(!isLoad) 
            {
                yield return StartCoroutine(Load(sceneName));
            }
        }
        else
        {
            if(!isLoad) 
            {
                SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
            }
        }

        yield return null;
    } 

    public void UploadScene(string sceneName)
    {
        if(SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            SceneManager.UnloadSceneAsync(sceneName);
        }
    }

    private IEnumerator Load(string sceneName)
    {
        isLoad = true;
        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        if(!load.isDone)
        {
            yield return null;
        }

        isLoad = false;
    }
}
