using System.Collections.Generic;
using UnityEngine;

public class Hose : MonoBehaviour
{
    struct WashCommand
    {
        public float executeAt;
        public DirtSurface surface;
        public Vector2 startUV;
        public Vector2 endUV;
        public float strength;
    }

    [SerializeField] float radiusMeters = 0.15f;
    [SerializeField] float strengthPS = 2f;
    [SerializeField] float strengthPerMeter = 10f;
    [SerializeField] float waterUsePerSecond = 1f;
    [Range(0.01f, 1f)]
    [SerializeField]
    float brushSoftness = 0.5f;
    [Tooltip("Seconds for the water to travel from the nozzle to the target.")]
    [SerializeField] float washDelay = 0.15f;
    [SerializeField] WashAim washAim;
    [SerializeField] WaterTank waterTank;

    readonly Queue<WashCommand> washQueue = new Queue<WashCommand>();

    Vector2 previousUV;
    Vector3 previousPoint;
    DirtSurface previousSurface;
    bool didPreviousHit;
    public bool IsSpraying => enabled && PointerInput.IsDown && !waterTank.IsEmpty;
    

    private void Update()
    {
        if (IsSpraying)
        {
            waterTank.UseWater(waterUsePerSecond * Time.deltaTime);
            RecordWash();
        }
        else
        {
            didPreviousHit = false;
        }

        ExecuteDueWashes();
    }

    private void OnDisable()
    {
        washQueue.Clear();
        didPreviousHit = false;
    }

    private void RecordWash()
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

        washQueue.Enqueue(new WashCommand
        {
            executeAt = Time.time + washDelay,
            surface = surface,
            startUV = canConnect ? previousUV : currentUV,
            endUV = currentUV,
            strength = strengthPS * Time.deltaTime
        });

        didPreviousHit = true;
        previousSurface = surface;
        previousUV = currentUV;
        previousPoint = currentPoint;
    }

    private void ExecuteDueWashes()
    {
        while (washQueue.Count > 0 && washQueue.Peek().executeAt <= Time.time)
        {
            WashCommand command = washQueue.Dequeue();
            if (command.surface == null) { continue; }
            command.surface.Wash(command.startUV, command.endUV, radiusMeters, command.strength, brushSoftness, strengthPerMeter);
        }
    }
}