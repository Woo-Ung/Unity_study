using UnityEngine;

public class EnemyTint : MonoBehaviour
{
    [SerializeField] private Color _tint = Color.red;

    private Renderer _renderer;

    private void Awake()
    {
        CacheRenderer();
    }

    private void Start()
    {
        ApplyTint();
    }

    private void CacheRenderer()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void ApplyTint()
    {
        _renderer.material.color = _tint;

        //MaterialPropertyBlock block = new MaterialPropertyBlock();
        //block.SetColor("_BaseColor", _tint);
        //_renderer.SetPropertyBlock(block);
    }
}
