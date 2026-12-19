using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class DirtSurface : MonoBehaviour
{
    static readonly int MaskID = Shader.PropertyToID("_Mask");
    static readonly int BrushStartID = Shader.PropertyToID("_BrushStart");
    static readonly int BrushEndID = Shader.PropertyToID("_BrushEnd");
    static readonly int BrushRadiusID = Shader.PropertyToID("_BrushRadius");
    static readonly int BrushStrengthID = Shader.PropertyToID("_BrushStrength");
    static readonly int BrushSoftnessID = Shader.PropertyToID("_BrushSoftness");
    static readonly int BrushDistanceStrengthID = Shader.PropertyToID("_BrushDistanceStrength");
    static readonly int DirtTilingID = Shader.PropertyToID("_DirtTiling");

    [SerializeField] Vector2Int resolution = new Vector2Int(512, 512);
    [Tooltip("How many UV units one meter covers on this surface. Quad: 1.")]
    [SerializeField] float uvPerMeter = 1f; // NEW
    const string KEYWORD_NAME = "_USEUV1";
    bool usesUV1;

    const float brushRadiusMin = 0.001f;
    const float brushSoftnessMin = 0.01f;
    const float uvPerMeterMin = 0.0001f; // NEW

    const float strokeJumpRatio = 3f;
    const float strokeJumpSlackMeters = 0.01f;

    RenderTexture current, next;
    Renderer targetRenderer;
    Material mat;
    [SerializeField] Material brushMat;

    public float AreaWeight => 1f / (SafeUVPerMeter * SafeUVPerMeter);
    float SafeUVPerMeter => Mathf.Max(uvPerMeter, uvPerMeterMin);

    private void Awake()
    {
        if (brushMat == null) { Debug.LogError("Brush Material is not assigned"); }

        current = SetupRenderTexture();
        next = SetupRenderTexture();

        targetRenderer = GetComponent<Renderer>();
        mat = targetRenderer.material;
        usesUV1 = mat.IsKeywordEnabled(KEYWORD_NAME);
        if(mat.HasProperty(DirtTilingID))
        {
            Vector4 tilingPerMeter = mat.GetVector(DirtTilingID);
            mat.SetVector(DirtTilingID, tilingPerMeter / SafeUVPerMeter);
        }

        Graphics.Blit(Texture2D.whiteTexture, current);
        mat.SetTexture(MaskID, current);
    }

    public void Wash(Vector2 brushStart, Vector2 brushEnd, float radiusMeters, float brushStrength, float brushSoftness, float strengthPerMeter) // CHANGED
    {
        if (brushMat == null) { return; }

        float safeUVPerMeter = SafeUVPerMeter;              
        float brushRadius = Mathf.Max(radiusMeters * safeUVPerMeter, brushRadiusMin);    // CHANGED
        float brushDistanceStrength = strengthPerMeter / safeUVPerMeter;                  // NEW
        brushSoftness = Mathf.Max(brushSoftness, brushSoftnessMin);

        brushMat.SetVector(BrushStartID, brushStart);
        brushMat.SetVector(BrushEndID, brushEnd);
        brushMat.SetFloat(BrushRadiusID, brushRadius);
        brushMat.SetFloat(BrushStrengthID, brushStrength);
        brushMat.SetFloat(BrushSoftnessID, brushSoftness);
        brushMat.SetFloat(BrushDistanceStrengthID, brushDistanceStrength);

        Graphics.Blit(current, next, brushMat);
        (current, next) = (next, current);
        mat.SetTexture(MaskID, current);
    }

    private void OnDestroy()
    {
        if (current != null)
        {
            current.Release();
            Destroy(current);
        }
        if (next != null)
        {
            next.Release();
            Destroy(next);
        }
        if (mat != null)
        {
            Destroy(mat);
        }
    }

    RenderTexture SetupRenderTexture()
    {
        RenderTexture texture = new RenderTexture(resolution.x, resolution.y, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
        texture.useMipMap = true;
        texture.autoGenerateMips = false;
        return texture;
    }

    public Texture PrepareMaskForReadback()
    {
        current.GenerateMips();
        return current;
    }

    public Vector2 GetMaskUV(RaycastHit hit)
    {
        return usesUV1 ? hit.textureCoord2 : hit.textureCoord;
    }

    public bool IsStrokeContinuous(Vector2 previousUV, Vector3 previousPoint, Vector2 currentUV, Vector3 currentPoint)
    {
        float worldDistance = Vector3.Distance(previousPoint, currentPoint);
        float maxUVDistance = (worldDistance * strokeJumpRatio + strokeJumpSlackMeters) * SafeUVPerMeter;
        return Vector2.Distance(previousUV, currentUV) <= maxUVDistance;
    }
}