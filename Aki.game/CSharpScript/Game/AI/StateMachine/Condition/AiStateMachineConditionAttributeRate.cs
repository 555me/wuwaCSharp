using System.Text;
using Aki.Protocol;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionAttributeRate : AiStateMachineCondition
{
	private const float ATTRIBUTE_RATE_COE = 0.0001f;

	private EAttributeType Numerator;

	private EAttributeType Denominator;

	private float Min;

	private float Max;

	private float NumeratorValue;

	private float DenominatorValue;

	private bool Listening;

	public AiStateMachineConditionAttributeRate(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Numerator = (EAttributeType)condition.CondAttributeRate.AttributeId;
		Denominator = (EAttributeType)(int)condition.CondAttributeRate.Denominator;
		Min = condition.CondAttributeRate.Min * 0.0001f;
		Max = condition.CondAttributeRate.Max * 0.0001f;
		if (Node.IsAnyStateNode)
		{
			RegisterAttributeListeners();
		}
		UpdateResult();
		return true;
	}

	private void RegisterAttributeListeners()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		if (!Listening)
		{
			Node.AttributeComponent.AddListeners(new EAttributeType[2]
			{
				(EAttributeType)(int)Numerator,
				(EAttributeType)(int)Denominator
			}, OnAttrRateChanged, "AiConditionEvent");
			Listening = true;
		}
	}

	private void UnregisterAttributeListeners()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		if (Listening)
		{
			Node.AttributeComponent?.RemoveListeners(new EAttributeType[2]
			{
				(EAttributeType)(int)Numerator,
				(EAttributeType)(int)Denominator
			}, OnAttrRateChanged);
			Listening = false;
		}
	}

	private void UpdateResult()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		NumeratorValue = Node.AttributeComponent.GetCurrentValue(Numerator);
		DenominatorValue = Node.AttributeComponent.GetCurrentValue(Denominator);
		float num = NumeratorValue / DenominatorValue;
		ResultSelf = num >= Min && num <= Max;
	}

	protected override void OnEnter()
	{
		if (!Node.IsAnyStateNode)
		{
			RegisterAttributeListeners();
		}
		UpdateResult();
	}

	protected override void OnExit()
	{
		if (!Node.IsAnyStateNode)
		{
			UnregisterAttributeListeners();
		}
	}

	private void OnAttrRateChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (attributeId == Numerator)
		{
			NumeratorValue = newValue;
		}
		else if (attributeId == Denominator)
		{
			DenominatorValue = newValue;
		}
		float num = NumeratorValue / DenominatorValue;
		ResultSelf = num >= Min && num <= Max;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionAttributeRate", Node.Name);
		}
	}

	protected override void OnClear()
	{
		UnregisterAttributeListeners();
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		base.ToString(outBuilder, depth);
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(13, 4, outBuilder);
		handler.AppendLiteral("属性比例 [");
		handler.AppendFormatted<EAttributeType>(Numerator);
		handler.AppendLiteral("/");
		handler.AppendFormatted<EAttributeType>(Denominator);
		handler.AppendLiteral(", ");
		handler.AppendFormatted(Min);
		handler.AppendLiteral(", ");
		handler.AppendFormatted(Max);
		handler.AppendLiteral("]\n");
		outBuilder.Append(ref handler);
	}
}
