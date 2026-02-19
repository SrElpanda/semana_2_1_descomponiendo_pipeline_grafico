using UnityEngine;

public class ProjectionDemo : MonoBehaviour
{
    public Camera camPerspective;
    public Camera camOrtho;

    [Header("Perspective")]
    [Range(10,120)] public float fov = 60f;

    //[Header("Clipping")]
    [Range(0.01f,5f)] public float near = 0.3f;
    [Range(5f,200f)] public float far = 100f;

    [Header("Orthographic")]
    [Range(1f,20f)] public float orthoSize = 5f;

    void Start()
    {
        camPerspective.rect = new Rect(0, 0, 0.5f, 1);
        camOrtho.rect = new Rect(0.5f, 0, 0.5f, 1);
    }
    void Update()
    {
        // Perspective camera
        camPerspective.orthographic = false;
        camPerspective.fieldOfView = fov;
        camPerspective.nearClipPlane = near;
        camPerspective.farClipPlane = far;

        // Orthographic camera
        camOrtho.orthographic = true;
        camOrtho.orthographicSize = orthoSize;
        camOrtho.nearClipPlane = near;
        camOrtho.farClipPlane = far;
    }
}
