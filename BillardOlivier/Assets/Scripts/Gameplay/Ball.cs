using System;
using CustomPhysics2D;
using UnityEngine;

public enum BallType
{
    White,
    Red,
    Yellow,
    Black
}

[DisallowMultipleComponent]
[RequireComponent(typeof(CustomRigidbody2D), typeof(CustomColider2D))]
public sealed class Ball : MonoBehaviour
{
    public BallType Type => ballType;
    public bool IsPocketed { get; private set; }
    public bool IsMoving => !IsPocketed && rb.IsMoving;
    
    private CustomRigidbody2D rb;
    private Renderer renderer;
    private BallType ballType;
    
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static MaterialPropertyBlock propertyBlock;
    
    private void Awake()
    {
        rb = GetComponent<CustomRigidbody2D>();
        renderer = GetComponentInChildren<Renderer>();
    }

    public void InitBall(BallType ballType, Vector3 ballStartPos)
    {
        this.ballType = ballType;
        ReplaceAt(ballStartPos);
        ApplyColor();
    }
    
    /// <summary>Impulsion projetée sur le plan de la simulation par le moteur</summary>
    public void Shoot(Vector3 direction, float speed)
    {
        if (IsPocketed || direction.sqrMagnitude < 0.0001f)
            return;
        
        rb.SetVelocity(direction.normalized * speed);
    }
    
    /// <summary>Empoche la bille et la desactive (ce qui la désenregistre de la simulation physique)</summary>
    public void Pocket()
    {
        if (IsPocketed)
            return;

        IsPocketed = true;
        rb.SetVelocity(Vector3.zero);
        gameObject.SetActive(false);
    }

    public void ReplaceAt(Vector3 position)
    {
        rb.Teleport(position);
        IsPocketed = false;
        gameObject.SetActive(true);
    }
    
    private void ApplyColor()
    {
        if (renderer == null) return;
        
        propertyBlock ??= new MaterialPropertyBlock();
        
        Color targetColor = ballType switch
        {
            BallType.White  => Color.white,
            BallType.Red    => Color.red,
            BallType.Yellow => Color.yellow,
            BallType.Black  => Color.black
        };

        renderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor(BaseColorId, targetColor);
        renderer.SetPropertyBlock(propertyBlock);
    }
}
