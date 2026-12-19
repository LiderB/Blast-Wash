using UnityEngine;

public class HoseVFX : MonoBehaviour
{
    [SerializeField] Hose hose;
    [SerializeField] WashAim washAim;
    [SerializeField] Transform nozzle;
    [SerializeField] ParticleSystem waterStream;
    [SerializeField] float missDistance = 10f;

    private void Awake()
    {
        if (hose == null || washAim == null || nozzle == null || waterStream == null)
        {
            Debug.LogError("HoseVFX references are not assigned", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        bool isSpraying = hose.IsSpraying;

        if (isSpraying)
        {
            AimNozzle();
        }

        if (isSpraying && !waterStream.isEmitting)
        {
            waterStream.Play();
        }
        else if (!isSpraying && waterStream.isEmitting)
        {
            waterStream.Stop();
        }
    }

    private void AimNozzle()
    {
        Vector3 target = washAim.IsTargetHit
            ? washAim.HitInfo.point
            : washAim.AimRay.GetPoint(missDistance);
        nozzle.LookAt(target);
    }
}
