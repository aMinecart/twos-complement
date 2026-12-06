using UnityEngine;
using BehaviorTree;
using UnityEngine.AI;

public class AddHeat : Node
{
    private float heatRate;
    
    public AddHeat(float heatRate)
    {
        this.heatRate = heatRate;
    }

    public override NodeState Evaluate()
    {
        PlayerReference.Instance.GetComponent<HeatController>().AddHeat(heatRate * Time.deltaTime);
        state = NodeState.SUCCESS;
        return state;
    }
}
