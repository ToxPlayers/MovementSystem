#if UNITY_EDITOR  
#endif
using UnityEngine;
using UnityEngine.InputSystem;
namespace MovementSys
{
    [System.Serializable]
    public class MovementInputFollowTransform :  MovementInputBase
    {
        public Transform From;
        public Transform Target;

        public override Vector2 GetLocalMoveDirXZ() {
            return (From.position - Target.position).XZ().normalized;
        }

        public override float GetYInput() => (From.position - Target.position).y;

        public override bool IsBrake() => false;

        public override bool IsDodge() => false;

        public override bool IsSprint() => false;
    }
}
