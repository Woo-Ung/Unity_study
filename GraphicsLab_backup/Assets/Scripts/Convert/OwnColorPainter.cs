using UnityEngine;

public class OwnColorPainter : MonoBehaviour
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        PaintRed();
    }

    private void PaintRed()
    {
        _renderer.material.color = Color.red;

        Debug.Log("OwnColorPainter: 이 오브젝트만 바꿨습니다,");
    }

}
