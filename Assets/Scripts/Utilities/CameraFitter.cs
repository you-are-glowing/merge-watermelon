using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFitter : MonoBehaviour
{
    [SerializeField] private float targetHalfWidth = 3.6f;
    [SerializeField] private float minOrthographicSize = 5.2f;

    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();
        Fit();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            targetCamera = GetComponent<Camera>();
            Fit();
        }
    }

    public void Fit()
    {
        if (targetCamera == null || !targetCamera.orthographic)
        {
            return;
        }

        float aspect = Mathf.Max(0.1f, (float)Screen.width / Screen.height);
        targetCamera.orthographicSize = Mathf.Max(minOrthographicSize, targetHalfWidth / aspect);
    }
}
