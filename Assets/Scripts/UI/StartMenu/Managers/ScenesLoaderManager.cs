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
                yield return StartCoroutine(Load(sceneName, mode));
            }
        }
        else
        {
            if(!isLoad) 
            {
                yield return StartCoroutine(Load(sceneName, mode));
            }
        }

        yield return null;
    } 

    public IEnumerator UploadScene(string sceneName)
    {
        if(SceneManager.GetSceneByName(sceneName).isLoaded && !isLoad)
        {
            yield return StartCoroutine(Upload(sceneName));
        }

        yield return null;
    }

    private IEnumerator Load(string sceneName, bool mode)
    {
        isLoad = true;
        AsyncOperation load;

        if(mode)
        {
            load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }
        else
        {
            load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        }

        if(!load.isDone)
        {
            yield return null;
        }

        Debug.Log("Done");

        isLoad = false;
    }

    private IEnumerator Upload(string sceneName)
    {
        isLoad = true;
        AsyncOperation upload = SceneManager.UnloadSceneAsync(sceneName);

        if(!upload.isDone)
        {
            yield return null;
        }

        isLoad = false;
    }
}
