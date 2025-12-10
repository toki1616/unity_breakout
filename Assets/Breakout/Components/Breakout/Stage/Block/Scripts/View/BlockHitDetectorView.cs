using UnityEngine;

namespace My.Breakout
{
    public class BlockHitDetectorView : MonoBehaviour
    {
        void OnCollisionEnter(Collision collision)
        {
            //Debug.Log("BlockHitDetectorView OnCollisionEnter hit: " + collision.gameObject.name);

            //衝突したオブジェクトのタグの判定
            if (collision.gameObject.tag == "Bullet")
            {
                Destroy(gameObject);
            }
        }
    }
}
