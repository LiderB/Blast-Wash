using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(DirtSurface))]
public class CleanlinessTracker : MonoBehaviour
{
    DirtSurface dirtSurface;
    [SerializeField] float measureInterval = 0.25f;
    [SerializeField]
    [Range(0, 1)] float completionThreshold = 0.98f;
    [SerializeField] float debugCleanliness = 0f;
    public float Cleanliness { get; private set; }
    public event Action FullyCleaned;
    bool hasCompleted;
    bool isReadbackPending;
    WaitForSeconds measureWait;

    private void Awake()
    {
        dirtSurface = GetComponent<DirtSurface>();
        measureWait = new WaitForSeconds(measureInterval);
    }

    private void OnEnable()
    {
        StartCoroutine(MeasureLoop());

    }

    IEnumerator MeasureLoop()
    {
        while(!hasCompleted)
        {
            yield return measureWait;

            if (!isReadbackPending)
            {
                Measure();
            }

            
        }
        
    }

   

    private void Measure()
    {
        Texture currentMask = dirtSurface.PrepareMaskForReadback();
        AsyncGPUReadback.Request(currentMask, currentMask.mipmapCount - 1, RequestCallback);
        isReadbackPending = true;
    }
    void RequestCallback(AsyncGPUReadbackRequest request)
    {
        if(this == null) { return; }
        isReadbackPending = false;
        if(request.hasError)
        {
            Debug.LogError("Readback request had error.");
            return;
        }
        int dirtValue = request.GetData<byte>()[0];
        Cleanliness = 1 - (dirtValue / 255f);
        debugCleanliness = Cleanliness;
        if(Cleanliness >= completionThreshold && !hasCompleted) 
        {
            hasCompleted = true;
            FullyCleaned?.Invoke();
        }

    }

}
