using UnityEngine;

namespace StateTimeline.Samples.Basic.Gameplay
{
    public class SampleHurtboxFeature : MonoBehaviour
    {
        [SerializeField] private bool invincible;

        public void SetInvincible(bool value)
        {
            if (invincible == value) return;
            invincible = value;
            Debug.Log("[SampleHurtbox] Invincible=" + invincible, this);
        }
    }
}
