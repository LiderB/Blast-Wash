using UnityEngine;

public class AimMarker : MonoBehaviour
{
    [SerializeField] WashAim washAim;
    [SerializeField] GameObject markerSphere;
    MeshRenderer markerRenderer;


    private void Start()
    {
        markerRenderer = markerSphere.GetComponent<MeshRenderer>();
    }

    private void Update()
    {

        if (!washAim.IsTargetHit)
        {
            markerRenderer.enabled = false;
            return;
        }
        markerRenderer.enabled = true;
        markerSphere.transform.position = washAim.HitInfo.point;
        
    }


}
