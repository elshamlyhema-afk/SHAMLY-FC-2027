using UnityEngine;

namespace ShamlyFC.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public class BallController : MonoBehaviour
    {
        private Rigidbody body;
        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = 0.43f;
            body.drag = 0.12f;
            body.angularDrag = 0.08f;
        }
        public void Kick(Vector3 force)
        {
            body.velocity = Vector3.zero;
            body.AddForce(force, ForceMode.Impulse);
            body.AddTorque(Random.insideUnitSphere * force.magnitude * 0.08f, ForceMode.Impulse);
        }
    }
}
