using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetWorkSceneManager : NetworkSceneManagerDefault
{
    public void LoadScene()
    {
        Runner.LoadScene(SceneRef.FromIndex(3), LoadSceneMode.Single);
    }
}
