using UnityEngine;

public class HeroAnimatorManager : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private readonly int isRunningHash = Animator.StringToHash("IsRunning");
    private readonly int isLoadingHash = Animator.StringToHash("IsLoading");
    private readonly int attackHash = Animator.StringToHash("Attack");
    private readonly int damageHash = Animator.StringToHash("TakeDamage");
    private readonly int dodgeHash = Animator.StringToHash("Dodge");
    private readonly int dieHash = Animator.StringToHash("Death");
    private readonly int reviveHash = Animator.StringToHash("Revive");
    private readonly int abilityIndexHash = Animator.StringToHash("AbilityIndex");

    public void SetRunning(bool isRunning)
    {
        if (animator != null) animator.SetBool(isRunningHash, isRunning);
    }

    public void SetLoading(bool isLoading, int abilityIndex = 0)
    {
        if (animator != null)
        {
            animator.SetInteger(abilityIndexHash, abilityIndex);
            animator.SetBool(isLoadingHash, isLoading);
        }
    }

    public void PlayAttack(int abilityIndex = 0)
    {
        if (animator != null)
        {
            animator.SetInteger(abilityIndexHash, abilityIndex);
            animator.SetTrigger(attackHash);
        }
    }

    public void PlayTakeDamage()
    {
        if (animator != null) animator.SetTrigger(damageHash);
    }

    public void PlayDodge()
    {
        if (animator != null) animator.SetTrigger(dodgeHash);
    }

    public void PlayDeath()
    {
        if (animator != null) animator.SetTrigger(dieHash);
    }
    public void PlayRevive()
    {
        if (animator != null) animator.SetTrigger(reviveHash);
    }
}
