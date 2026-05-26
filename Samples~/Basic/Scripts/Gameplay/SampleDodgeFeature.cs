using UnityEngine;

namespace StateTimeline.Samples.Basic.Gameplay
{
    public class SampleDodgeFeature : MonoBehaviour
    {
        [SerializeField] private bool canCancelDodge;
        public bool CanCancelDodge => canCancelDodge;

        public void SetCanCancelDodge(bool value)
        {
            if (canCancelDodge == value) return;
            canCancelDodge = value;
            Debug.Log("[SampleDodge] CanCancel=" + canCancelDodge, this);
        }
    }
}
