using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DemoDirector : MonoBehaviour
{
    [SerializeField] private Heatmaps heatmaps = default;

    private bool isLoggerEnable = false;
    private readonly List<Vector2> coords = new();

    // Start is called before the first frame update
    void Start()
    {
        this.StartLogger();
    }

    // Update is called once per frame
    void Update()
    {
        if (this.isLoggerEnable)
        {
            Pointer pointer = Pointer.current;

            if (pointer != null)
            {
                Vector2 position = pointer.position.ReadValue();
                this.coords.Add(position);
            }
        }
    }

    private void StartLogger()
    {
        this.isLoggerEnable = true;
    }

    private void EndLogger()
    {
        this.isLoggerEnable = false;
        this.ShowHeatmaps();
        this.coords.Clear();
    }

    public void OnButtonClicked(Button button)
    {
        if (button.name == "StopButton")
        {
            this.EndLogger();
        }
    }

    private void ShowHeatmaps()
    {
        if (this.coords.Count != 0)
        {
            List<Vector2> _coords = new(this.coords);
            _ = this.heatmaps.SetHeatmaps(_coords, new int[] { Screen.width, Screen.height }, true, true, false);
        }
    }
}
