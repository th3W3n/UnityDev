using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 2.0f;
    [SerializeField] private float minSpeed = 50.0f;
    [SerializeField] private float maxSpeed = 150.0f;
    [SerializeField] private float maxSpinSpeed = 10.0f;
    [SerializeField] private GameObject collisionParticle;

    private SpriteRenderer sr;
    private Rigidbody2D rb;

    public static readonly List<Obstacle> All = new();
    public Collider2D Col { get; private set; }

    private void Awake() => Col = GetComponent<Collider2D>();
    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);
    private void Start()
    {
        float randSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randSize, randSize, 1);
        float randSpeed = Random.Range(minSpeed, maxSpeed) / randSize;

        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        Vector2 randDir = Random.insideUnitCircle;
        rb.AddForce(randDir * randSpeed);
        rb.AddTorque(Random.Range(-maxSpinSpeed, maxSpinSpeed));
    }
    private void Update()
    {
        float along = Vector2.Dot(rb.linearVelocity, transform.right);
        if (Mathf.Abs(along) > 0.05f)
            sr.flipX = along < 0;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GM.Instance.PlaySFX_ObstaclesCollide();
            if (collisionParticle != null)
            {
                Vector2 hitSpot = collision.GetContact(0).point;
                Instantiate(collisionParticle, hitSpot, Quaternion.identity);
            }
        }
    }
}