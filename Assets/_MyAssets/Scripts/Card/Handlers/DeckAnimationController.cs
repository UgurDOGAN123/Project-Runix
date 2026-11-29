using UnityEngine;

namespace Runix.Card
{
    public class DeckAnimationController : MonoBehaviour
    {
        [SerializeField] Animator myAnimator;



        public float AnimationTime
        {
            get
            {
                if (myAnimator == null) return 0f;

                float longest = 0f;
                foreach (var clip in myAnimator.runtimeAnimatorController.animationClips)
                    if (clip != null && clip.length > longest)
                        longest = clip.length;
                return longest;
            }
        }


        public void PlayAnim(string trigger, byte myPlayer)
        {
            myAnimator.SetInteger("Player", myPlayer);
            myAnimator.SetTrigger(trigger);
            Destroy(gameObject, AnimationTime);
        }
    }
}