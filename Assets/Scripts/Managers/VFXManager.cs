using UnityEngine;

public class VFXManager : MonoBehaviour
{
    [Header("Particle Prefabs")]
    [SerializeField] private ParticleSystem lineClearParticles;
    [SerializeField] private ParticleSystem pieceLockParticles;
    [SerializeField] private ParticleSystem hardDropParticles;

    [Header("Camera Effects")]
    [SerializeField] private CameraEffects cameraEffects;

    [Header("Settings")]
    [SerializeField] private Grid grid;

    /// <summary>
    /// Spawna partículas ao eliminar linha
    /// </summary>
    public void PlayLineClearEffect(int lineY)
    {
        if (lineClearParticles == null || grid == null) return;

        Vector3 position = grid.GridToWorldPosition(grid.Width / 2, lineY);

        ParticleSystem particles = Instantiate(lineClearParticles, position, Quaternion.identity);

        var shape = particles.shape;
        shape.scale = new Vector3(grid.Width, 0.5f, 0.5f);

        particles.Play();
    }

    /// <summary>
    /// Spawna partículas ao fixar peça
    /// </summary>
    public void PlayPieceLockEffect(Vector3 position, Color pieceColor)
    {
        if (pieceLockParticles == null) return;

        ParticleSystem particles = Instantiate(pieceLockParticles, position, Quaternion.identity);

        var main = particles.main;
        main.startColor = pieceColor;

        particles.Play();
    }

    /// <summary>
    /// Spawna partículas no hard drop
    /// </summary>
    public void PlayHardDropEffect(Vector3 position)
    {
        if (hardDropParticles == null) return;

        ParticleSystem particles = Instantiate(hardDropParticles, position, Quaternion.identity);

        particles.transform.rotation = Quaternion.Euler(-90, 0, 0);

        particles.Play();
    }

    /// <summary>
    /// Efeito de múltiplas linhas
    /// </summary>
    public void PlayMultiLineClearEffect(int[] lines)
    {
        foreach (int line in lines) 
            PlayLineClearEffect(line);

        if (lines.Length == 4)
            PlayTetrisEffect();
    }

    /// <summary>
    /// Efeito especial para Tetris (4 linhas)
    /// </summary>
    private void PlayTetrisEffect()
    {
        if (cameraEffects != null)
        {
            cameraEffects.FlashWhite(0.3f, 0.15f);
            cameraEffects.Shake(0.15f, 0.25f);
        }
    }
}
