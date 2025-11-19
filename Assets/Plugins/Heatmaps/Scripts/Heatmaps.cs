using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HeatmapModule;
using System.Threading.Tasks;

public class Heatmaps : MonoBehaviour
{
    [SerializeField] private Image heatmapImage = default;
    [SerializeField] private Image lineImage = default;
    [SerializeField] private Image gazeplotImage = default;
    [SerializeField] private Toggle heatmapToggle = default;
    [SerializeField] private Toggle lineToggle = default;
    [SerializeField] private Toggle gazeplotToggle = default;
    [SerializeField] private AudioClip[] audioClips = default;
    [SerializeField] private GameObject heatmapsPanel = default;

    [Range(1f, 20f)]
    public float insensitivity = 10f;

    private AudioSource audioSource = default;
    private readonly Heatmap heatmap = new();

    public int heatmapRadius = 50;
    public int gazeplotRadius = 30;

    // Start is called before the first frame update
    void Start()
    {
        this.audioSource = this.GetComponent<AudioSource>();
        this.Init();
    }

    public void Init()
    {
        this.heatmapImage.gameObject.SetActive(false);
        this.lineImage.gameObject.SetActive(false);
        this.gazeplotImage.gameObject.SetActive(false);
        this.heatmapsPanel.gameObject.SetActive(false);
    }

    public async Task SetHeatmaps(List<Vector2> coords, int[] resolutions, bool isHeatmapVisible, bool isLineVisible, bool isGazeplotVisible)
    {
        await Task.Run(() => {

            int[,] intCoords = this.CoordConverter(coords);
            byte[] heatmapBytes = this.heatmap.MakeHeatmap(intCoords, resolutions, this.heatmapRadius, this.insensitivity);
            byte[] lineBytes = this.heatmap.MakeLine(intCoords, resolutions);
            byte[] gazeplotBytes = this.heatmap.MakeGazeplot(intCoords, resolutions, this.gazeplotRadius);

            UnityMainThreadDispatcher.Enqueue(() =>
            {
                Sprite heatmapSprite = ImageConverter.CreateSpriteFromBytes(heatmapBytes);
                Sprite lineSprite = ImageConverter.CreateSpriteFromBytes(lineBytes);
                Sprite gazeplotSprite = ImageConverter.CreateSpriteFromBytes(gazeplotBytes);

                this.heatmapImage.sprite = heatmapSprite;
                this.heatmapImage.gameObject.SetActive(isHeatmapVisible);
                this.heatmapToggle.isOn = isHeatmapVisible;

                this.lineImage.sprite = lineSprite;
                this.lineImage.gameObject.SetActive(isLineVisible);
                this.lineToggle.isOn = isLineVisible;

                this.gazeplotImage.sprite = gazeplotSprite;
                this.gazeplotImage.gameObject.SetActive(isGazeplotVisible);
                this.gazeplotToggle.isOn = isGazeplotVisible;

                this.heatmapsPanel.gameObject.SetActive(true);
            });
        });
    }

    private int[,] CoordConverter(List<Vector2> coords)
    {
        Vector2[] _coords = coords.ToArray();
        int[,] intCoords = new int[_coords.Length, 2];

        for (int i = 0; i < _coords.Length; i++)
        {
            int[] vectors = { (int)_coords[i].x, (int)_coords[i].y };

            for (int j = 0; j < 2; j++)
                intCoords[i, j] = vectors[j];
        }

        return intCoords;
    }

    public void OnToggleValueChanged(Toggle toggle)
    {
        if (toggle.isOn)
            this.audioSource.PlayOneShot(this.audioClips[1]);
        else
            this.audioSource.PlayOneShot(this.audioClips[0]);

        switch (toggle.name)
        {
            case "HeatmapToggle":

                this.heatmapImage.gameObject.SetActive(toggle.isOn);
                break;

            case "LineToggle":

                this.lineImage.gameObject.SetActive(toggle.isOn);
                break;

            case "GazeplotToggle":

                this.gazeplotImage.gameObject.SetActive(toggle.isOn);
                break;

            default:
                break;
        }
    }
}
