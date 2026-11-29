using UnityEngine;

namespace AlQuds
{
    /// <summary>A golden arrow that floats above the thing to look at next, bobbing gently, with a glow under it.</summary>
    public class GoldArrow : MonoBehaviour
    {
        public Transform target;
        public float height = 0.16f;

        void LateUpdate()
        {
            bool on = target && target.gameObject.activeInHierarchy;
            foreach (Transform c in transform) c.gameObject.SetActive(on);
            if (!on) return;
            float t = Time.unscaledTime;
            var b = target.GetComponentInChildren<Renderer>();
            Vector3 top = b ? new Vector3(b.bounds.center.x, b.bounds.max.y, b.bounds.center.z) : target.position;
            transform.position = top + Vector3.up * (height + Mathf.Sin(t * 3f) * 0.04f);
            transform.rotation = Quaternion.Euler(0f, t * 60f, 0f);
        }
    }
}
