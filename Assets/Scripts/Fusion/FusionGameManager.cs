using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FusionGameManager : MonoBehaviour
{
    [SerializeField] private DataScriptable _data;
    [SerializeField] private GameObject _gameManager;
    [SerializeField] private GameObject _fusionManager;
    public UnityEvent _gameNetStartEvent;

    void Awake()
    {
        if(_data.mode == DataScriptable.Mode.Network)
        {
            _fusionManager.SetActive(true);
            _fusionManager.GetComponent<FusionLobbyManager>().onGameStart = _gameNetStartEvent;
        }
        //else
        //{
        //    _gameStartEvent.Invoke();
        //}
    }
}
