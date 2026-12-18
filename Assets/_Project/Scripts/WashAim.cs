using UnityEngine;

[DefaultExecutionOrder(-1)]
public class WashAim : MonoBehaviour
{
    Camera mainCam;
    public bool IsTargetHit { get; private set; }
    public RaycastHit HitInfo { get; private set; }
    public DirtSurface TargetDirtSurface { get; private set; }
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
        TargetDirtSurface = default;

        if (!PointerInput.IsDown) { return; }
        Ray ray = mainCam.ScreenPointToRay(PointerInput.PointerPosition);
        bool hit = Physics.Raycast(ray, out RaycastHit hitInfo, mainCam.farClipPlane);
        if (!hit) { return; }
        bool hasDirtSurface = hitInfo.collider.TryGetComponent<DirtSurface>(out DirtSurface dirtSurface);
        if (!hasDirtSurface) { return; }

        TargetDirtSurface = dirtSurface;
        IsTargetHit = true;
        HitInfo = hitInfo;
        
        
    }
} 
