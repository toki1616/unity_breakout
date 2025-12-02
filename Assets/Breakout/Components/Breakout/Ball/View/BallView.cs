using UnityEngine;

public class BallView : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed = 5.0f;
    private Rigidbody rb;

    void Start()
    {
        rb = this.GetComponent<Rigidbody>();

        // ランダムな方向ベクトルを作成
        Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f).normalized;

        // ランダム方向に力を加える
        rb.AddForce(randomDir * speed, ForceMode.VelocityChange);

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 normal = collision.contacts[0].normal;
        Vector2 reflected = Vector2.Reflect(rb.linearVelocity.normalized, normal);

        // y成分が小さすぎる場合は補正
        if (Mathf.Abs(reflected.y) < 0.3f)
        {
            reflected.y = Mathf.Sign(reflected.y) * 0.5f; // 最小角度を保証
        }

        rb.linearVelocity = reflected.normalized * speed;
    }
}
