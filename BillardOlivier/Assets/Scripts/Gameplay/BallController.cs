using System;
using CustomPhysics2D;
using UnityEngine;

[RequireComponent(typeof(CustomRigidbody2D))]
public class BallController : MonoBehaviour
{
    [SerializeField] private float launchForce = 12f;
    [SerializeField] private Vector3 spawnPoint;

    private CustomRigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<CustomRigidbody2D>();
    }

    private void Start()
    {
        Launch(new Vector2(1,0));
    }

    // Lancer dans une direction 2D (sur le plan de simulation)
    public void Launch(Vector2 direction2D)
    {
        _rb.AddImpulse(direction2D.normalized * launchForce);
    }

    // Ou définir une vitesse directe dans le repère 3D de la scène
    public void ShootAlongWorldDirection(Vector3 worldDir, float speed)
    {
        _rb.WorldVelocity = worldDir.normalized * speed;
    }

    // Replacer l'objet proprement
    public void Respawn()
    {
        _rb.Teleport(spawnPoint, resetVelocity: true);
    }

    private void Update()
    {
        if (!_rb.IsMoving)
        {
            // Ex : indiquer au GameManager que la bille s'est arrêtée
        }
    }
}