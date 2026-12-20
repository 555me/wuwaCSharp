using System.Text;
using Aki.Protocol;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionAttribute : AiStateMachineCondition
{
	private EAttributeType AttributeId;

	private float Min;

	private float Max;

	private bool Listening;

	public AiStateMachineConditionAttribute(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		AttributeId = (EAttributeType)condition.CondAttribute.AttributeId;
		Min = condition.CondAttribute.Min;
		Max = condition.CondAttribute.Max;
		if (Node.IsAnyStateNode)
		{
			RegisterAttributeListener();
		}
		UpdateResult();
		return true;
	}

	private void RegisterAttributeListener()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!Listening)
		{
			Node.AttributeComponent.AddListener(AttributeId, OnAttrChanged, "AiConditionEvent");
			Listening = true;
		}
	}

	private void UnregisterAttributeListener()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Listening)
		{
			Node.AttributeComponent?.RemoveListener(AttributeId, OnAttrChanged);
			Listening = false;
		}
	}

	private void UpdateResult()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		float currentValue = Node.AttributeComponent.GetCurrentValue(AttributeId);
		ResultSelf = currentValue >= Min && currentValue <= Max;
	}

	protected override void OnEnter()
	{
		if (!Node.IsAnyStateNode)
		{
			RegisterAttributeListener();
		}
		UpdateResult();
	}

	protected override void OnExit()
	{
		if (!Node.IsAnyStateNode)
		{
			UnregisterAttributeListener();
		}
	}

	private void OnAttrChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		ResultSelf = newValue >= Min && newValue <= Max;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionAttribute", Node.Name);
		}
	}

	protected override void OnClear()
	{
		UnregisterAttributeListener();
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		base.ToString(outBuilder, depth);
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 3, outBuilder);
		handler.AppendLiteral("属性 [");
		handler.AppendFormatted<EAttributeType>(AttributeId);
		handler.AppendLiteral(", ");
		handler.AppendFormatted(Min);
		handler.AppendLiteral(", ");
		handler.AppendFormatted(Max);
		handler.AppendLiteral("]\n");
		outBuilder.Append(ref handler);
	}
}
