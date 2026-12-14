using System;
using CustomPhysics2D;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CustomColider2D))]
public sealed class Pocket : MonoBehaviour
{
    public event Action<Ball> OnBallPocketed;
    
    private CustomColider2D collider;
    
    private void Awake()
    {
        collider = GetComponent<CustomColider2D>();
    }

    private void Start()
    {
        OnBallPocketed += GameManager.Instance.HandleBallPocketed;
    }

    private void OnEnable()
    {
        collider.OnTriggerEnter += HandleTriggerEnter;
    }
    
    private void OnDisable()
    {
        collider.OnTriggerEnter -= HandleTriggerEnter;
    }
    
    private void HandleTriggerEnter(CustomColider2D other)
    {
        if (other.TryGetComponent(out Ball ball) && !ball.IsPocketed)
        {
            ball.Pocket();
            OnBallPocketed?.Invoke(ball);
        }
    }
}