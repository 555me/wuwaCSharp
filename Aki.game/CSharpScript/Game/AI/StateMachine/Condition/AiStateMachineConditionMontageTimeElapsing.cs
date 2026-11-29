using System;
using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.AI.StateMachine.Task;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionMontageTimeElapsing : AiStateMachineCondition
{
	private float Time;

	private IAiTaskMontage? TaskMontage;

	public AiStateMachineConditionMontageTimeElapsing(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool RegisterEvents()
	{
		if (base.RegisterEvents() && TaskMontage != null && !EventSystem.Instance.HasWithTarget((object)TaskMontage, EEventName.OnMontageRemain, (Delegate)new Action<float>(OnMontageRemain)))
		{
			EventSystem.Instance.AddWithTarget((object)TaskMontage, EEventName.OnMontageRemain, (Delegate)new Action<float>(OnMontageRemain));
			return true;
		}
		return false;
	}

	protected override bool UnregisterEvents()
	{
		if (base.UnregisterEvents() && TaskMontage != null && EventSystem.Instance.HasWithTarget((object)TaskMontage, EEventName.OnMontageRemain, (Delegate)new Action<float>(OnMontageRemain)))
		{
			EventSystem.Instance.RemoveWithTarget((object)TaskMontage, EEventName.OnMontageRemain, (Delegate)new Action<float>(OnMontageRemain));
			return true;
		}
		return false;
	}

	private void InitMontageRemain()
	{
		if (TaskMontage != null)
		{
			double timeLength = TaskMontage.GetTimeLength();
			double num = ((timeLength > 0.0 && timeLength >= TaskMontage.GetTimeElapsing()) ? (timeLength - TaskMontage.GetTimeElapsing()) : (-1.0));
			TaskMontage.RemainedTrigger = (float)num;
			RegisterEvents();
		}
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		HasTaskFinishCondition = true;
		Time = condition.CondMontageTimeElapsing.Time * 0.001f;
		AiStateMachineTask? task = Node.Task;
		if (task != null && task.Type == CombatStateMachineDefine.Fsm.ETaskType.TaskMontage)
		{
			TaskMontage = Node.Task as AiStateMachineTaskMontage;
			InitMontageRemain();
		}
		else
		{
			AiStateMachineTask? task2 = Node.Task;
			if (task2 != null && task2.Type == CombatStateMachineDefine.Fsm.ETaskType.TaskRandomMontage)
			{
				TaskMontage = Node.Task as AiStateMachineTaskRandomMontage;
				InitMontageRemain();
			}
			else
			{
				AiStateMachineTask? task3 = Node.Task;
				if (task3 == null || task3.Type != CombatStateMachineDefine.Fsm.ETaskType.TaskBeHitMontage)
				{
					((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.PushErrorMessage($"初始化条件[动画播放时间]失败，node[{Node.Name}|{Node.Uuid}], to:{Transition.To}");
					return true;
				}
				TaskMontage = Node.Task as AiStateMachineTaskBeHitMontage;
				InitMontageRemain();
			}
		}
		return true;
	}

	protected override void OnEnter()
	{
		IAiTaskMontage? taskMontage = TaskMontage;
		if (taskMontage == null || !taskMontage.HasResource)
		{
			ResultSelf = false;
			return;
		}
		if (Node.TaskFinished)
		{
			ResultSelf = true;
			return;
		}
		IAiTaskMontage? taskMontage2 = TaskMontage;
		if (taskMontage2 != null && taskMontage2.Playing)
		{
			ResultSelf = TaskMontage.GetTimeElapsing() >= (double)Time;
		}
	}

	protected override void OnTick()
	{
		IAiTaskMontage? taskMontage = TaskMontage;
		if (taskMontage == null || !taskMontage.HasResource)
		{
			ResultSelf = false;
			return;
		}
		if (Node.TaskFinished)
		{
			ResultSelf = true;
			return;
		}
		IAiTaskMontage? taskMontage2 = TaskMontage;
		if (taskMontage2 != null && taskMontage2.Playing)
		{
			ResultSelf = TaskMontage.GetTimeElapsing() >= (double)Time;
		}
	}

	protected override void OnExit()
	{
		ResultSelf = false;
	}

	protected override void OnClear()
	{
		UnregisterEvents();
		TaskMontage = null;
	}

	private void OnMontageRemain(float remainTime)
	{
		ResultSelf = true;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionMontageTimeElapsing", Node.Name);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, outBuilder);
		handler.AppendLiteral("动画播放时间大于 [");
		handler.AppendFormatted(Time, "F1");
		handler.AppendLiteral("\n");
		outBuilder.Append(ref handler);
	}
}
