using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.AI.StateMachine.Condition;

[ResourceCollectionExempt("此类的OnClear只是把Clear转发给子Condition，自身不持有需要释放的资源；子Condition如有资源，由其自行登记")]
public class AiStateMachineConditionAnd : AiStateMachineCondition
{
	public AiStateMachineCondition[]? Conditions;

	public AiStateMachineConditionAnd(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		int count = condition.CondAnd.Conditions.Count;
		if (count > 0)
		{
			Conditions = new AiStateMachineCondition[count];
			for (int i = 0; i < count; i++)
			{
				int index = condition.CondAnd.Conditions[i];
				CombatStateMachineDefine.Fsm.Condition condition2 = Transition.ConditionDatas[index];
				AiStateMachineCondition aiStateMachineCondition = AiStateMachineModel.Instance.AiStateMachineFactory.CreateCondition(Transition, condition2, index, this);
				HasTaskFinishCondition = HasTaskFinishCondition || aiStateMachineCondition.HasTaskFinishCondition;
				Conditions[i] = aiStateMachineCondition;
			}
		}
		return true;
	}

	protected override void OnEnter()
	{
		HasSignaled = false;
		AiStateMachineCondition[] conditions = Conditions;
		for (int i = 0; i < conditions.Length; i++)
		{
			conditions[i].Enter();
		}
	}

	protected override void OnExit()
	{
		HasSignaled = false;
		AiStateMachineCondition[] conditions = Conditions;
		for (int i = 0; i < conditions.Length; i++)
		{
			conditions[i].Exit();
		}
	}

	protected override void OnTick()
	{
		ResultSelf = true;
		AiStateMachineCondition[] conditions = Conditions;
		foreach (AiStateMachineCondition aiStateMachineCondition in conditions)
		{
			aiStateMachineCondition.Tick();
			ResultSelf &= aiStateMachineCondition.Result;
		}
	}

	protected override void OnClear()
	{
		HasSignaled = false;
		AiStateMachineCondition[] conditions = Conditions;
		for (int i = 0; i < conditions.Length; i++)
		{
			conditions[i].Clear();
		}
		Conditions = null;
	}

	public override void HandleServerDebugInfo(RepeatedField<bool> conditions)
	{
		ResultServer = conditions[Index.Value];
		AiStateMachineCondition[] conditions2 = Conditions;
		for (int i = 0; i < conditions2.Length; i++)
		{
			conditions2[i].HandleServerDebugInfo(conditions);
		}
	}

	public override void OnSignaled()
	{
		ResultSelf = true;
		AiStateMachineCondition[] conditions = Conditions;
		foreach (AiStateMachineCondition aiStateMachineCondition in conditions)
		{
			ResultSelf &= aiStateMachineCondition.Result;
		}
		Signaled();
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("与\n");
		AiStateMachineCondition[] conditions = Conditions;
		for (int i = 0; i < conditions.Length; i++)
		{
			conditions[i].ToString(outBuilder, depth + 1);
		}
	}
}
