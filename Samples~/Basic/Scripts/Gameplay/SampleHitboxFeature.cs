using UnityEngine;

namespace StateTimeline.Samples.Basic.Gameplay
{
    public class SampleHitboxFeature : MonoBehaviour
    {
        [SerializeField] private bool activeHitbox;

        public void SetHitboxActive(bool value)
        {
            if (activeHitbox == value) return;
            activeHitbox = value;
            Debug.Log("[SampleHitbox] Active=" + activeHitbox, this);
        }
    }
}
