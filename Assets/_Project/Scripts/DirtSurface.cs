using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class DirtSurface : MonoBehaviour
{
    static readonly int MaskID = Shader.PropertyToID("_Mask");
    static readonly int BrushUVID = Shader.PropertyToID("_BrushUV");
    static readonly int BrushRadiusID = Shader.PropertyToID("_BrushRadius");
    static readonly int BrushStrengthID = Shader.PropertyToID("_BrushStrength");
    static readonly int BrushSoftnessID = Shader.PropertyToID("_BrushSoftness");

    [SerializeField] Vector2Int resolution = new Vector2Int(512,512);
    [SerializeField]
    [Range(0.01f, 1f)] 
    float brushSoftness = 0.5f; 
    const float brushRadiusMin = 0.001f;
    RenderTexture current, next;
    Renderer targetRenderer;
    Material mat;
    [SerializeField] Material brushMat;
    
    private void Awake()
    {
        if(brushMat == null) { Debug.LogError("Brush Material is not assigned"); }

        current = new RenderTexture(resolution.x, resolution.y, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
        next = new RenderTexture(resolution.x, resolution.y, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
        targetRenderer = GetComponent<Renderer>();
        mat = targetRenderer.material;
       
        Graphics.Blit(Texture2D.whiteTexture, current);
        mat.SetTexture(MaskID, current);
        


    }

    public void Wash(Vector2 brushUV, float brushRadius, float brushStrength)
    {
        if(brushMat == null) { return; }

        brushRadius = Mathf.Max(brushRadius, brushRadiusMin);
        brushMat.SetVector(BrushUVID, brushUV);
        brushMat.SetFloat(BrushRadiusID, brushRadius);
        brushMat.SetFloat(BrushStrengthID, brushStrength);
        brushMat.SetFloat(BrushSoftnessID, brushSoftness);

        Graphics.Blit(current, next, brushMat);
        (current, next) = (next, current);
        mat.SetTexture(MaskID, current);

    }

    private void OnDestroy()
    {
        if(current != null)
        {
            current.Release();
            Destroy(current);
        }
        if(next != null)
        {
            next.Release();
            Destroy(next);
        }
        if(mat != null)
        {
            Destroy(mat);
        }
        
    }
}
