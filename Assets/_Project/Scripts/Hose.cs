using UnityEngine;

public class Hose : MonoBehaviour
{
    [SerializeField] float radius = 0.05f;
    [SerializeField] float strengthPS = 2f;
    [SerializeField] WashAim washAim;

    private void Update()
    {
        TryWash();
    }

    private void TryWash()
    {
        if(!washAim.IsTargetHit) { return; }


        Vector2 collisionUV = washAim.HitInfo.textureCoord;
        float strengthAmount = strengthPS * Time.deltaTime;

        washAim.TargetDirtSurface.Wash(collisionUV, radius, strengthAmount);
    }
}
