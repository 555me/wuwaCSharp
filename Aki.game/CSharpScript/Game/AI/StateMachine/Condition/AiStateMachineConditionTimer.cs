using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionTimer : AiStateMachineCondition
{
	private double MinTime;

	private double MaxTime;

	private TimerHandle? TimerHandle;

	public AiStateMachineConditionTimer(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		MinTime = condition.CondTimer.MinTime;
		MaxTime = condition.CondTimer.MaxTime;
		return true;
	}

	protected override void OnEnter()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (CheckForClient)
		{
			ResultSelf = false;
			ClearTimer();
			double randomRange = MathUtils.Instance.GetRandomRange(MinTime, MaxTime);
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnTimerTimeout, (float)randomRange, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnTimerTimeout(float delta)
	{
		ResultSelf = true;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionTimer", Node.Name);
		}
		TimerHandle = null;
	}

	protected override void OnClear()
	{
		ClearTimer();
	}

	private void ClearTimer()
	{
		if (TimerHandle != null)
		{
			if (TimerHandle.Valid())
			{
				TimerHandle.Remove();
			}
			TimerHandle = null;
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 2, outBuilder);
		handler.AppendLiteral("延迟 [时间:");
		handler.AppendFormatted(MinTime * TimeUtil.Instance.Millisecond, "F1");
		handler.AppendLiteral("-");
		handler.AppendFormatted(MaxTime * TimeUtil.Instance.Millisecond, "F1");
		handler.AppendLiteral("]\n");
		outBuilder.Append(ref handler);
	}
}
