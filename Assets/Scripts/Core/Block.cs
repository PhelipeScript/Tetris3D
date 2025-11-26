using UnityEngine;

public class Block : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private MeshRenderer meshRenderer;

    private Material blockMaterial;

    private void Awake()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
    }
    /// <summary>
    /// Define a cor/material do bloco
    /// </summary>
    public void SetMaterial(Material material)
    {
        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();

        blockMaterial = new Material(material);
        meshRenderer.material = blockMaterial;
    }

    /// <summary>
    /// Define transparência (para ghost piece)
    /// </summary>
    public void SetTransparency(float alpha)
    {
        if (blockMaterial == null) return;

        Color color = blockMaterial.color;
        color.a = alpha;
        blockMaterial.color = color;

        if (alpha < 1f)
        {
            blockMaterial.SetFloat("_Surface", 1); // Transparent
            blockMaterial.SetFloat("_Blend", 0); // Alpha
            blockMaterial.renderQueue = 3000;
        }
    }
}
