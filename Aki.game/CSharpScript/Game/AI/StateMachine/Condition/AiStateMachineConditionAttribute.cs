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

	public AiStateMachineConditionAttribute(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		AttributeId = (EAttributeType)condition.CondAttribute.AttributeId;
		Min = condition.CondAttribute.Min;
		Max = condition.CondAttribute.Max;
		Node.AttributeComponent.AddListener(AttributeId, OnAttrChanged, "AiConditionEvent");
		float currentValue = Node.AttributeComponent.GetCurrentValue(AttributeId);
		ResultSelf = currentValue >= Min && currentValue <= Max;
		return true;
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
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Node.AttributeComponent?.RemoveListener(AttributeId, OnAttrChanged);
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
