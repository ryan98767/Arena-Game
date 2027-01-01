using UnityEngine;
using PlayerMovementNameSpace;


namespace PlayerState
{   
    public enum OldStates
    {
        Normal,
        Blocking,
        InDialogue
    }

    public class PlayerStates : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMove;
        [SerializeField] private PlayerAttack playerAttack;

        private OldStates currentState = OldStates.Normal;

        public OldStates CurrentState => currentState;

        public void SetState(OldStates newState)
        {
            currentState = newState;

            Debug.Log($"SetState called: {newState}, playerMove null? {playerMove == null}, playerMove instance ID: {playerMove?.GetInstanceID()}");

            switch (newState)
            {
                case OldStates.Normal:
                    playerMove.enabled = true;
                    playerAttack.enabled = true;
                    break;
                case OldStates.Blocking:
                    playerMove.enabled = false;
                    playerAttack.enabled = true;
                    break;
                case OldStates.InDialogue:
                    playerMove.enabled = false;
                    playerAttack.enabled = false;
                    break;
            }
        }
    }
}
