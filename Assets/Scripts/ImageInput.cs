using Fusion;
using Fusion.Sockets;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ImageInput : MonoBehaviour
{
    [SerializeField] private DataScriptable _data;
    [SerializeField] private Panel _selectImagePanel;
    [SerializeField] private Image _backGroundImage;
    [SerializeField] private GameObject _imageButtonPrefab;
    [SerializeField] private Transform _selectImageContent;
    [SerializeField] private RawImage _selectedImage;
    [SerializeField] private RawImage _selectedImageOnTitle;

    public void Visible()
    {
        if(!_selectImagePanel.isShowing && _data.mode == DataScriptable.Mode.Network)
        {
            var runner = FindObjectOfType<NetworkRunner>();
            if (runner.IsRunning)
            {
                var obj = PlayerRegister.GetPlayer(runner.LocalPlayer);
                if (obj.isReady)
                {
                    obj.isReady = false;
                    obj.RPC_IsReadyChanged();
                }
            }
        }
        _backGroundImage.enabled = !_selectImagePanel.isShowing;
        _selectImagePanel.SetVisible(!_selectImagePanel.isShowing); 
    }

    private void Start()
    {
        SetTexture();
        var initTexture  = _selectImageContent.transform.GetChild(_data.imageIndex).GetComponent<RawImage>().texture;
        _selectedImage.texture = initTexture;
        _selectedImageOnTitle.texture = initTexture;
        FixAspect(_selectedImage, _selectedImage.GetComponent<RectTransform>().sizeDelta);
        FixAspect(_selectedImageOnTitle, _selectedImageOnTitle.GetComponent<RectTransform>().sizeDelta);
        _data.playerImageData = ToTexture2D(initTexture).EncodeToPNG();
    }

    private void SetTexture()
    {
        List<string> filesList = new List<string>();
        List<byte[]> dataList = new List<byte[]>();

        //YOUR_RESOUSESフォルダーに接続
        string imagePath = Application.dataPath + "/../YOUR_RESOURCES/Images";

        if (!Directory.Exists(imagePath))
            Directory.CreateDirectory(imagePath);

        //フォルダー内のファイルを全取得
        string[] files = Directory.GetFiles(imagePath, "*", SearchOption.AllDirectories);
        filesList = files.ToList();
        for (int i = 0; i < filesList.Count; i++)
        {
            //ファイルをデータに変換
            var data = File.ReadAllBytes(filesList[i]);
            //データをテクスチャに変換
            var texture = new Texture2D(1, 1);
            texture.LoadImage(data);
            //テクスチャをspriteに変換
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);

            //テクスチャのボタンを生成
            var ImageButton = Instantiate(_imageButtonPrefab);
            ImageButton.transform.SetParent(_selectImageContent, false);
            ImageButton.transform.GetComponentInChildren<TextMeshProUGUI>().text = Path.GetFileNameWithoutExtension(files[i]);
            ImageButton.GetComponent<RawImage>().texture = texture;
            ImageButton.GetComponent<Button>().onClick.AddListener(() => OnClickedImageButton(ImageButton.GetComponent<Button>()));
            FixAspect(ImageButton.GetComponent<RawImage>(), ImageButton.GetComponent<RectTransform>().sizeDelta);
        }
    }

    public void OnClickedImageButton(Button button)
    {
        var texture = button.GetComponent<RawImage>().texture;
        _selectedImage.texture = texture;
        _selectedImageOnTitle.texture = texture;
        _data.imageIndex = button.transform.GetSiblingIndex();
        _data.playerImageData = ToTexture2D(texture).EncodeToPNG();
        FixAspect(_selectedImage, _selectedImage.GetComponent<RectTransform>().sizeDelta);
        FixAspect(_selectedImageOnTitle, _selectedImageOnTitle.GetComponent<RectTransform>().sizeDelta);

        if (_data.mode == DataScriptable.Mode.Network)
        {
            var runner = FindObjectOfType<NetworkRunner>();
            if (runner.IsRunning)
            {
                var plObject = PlayerRegister.GetPlayer(runner.LocalPlayer);
                var key = new ReliableKey();
                if (_data.imageIndex == 0)
                {
                    FindObjectOfType<FusionLobbyManager>().SetCommonPlayerImage(plObject.Index);
                    key = ReliableKey.FromInts(PlayerRegister.GetPlayer(runner.LocalPlayer).Index, 1, 0, 0);
                    foreach (var player in PlayerRegister.Instance.ObjectByRef)
                    {
                        if (player.Value.Ref == runner.LocalPlayer)
                            continue;
                        runner.SendReliableDataToPlayer(player.Value.Ref, key, new byte[2] { 0, 1 });
                    }
                }
                else
                {
                    FindObjectOfType<FusionLobbyManager>().SetPlayerImage(plObject.Index, _data.playerImageData);
                    key = ReliableKey.FromInts(PlayerRegister.GetPlayer(runner.LocalPlayer).Index, 0, 0, 0);
                    foreach (var player in PlayerRegister.Instance.ObjectByRef)
                    {
                        if (player.Value.Ref == runner.LocalPlayer)
                            continue;
                        runner.SendReliableDataToPlayer(player.Value.Ref, key, _data.playerImageData);
                    }
                }
            }
        }
    }

    private void FixAspect(RawImage image, Vector3 originalSize)
    {
        var textureSize = new Vector2(image.texture.width, image.texture.height);

        var heightScale = originalSize.y / textureSize.y;
        var widthScale = originalSize.x / textureSize.x;
        var rectSize = textureSize * Mathf.Min(heightScale, widthScale);

        var anchorDiff = image.rectTransform.anchorMax - image.rectTransform.anchorMin;
        var parentSize = (image.transform.parent as RectTransform).rect.size;
        var anchorSize = parentSize * anchorDiff;

        image.rectTransform.sizeDelta = rectSize - anchorSize;
    }

    private Texture2D ToTexture2D(Texture self)
    {
        var sw = self.width;
        var sh = self.height;
        var format = TextureFormat.RGBA32;
        var result = new Texture2D(sw, sh, format, false);
        var currentRT = RenderTexture.active;
        var rt = new RenderTexture(sw, sh, 32);
        Graphics.Blit(self, rt);
        RenderTexture.active = rt;
        var source = new Rect(0, 0, rt.width, rt.height);
        result.ReadPixels(source, 0, 0);
        result.Apply();
        RenderTexture.active = currentRT;
        return result;
    }

    //開いていたら閉じて、trueを返す
    private bool GateUI(Panel ui)
    {
        if (!ui.isShowing)
            return false;
        ui.SetVisible(false);
        return true;
    }
}
