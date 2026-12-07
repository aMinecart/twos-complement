using BehaviorTree;

// Allows behavior tree branch to run only during its set phase
public class CheckBossPhase : Node
{
    private readonly MilitaryBossController boss;
    private readonly MilitaryBossPhase requiredPhase;

    public CheckBossPhase(
        MilitaryBossController boss,
        MilitaryBossPhase requiredPhase)
    {
        this.boss = boss;
        this.requiredPhase = requiredPhase;
    }

    public override NodeState Evaluate()
    {
        // Prevent combat behavior when boss can't act
        if (boss == null || !boss.isActiveAndEnabled ||
            !boss.CanAct)
        {
            return NodeState.FAILURE;
        }

        return boss.CurrentPhase == requiredPhase
            ? NodeState.SUCCESS
            : NodeState.FAILURE;
    }
}