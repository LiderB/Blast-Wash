using UnityEngine;

public class Hose : MonoBehaviour
{
    [SerializeField] float radiusMeters = 0.15f;      // CHANGED (was radius, UV units)
    [SerializeField] float strengthPS = 2f;
    [SerializeField] float strengthPerMeter = 10f;    // CHANGED (was strengthPerUV)
    [SerializeField] float waterUsePerSecond = 1f;
    [Range(0.01f, 1f)]
    [SerializeField]
    float brushSoftness = 0.5f;
    [SerializeField] WashAim washAim;
    [SerializeField] WaterTank waterTank;

    Vector2 previousUV;
    Vector3 previousPoint;
    DirtSurface previousSurface;
    bool didPreviousHit;

    public bool IsSpraying => PointerInput.IsDown && !waterTank.IsEmpty;

    private void Update()
    {
        if (!IsSpraying)
        {
            didPreviousHit = false;
            return;
        }

        waterTank.UseWater(waterUsePerSecond * Time.deltaTime);
        TryWash();
    }

    

    private void TryWash()
    {
        if (!washAim.IsTargetHit)
        {
            didPreviousHit = false;
            return;
        }

        DirtSurface surface = washAim.TargetDirtSurface;
        Vector2 currentUV = surface.GetMaskUV(washAim.HitInfo);
        Vector3 currentPoint = washAim.HitInfo.point;
        bool canConnect = didPreviousHit
            && previousSurface == surface
            && surface.IsStrokeContinuous(previousUV, previousPoint, currentUV, currentPoint);
        Vector2 startUV = canConnect ? previousUV : currentUV;

        float strengthAmount = strengthPS * Time.deltaTime;
        surface.Wash(startUV, currentUV, radiusMeters, strengthAmount, brushSoftness, strengthPerMeter);

        didPreviousHit = true;
        previousSurface = surface;
        previousUV = currentUV;
        previousPoint = currentPoint;
    }
}