using UnityEngine;

[DefaultExecutionOrder(-1)]
public class WashAim : MonoBehaviour
{
    Camera mainCam;
    public bool IsTargetHit { get; private set; }
    public RaycastHit HitInfo { get; private set; }
    public DirtSurface TargetDirtSurface { get; private set; }
    public Ray AimRay { get; private set; }
    private void Start()
    {
        // Probably wont change the cam. If changed, this will not work
        mainCam = Camera.main;
    }
    // Update is called once per frame
    void Update()
    {
        TakeAim();
    }

    

    private void TakeAim()
    {
        IsTargetHit = false;
        HitInfo = default;
        TargetDirtSurface = null;

        AimRay = mainCam.ScreenPointToRay(PointerInput.PointerPosition);
        if (!PointerInput.IsDown) { return; }

        bool hit = Physics.Raycast(AimRay, out RaycastHit hitInfo, mainCam.farClipPlane);
        if (!hit) { return; }
        bool hasDirtSurface = hitInfo.collider.TryGetComponent(out DirtSurface dirtSurface);
        if (!hasDirtSurface) { return; }

        TargetDirtSurface = dirtSurface;
        IsTargetHit = true;
        HitInfo = hitInfo;
    }
} 
