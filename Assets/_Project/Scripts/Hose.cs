using UnityEngine;

public class Hose : MonoBehaviour
{
    [SerializeField] float radius = 0.05f;
    [SerializeField] float strengthPS = 2f;
    [SerializeField] float strengthPerUV = 10f;
    [Range(0.01f, 1f)]
    [SerializeField]
    float brushSoftness = 0.5f;
    [SerializeField] WashAim washAim;

    Vector2 previousUV;
    DirtSurface previousSurface;
    bool didPreviousHit;

    private void Update()
    {
        TryWash();
    }

    private void TryWash()
    {
        if(!washAim.IsTargetHit) 
        {
            didPreviousHit = false;
            return; 
        }
        Vector2 currentUV = washAim.HitInfo.textureCoord;

        Vector2 startUV = (didPreviousHit && (previousSurface == washAim.TargetDirtSurface)) ? previousUV : currentUV;
        float strengthAmount = strengthPS * Time.deltaTime;

        washAim.TargetDirtSurface.Wash(startUV, currentUV, radius, strengthAmount, brushSoftness, strengthPerUV);

        didPreviousHit = true;
        previousSurface = washAim.TargetDirtSurface;
        previousUV = currentUV;

    }
}
