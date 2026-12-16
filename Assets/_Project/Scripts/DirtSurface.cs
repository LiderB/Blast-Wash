using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class DirtSurface : MonoBehaviour
{
    static readonly int MaskID = Shader.PropertyToID("_Mask");
    [SerializeField] Vector2Int resolution = new Vector2Int(512,512);
    RenderTexture renderTexture;
    Renderer targetRenderer;
    Material mat;
    private void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        mat = targetRenderer.material;
        renderTexture = new RenderTexture(resolution.x, resolution.y, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
        Graphics.Blit(Texture2D.whiteTexture, renderTexture);
        mat.SetTexture(MaskID, renderTexture);
        


    }

    private void OnDestroy()
    {
        if(renderTexture != null)
        {
            renderTexture.Release();
            Destroy(renderTexture);
        }
        if(mat != null)
        {
            Destroy(mat);
        }
        
    }
}
