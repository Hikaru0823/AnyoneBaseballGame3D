using DG.Tweening;
using KanKikuchi.AudioManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    [SerializeField] private DataScriptable _data;
    [SerializeField] private Camera _camera;

    private Dictionary<DataScriptable.Mode, Vector3> _waitingPosDic = new Dictionary<DataScriptable.Mode, Vector3>()
    {
        { DataScriptable.Mode.Normal, new Vector3(-41.5f, 96, 0.2f) },
        { DataScriptable.Mode.Universal, new Vector3(-10, 60, 0.2f) },
        { DataScriptable.Mode.BarrierFree, new Vector3(-10, 60, 0.2f) },
        { DataScriptable.Mode.Evaluation, new Vector3(-37, 45, 0.2f) },
        { DataScriptable.Mode.TwoPlayer,  new Vector3(-41.5f, 96, 0.2f) },
        { DataScriptable.Mode.Network, new Vector3(-41.5f, 96, 0.2f)}
    };

    private Dictionary<DataScriptable.Mode, Quaternion> _waitingRotDic = new Dictionary<DataScriptable.Mode, Quaternion>()
    {
        { DataScriptable.Mode.Normal, Quaternion.Euler(new Vector3(59f, 90, 0)) },
        { DataScriptable.Mode.Universal, Quaternion.Euler(new Vector3(90, 90, 0)) },
        { DataScriptable.Mode.BarrierFree, Quaternion.Euler(new Vector3(90, 90, 0)) },
        { DataScriptable.Mode.Evaluation, Quaternion.Euler(new Vector3(36, 90, 0)) },
        { DataScriptable.Mode.TwoPlayer,  Quaternion.Euler(new Vector3(59f, 90, 0)) },
        { DataScriptable.Mode.Network, Quaternion.Euler(new Vector3(59f, 90, 0))}
    };

    private Vector3 initWaitingPos;
    private Quaternion initWaitingRot;
    float waitingField = 40f;

    Vector3 hittedCameraPos = new Vector3(0, 300f, 0.2f);
    Vector3 hittedCameraRot = new Vector3(72, 90, 0.2f);
    Vector3 leftAudiencePointPos = new Vector3(215, 65f, 120f);
    Vector3 leftAudiencePointRot = new Vector3(30, -132, 0);
    Vector3 rightAudiencePointPos = new Vector3(215, 65f, -120f);
    Vector3 rightAudiencePointRot = new Vector3(30, -47, 0);
    float hittedField = 50;

    private bool _isCameraTrace = false;
    private Transform _ballTransform;

    private void LateUpdate()
    {
        if (_isCameraTrace)
            transform.LookAt(_ballTransform);
    }

    public IEnumerator StartAnimation(DataScriptable.Mode mode)
    {
        _camera.fieldOfView = waitingField;
        _camera.transform.position = hittedCameraPos;
        transform.rotation = Quaternion.Euler(hittedCameraRot);

        yield return new WaitForSeconds(1);

        SEManager.Instance.Play(SEPath.OGI_PLAYBALL);

        if(mode == DataScriptable.Mode.Network)
        {
            switch (_data.netMode) 
            {
                case DataScriptable.NetMode.Normal:
                    yield return AnimateObj(Tween.GetEasingFunction(Tween.EaseType.linear), 1, hittedCameraPos, _waitingPosDic[DataScriptable.Mode.Normal], hittedCameraRot, _waitingRotDic[DataScriptable.Mode.Normal].eulerAngles);
                    break;
                case DataScriptable.NetMode.BarrierFree:
                    yield return AnimateObj(Tween.GetEasingFunction(Tween.EaseType.linear), 1, hittedCameraPos, _waitingPosDic[DataScriptable.Mode.BarrierFree], hittedCameraRot, _waitingRotDic[DataScriptable.Mode.BarrierFree].eulerAngles);
                    break;
            }
        }
        else
            yield return AnimateObj(Tween.GetEasingFunction(Tween.EaseType.linear), 1, hittedCameraPos, _waitingPosDic[mode], hittedCameraRot, _waitingRotDic[mode].eulerAngles);
    }

    public void MoveToWaitingPos(DataScriptable.Mode mode)
    {
        if (mode == DataScriptable.Mode.Network)
        {
            switch (_data.netMode)
            {
                case DataScriptable.NetMode.Normal:
                    transform.position = _waitingPosDic[DataScriptable.Mode.Network];
                    transform.rotation = _waitingRotDic[DataScriptable.Mode.Normal];
                    break;
                case DataScriptable.NetMode.BarrierFree:
                    transform.position = _waitingPosDic[DataScriptable.Mode.BarrierFree];
                    transform.rotation = _waitingRotDic[DataScriptable.Mode.BarrierFree];
                    break;
            }
        }
        else
        {
            transform.position = _waitingPosDic[mode];
            transform.rotation = _waitingRotDic[mode];
        }
        _camera.fieldOfView = waitingField;
        _isCameraTrace = false;
    }

    public void CameraAnimation(DataScriptable.Mode mode)
    {
        System.Random r = new System.Random();
        var index = (int)r.Next(0, 6);

        if (mode == DataScriptable.Mode.Network)
            _ballTransform = FindObjectOfType<NBall>().transform;
        else
            _ballTransform = FindObjectOfType<Ball>().transform;

        if (index == 0)
        {
            transform.position = leftAudiencePointPos;
            transform.rotation = Quaternion.Euler(leftAudiencePointRot);

            _camera.fieldOfView = hittedField;
            _isCameraTrace = true;
        }
        else if (index == 1)
        {
            transform.position = rightAudiencePointPos;
            transform.rotation = Quaternion.Euler(rightAudiencePointRot);

            _camera.fieldOfView = hittedField;
            _isCameraTrace = true;
        }
        else
        {
            if (mode == DataScriptable.Mode.Network)
            {
                switch (_data.netMode)
                {
                    case DataScriptable.NetMode.Normal:
                        StartCoroutine(AnimateObj(Tween.GetEasingFunction(Tween.EaseType.linear), 0.5f, _waitingPosDic[DataScriptable.Mode.Normal], hittedCameraPos, _waitingRotDic[DataScriptable.Mode.Normal].eulerAngles, hittedCameraRot));
                        break;
                    case DataScriptable.NetMode.BarrierFree:
                        StartCoroutine(AnimateObj(Tween.GetEasingFunction(Tween.EaseType.linear), 0.5f, _waitingPosDic[DataScriptable.Mode.BarrierFree], hittedCameraPos, _waitingRotDic[DataScriptable.Mode.BarrierFree].eulerAngles, hittedCameraRot));
                        break;
                }
            }
            else
            {
                StartCoroutine(AnimateObj(Tween.GetEasingFunction(Tween.EaseType.linear), 0.5f, _waitingPosDic[mode], hittedCameraPos, _waitingRotDic[mode].eulerAngles, hittedCameraRot));
            }
        }
    }

    public IEnumerator AnimateObj(Tween.EasingFunction func, float easeTime, Vector3 from_position, Vector3 to_position, Vector3 from_rot, Vector3 to_rot, Vector3 from_scale = new Vector3(), Vector3 to_scale = new Vector3(), bool immediately = false)
    {
        for (float f = immediately ? 1 : 0; immediately || Forward(ref f, Time.deltaTime / easeTime);)
        {
            if (from_position != to_position)
            {
                float x = func(from_position.x, to_position.x, f);
                float y = func(from_position.y, to_position.y, f);
                float z = func(from_position.z, to_position.z, f);
                transform.position = new Vector3(x, y, z);
            }

            if (from_scale != to_scale)
            {
                float sx = func(from_scale.x, to_scale.x, f);
                float sy = func(from_scale.y, to_scale.y, f);
                float sz = func(from_scale.z, to_scale.z, f);
                ((RectTransform)transform).localScale = new Vector3(sx, sy, sz);
            }

            if (from_rot != to_rot)
            {
                float rx = func(from_rot.x, to_rot.x, f);
                float ry = func(from_rot.y, to_rot.y, f);
                float rz = func(from_rot.z, to_rot.z, f);
                transform.rotation = Quaternion.Euler(new Vector3(rx, ry, rz));
            }

            if (!immediately)
                yield return new WaitForEndOfFrame();
            immediately = false;
        }
    }

    public bool Forward(ref float f, float step)
    {
        if (f < 0)
        {
            f = 0;
            return true;
        }

        if (f == 1)
            return false;

        f = f + step;
        if (f >= 1)
            f = 1;
        return true;
    }

    public bool Backwards(ref float f, float step)
    {
        if (f > 1)
        {
            f = 1;
            return true;
        }

        if (f == 0)
            return false;

        f = f - step;
        if (f <= 0)
            f = 0;
        return true;
    }
}
