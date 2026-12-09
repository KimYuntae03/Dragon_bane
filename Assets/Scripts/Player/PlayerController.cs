using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private const float AttackChainStart = 0.5f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    
    [SerializeField] private PlayerShield playerShield;

    [SerializeField] private PlayerDodge playerDodge;

    [SerializeField] private PlayerHealth playerHealth;

    [SerializeField] private PlayerHitReaction playerHitReaction;

    [SerializeField] private BattleItemUIManager battleItemUIManager;

    private bool isAttacking = false;
    private bool hasEnteredAttackState = false;
    private bool useRightAttack = true;
    private bool isDead = false;

    private int currentNormalAttackStateHash = 0;
    private int activeAttackStateHash = 0;

    private bool isBusy = false;

    private bool battleActive = false;//전투 활성화,비활성화 변수

    private static readonly int AttackRightHash = Animator.StringToHash("AttackRight");
    private static readonly int AttackLeftHash = Animator.StringToHash("AttackLeft");
    private static readonly int PunchRightHash = Animator.StringToHash("Attackright");
    private static readonly int PunchLeftHash = Animator.StringToHash("Attackleft");
    private static readonly int DodgeLeftHash = Animator.StringToHash("DodgeLeft");
    private static readonly int DodgeRightHash = Animator.StringToHash("DodgeRight");
        
    private static readonly int DieHash = Animator.StringToHash("Die");
    
    private void Update()
    {
        if (!battleActive)//전투시작 전이라면 입력 차단
            return;

        if (!isDead)
            CheckAttackState();

        if (Keyboard.current == null)
            return;

        // 죽은 뒤 모든 조작 차단
        if (isDead)
            return;
        if (playerShield.IsGuarding &&
            Keyboard.current.sKey.wasReleasedThisFrame)
        {
            playerShield.StopGuard();
            EndAction();
            return;
        }

        // 방어와 회피는 진행 중인 공격을 즉시 끊는다.
        if (Keyboard.current.qKey.wasPressedThisFrame && CanDefendOrDodge())
        {
            CancelAttack();
            playerShield.StopGuard();
            isBusy = true;
            playerDodge.DodgeLeft();
            animator.ResetTrigger(DodgeLeftHash);
            animator.Play("Base Layer.Dodge_Left", 0, 0f);
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame && CanDefendOrDodge())
        {
            CancelAttack();
            playerShield.StopGuard();
            isBusy = true;
            playerDodge.DodgeRight();
            animator.ResetTrigger(DodgeRightHash);
            animator.Play("Base Layer.Dodge_Right", 0, 0f);
            return;
        }

        if (Keyboard.current.sKey.wasPressedThisFrame && CanDefendOrDodge())
        {
            CancelAttack();
            isBusy = true;
            playerShield.StartGuard();
            animator.Play("Base Layer.Guard", 0, 0f);
            return;
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
            TryAttack();

        if (isBusy)
            return;

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            if (!playerDodge.IsDodging &&
                !playerShield.IsGuarding &&
                !playerHitReaction.IsHitReacting)
            {
                battleItemUIManager.UseHealPotion();
            }
        }

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            if (!playerDodge.IsDodging &&
                !playerShield.IsGuarding &&
                !playerHitReaction.IsHitReacting)
            {
                battleItemUIManager.UseLargeHealPotion();
            }
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            if (!playerDodge.IsDodging &&
                !playerShield.IsGuarding &&
                !playerHitReaction.IsHitReacting)
            {
                battleItemUIManager.UseDamagePotion();
            }
        }
    }

    private bool CanDefendOrDodge()
    {
        return !playerDodge.IsDodging &&
            !playerHitReaction.IsHitReacting &&
            (isAttacking || !isBusy);
    }

    private void TryAttack()
    {
        if (playerDodge.IsDodging || playerShield.IsGuarding ||
            playerHitReaction.IsHitReacting)
            return;

        if (isAttacking)
        {
            if (CanChainAttack())
                StartAttack(true);
            return;
        }

        if (isBusy)
            return;

        StartAttack(false);
    }

    private bool CanChainAttack()
    {
        if (!isAttacking || !hasEnteredAttackState || animator.IsInTransition(0))
            return false;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        return stateInfo.shortNameHash == activeAttackStateHash &&
            stateInfo.normalizedTime >= AttackChainStart;
    }

    private void StartAttack(bool chained)
    {
        isBusy = true;
        isAttacking = true;
        hasEnteredAttackState = false;
        currentNormalAttackStateHash = 0;

        activeAttackStateHash = useRightAttack
            ? PunchRightHash : PunchLeftHash;

        if (chained)
        {
            animator.ResetTrigger(AttackRightHash);
            animator.ResetTrigger(AttackLeftHash);
            animator.Play(useRightAttack
                ? "Base Layer.Attackright"
                : "Base Layer.Attackleft", 0, 0f);
        }
        else
        {
            animator.SetTrigger(useRightAttack
                ? AttackRightHash : AttackLeftHash);
        }

        useRightAttack = !useRightAttack;
    }


    private void CheckAttackState()
    {
        AnimatorStateInfo stateInfo =
            animator.GetCurrentAnimatorStateInfo(0);

        bool isRightAttack =
            stateInfo.shortNameHash == PunchRightHash;

        bool isLeftAttack =
            stateInfo.shortNameHash == PunchLeftHash;

        bool isNormalAttack =
            isRightAttack || isLeftAttack;


        // 일반 공격 State에 들어온 경우
        if (isNormalAttack)
        {
            // Animator.Play 직후 남아 있을 수 있는 이전 공격 상태는 무시한다.
            if (stateInfo.shortNameHash != activeAttackStateHash)
                return;

            hasEnteredAttackState = true;

            // 처음 공격 State에 진입
            if (currentNormalAttackStateHash == 0)
            {
                currentNormalAttackStateHash =
                    stateInfo.shortNameHash;
            }
            // Right → Left 또는 Left → Right로 넘어온 경우
            else if (currentNormalAttackStateHash != stateInfo.shortNameHash)
            {
                currentNormalAttackStateHash =
                    stateInfo.shortNameHash;
            }

            return;
        }


        // 일반 공격에서 다른 State로 완전히 빠져나온 경우
        if (currentNormalAttackStateHash != 0 &&
            !animator.IsInTransition(0))
        {
            currentNormalAttackStateHash = 0;
        }

        // 모든 공격이 끝나 Idle 등으로 복귀
        if (isAttacking &&
            hasEnteredAttackState &&
            !animator.IsInTransition(0))
        {
            Debug.Log("공격 상태 종료");
            isAttacking = false;
            hasEnteredAttackState = false;
            activeAttackStateHash = 0;
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        ResetAttackChain(); //연속공격 끊김
        playerShield.StopGuard(); //쉴드 중지
        playerDodge.CancelDodge();   // 추가

        // 현재 행동 상태 정리
        isAttacking = false;
        hasEnteredAttackState = false;
        activeAttackStateHash = 0;

        // 남아 있는 공격/회피 Trigger 제거
        animator.ResetTrigger(AttackRightHash);
        animator.ResetTrigger(AttackLeftHash);

        animator.SetTrigger(DieHash);
    }

    private void ResetAttackChain()
    {
        currentNormalAttackStateHash = 0;

        animator.ResetTrigger(AttackRightHash);
        animator.ResetTrigger(AttackLeftHash);
    }

    private void CancelAttack()
    {
        isAttacking = false;
        hasEnteredAttackState = false;
        activeAttackStateHash = 0;
        currentNormalAttackStateHash = 0;

        animator.ResetTrigger(AttackRightHash);
        animator.ResetTrigger(AttackLeftHash);
    }

    public void EndAction()
    {
        isBusy = false;
    }
    public void SetBattleActive(bool active)
    {
        battleActive = active;
    }
    
}
