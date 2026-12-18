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
    DirtSurface previousSurface;
    bool didPreviousHit;

    private void Update()
    {
        if (waterTank.IsEmpty) { return; }

        TrySpendWater(waterUsePerSecond * Time.deltaTime);
        TryWash();
    }

    private void TrySpendWater(float amount)
    {
        if (!PointerInput.IsDown) { return; }
        waterTank.UseWater(amount);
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
        Vector2 startUV = (didPreviousHit && previousSurface == surface) ? previousUV : currentUV;

        float strengthAmount = strengthPS * Time.deltaTime;
        surface.Wash(startUV, currentUV, radiusMeters, strengthAmount, brushSoftness, strengthPerMeter); // CHANGED

        didPreviousHit = true;
        previousSurface = surface;
        previousUV = currentUV;
    }
}