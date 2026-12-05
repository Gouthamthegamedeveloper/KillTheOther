using UnityEngine;

public class Stage1Smoke : MonoBehaviour
{
    private string _info;
    private GUIStyle _style;

    private void Start()
    {
        string backend;
#if ENABLE_IL2CPP
        backend = "IL2CPP";
#else
        backend = "Mono";
#endif

        _info =
            "Unity: " + Application.unityVersion + "\n" +
            "Platform: " + Application.platform + "\n" +
            "Scripting backend: " + backend + "\n" +
            "Device: " + SystemInfo.deviceModel + "\n" +
            "Screen: " + Screen.width + "x" + Screen.height + "\n" +
            "Orientation: " + Screen.orientation + "\n" +
            "Internet: " + Application.internetReachability;
    }

    private void OnGUI()
    {
        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label);
            _style.fontSize = Mathf.RoundToInt(Screen.height * 0.05f);
            _style.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(40, 40, Screen.width - 80, Screen.height - 80), _info, _style);
    }
}