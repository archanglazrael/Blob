using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines;

public class CameraTransition : MonoBehaviour
{
    public SplineContainer DollySpline;
    private CinemachineCamera Cam;

    private void Awake()
    {
        Cam = GetComponent<CinemachineCamera>();
    }

    private void Update()
    {
        Vector3 knot = DollySpline.Spline[^1].Position;

        if (Vector3.Distance(transform.position, knot) < 0.1f)
        {
            Cam.Priority = 9;
        }
    }
}
