using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System;
using UnityEngine.Profiling;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using System.Text.RegularExpressions;
using Unity.VisualScripting;

public class AppInfoManager : MonoBehaviour
    {
        [SerializeField] private DataScriptable _data;
        [SerializeField] private SaveDirector _saveDirector;
        [SerializeField] private Image _backPanel;
        [SerializeField] private Panel _rankingPanel;
        [SerializeField] private Panel _confirmRegistPanel;
        [SerializeField] private Panel _confirmVibrationPanel;
        [SerializeField] private Panel _dataSuccessPanel;
        [SerializeField] private Panel _datafaildPanel;
        [SerializeField] private int _showRankingCount = 20;
        [SerializeField] private GameObject _rankingElementPrefab;
        [SerializeField] private GameObject _myRanking;
        [SerializeField] private GameObject _preMyRanking; //è„èëÇ´ÇµÇƒÇÊÇ¢Ç©ÇÃéQçlóp
        [SerializeField] private Transform _rankingContent;
        [SerializeField] private String _customHeader = "mishimakazuya";

        [Header("Parameter")]

        public string logStampURL = "http://192.168.7.15/EyeMoT/BaseBallBoard/index.php";
        public string getRankingPHP = "http://192.168.7.15/EyeMoT/BaseBallBoard/GetRanking.php";
        public string registToRankingPHP = "http://192.168.7.15/EyeMoT/BaseBallBoard/RegisterToRanking.php";
        public string registDataPHP = "http://192.168.7.15/EyeMoT/BaseBallBoard/RegisterData.php";

        private string _normalScore;
        private string _evaluationScore;
        private string _startTime;
        private string _buttonClickTime;
        private string _buttonClickOutTime;

        async void Start()
        {
            if(_data.id == "")
            {
                _data.id = Guid.NewGuid().ToString();
                await RegistPalyerData();
                _saveDirector.Save();
            }
        }

        public async Task RegistPalyerData()
        {
            var mergedDic = new Dictionary<string, string>(CollectAppInfo());

            WWWForm wwwForm = new WWWForm();
            foreach (var post in mergedDic)
                wwwForm.AddField(post.Key, post.Value);
            using UnityWebRequest www = UnityWebRequest.Post(logStampURL, wwwForm);

            var operation = www.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("ê⁄ë±é∏îs: " + www.error);
            }
            else
            {
                Debug.Log("ê⁄ë±äÆóπ: " + www.downloadHandler.text);
            }
        }

        public async Task ConfirmRegist(string score)
        {
            _normalScore = score;
            
            using UnityWebRequest www = UnityWebRequest.Get(getRankingPHP);

            var operation = www.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("ê⁄ë±é∏îs: " + www.error);
            }
            else
            {
                Debug.Log("ê⁄ë±äÆóπ: " + www.downloadHandler.text);
                var text = www.downloadHandler.text;
                if(text == null || text.ToSafeString() == "" || text == default)
                {   
                    await RegistToRanking(); 
                    return;
                }
                string response = www.downloadHandler.text.Substring(0, www.downloadHandler.text.Length-1);
                string[] responses = response.Split("\n");
                bool isRegisted = false;
                foreach(var data in responses)
                {
                    var datas = data.Split(", ");
                    if(datas[0] == _data.id)
                    {    
                        isRegisted = true;
                        for(int j = 0; j < datas.Length-1; j++)
                            _preMyRanking.transform.GetChild(j).GetComponent<TextMeshProUGUI>().text = datas[j+1];
                    }
                }

                if(!isRegisted)
                    await RegistToRanking();
                else
                {
                    if(!_confirmRegistPanel.isShowing)
                    {
                        _backPanel.enabled = true;    
                        _confirmRegistPanel.SetVisible(true);
                    }
                }
            }
        }

        public async void OnRegitButtonClicked()
        {
            await RegistToRanking();
        }

        public void ConfirmVibration(string score, string startTime, string buttonClickTime, string buttonClickOutTime)
        {
            _evaluationScore = score;
            _startTime = startTime;
            _buttonClickTime = buttonClickTime;
            _buttonClickOutTime = buttonClickOutTime;
            if(!_confirmVibrationPanel.isShowing)
            {
                _backPanel.enabled = true;    
                _confirmVibrationPanel.SetVisible(true);
            }
        }

        public async void OnRegistDataButtonClicked(bool isVibration)
        {
            if(_confirmVibrationPanel.isShowing)
            {
                _backPanel.enabled = false;    
                _confirmVibrationPanel.SetVisible(false);
                await RegistData(isVibration);
            }
        } 

        public async Task RegistToRanking()
        {
            if(_confirmRegistPanel.isShowing)
                _confirmRegistPanel.SetVisible(false);
            var rankingDataDic = new Dictionary<string, string>(CollectRankingInfo(_normalScore));

            WWWForm wwwForm = new WWWForm();
            foreach (var post in rankingDataDic)
                wwwForm.AddField(post.Key, post.Value);
            using UnityWebRequest www = UnityWebRequest.Post(registToRankingPHP, wwwForm);
            www.SetRequestHeader("X-CSRF-Token", _customHeader);
            var operation = www.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("ê⁄ë±é∏îs: " + www.error);
            }
            else
            {
                Debug.Log("ê⁄ë±äÆóπ: " + www.downloadHandler.text);
                await ShowRanking();
            }
        }

        public async Task RegistData(bool isViberation)
        {
            var dataDic = new Dictionary<string, string>(CollectDataInfo(_evaluationScore, isViberation, _startTime, _buttonClickTime, _buttonClickOutTime));

            WWWForm wwwForm = new WWWForm();
            foreach (var post in dataDic)
                wwwForm.AddField(post.Key, post.Value);
            using UnityWebRequest www = UnityWebRequest.Post(registDataPHP, wwwForm);
            var operation = www.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("ê⁄ë±é∏îs: " + www.error);
                if(!_datafaildPanel.isShowing)
                {
                    _backPanel.enabled = true;    
                    _datafaildPanel.SetVisible(true);
                }
            }
            else
            {
                Debug.Log("ê⁄ë±äÆóπ: " + www.downloadHandler.text);
                if(!_dataSuccessPanel.isShowing)
                {
                    _backPanel.enabled = true;    
                    _dataSuccessPanel.SetVisible(true);
                }
            }
        }

        public async Task ShowRanking()
        {
            foreach(Transform child in _rankingContent)
            {
                Destroy(child.gameObject);
            }
            using UnityWebRequest www = UnityWebRequest.Get(getRankingPHP);

            var operation = www.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();
                
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("ê⁄ë±é∏îs: " + www.error);
            }
            else
            {
                Debug.Log("ê⁄ë±äÆóπ: " + www.downloadHandler.text);
                if(!_rankingPanel.isShowing)
                    _rankingPanel.SetVisible(true);
                var text = www.downloadHandler.text;
                if(text == null || text.ToSafeString() == "" || text == default)
                    return;
                string response = www.downloadHandler.text.Substring(0, www.downloadHandler.text.Length-1);
                string[] responses = response.Split("\n");

                foreach(var data in responses)
                {
                    var datas = data.Split(", ");
                    if(datas[0] == _data.id)
                    {    
                        for(int j = 0; j < datas.Length-1; j++)
                            _myRanking.transform.GetChild(j).GetComponent<TextMeshProUGUI>().text = datas[j+1];
                    }
                }
                
                var currentCount = _showRankingCount;
                if(responses.Length-1 < _showRankingCount)
                    currentCount = responses.Length-1;

                for(int i = 0; i < currentCount; i++)
                {
                    var datas = responses[i].Split(", ");
                    var rankingElement = Instantiate(_rankingElementPrefab, _rankingContent);
                    for(int j = 0; j < datas.Length-1; j++)
                        rankingElement.transform.GetChild(j).GetComponent<TextMeshProUGUI>().text = datas[j+1];
                }
            }
        }
        private Dictionary<string, string> CollectAppInfo()
        {
            var dic = new Dictionary<string, string>
            {
                { "Date", DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") },
                { "ID", _data.id },
                { "UserName", Environment.UserName },
                { "Host", Environment.MachineName },
                { "OS", SystemInfo.operatingSystem },
            };
            return dic;
        }

        private Dictionary<string, string> CollectDataInfo(string score, bool isVibration, string startTime, string buttonClickTime, string buttonClickOutTime)
        {
            var dic = new Dictionary<string, string>
            {
                { "Name", _data.MyPlayerName },
                { "Date", DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") },
                { "Score", score },
                { "StartTime", startTime },
                { "ButtonClickTime", buttonClickTime},
                { "ButtonClickOutTime", buttonClickOutTime},
                { "IsVibration", isVibration.ToString() },
            };
            return dic;
        }

        private Dictionary<string, string> CollectRankingInfo(string score)
        {
            var dic = new Dictionary<string, string>
            {
                { "ID", _data.id },
                { "Name", _data.MyPlayerName },
                { "Score", score },
            };
            return dic;
        }

        public void OnReturnButtonClicked()
        {
            if(_rankingPanel.isShowing)
            {    
                _rankingPanel.SetVisible(false);
                _backPanel.enabled =false;
            }

            if(_confirmRegistPanel.isShowing)
            {
                _confirmRegistPanel.SetVisible(false);
                _backPanel.enabled = false;
            }

            if(_dataSuccessPanel.isShowing)
            {
                _dataSuccessPanel.SetVisible(false);
                _backPanel.enabled = false;
            }

            if(_datafaildPanel.isShowing)
            {
                _datafaildPanel.SetVisible(false);
                _backPanel.enabled = false;
            }
        }
    }

