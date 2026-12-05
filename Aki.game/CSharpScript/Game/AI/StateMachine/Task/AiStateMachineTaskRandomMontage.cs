using System;
using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskRandomMontage : AiStateMachineTask, IAiTaskMontage
{
	public string[]? MontageNames;

	private bool HideOnLoading;

	private float BlendInTime;

	private int? DisableHandle;

	private int? MontageHandle;

	public int? MontageIndex;

	private bool Loading;

	public bool RandomByClient;

	public bool Playing { get; set; }

	public float RemainedTrigger { get; set; } = -1f;

	public bool HasResource => MontageHandle.HasValue;

	public AiStateMachineTaskRandomMontage(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Task task)
	{
		MontageNames = task.TaskRandomMontage.MontageNames.ToArray();
		HideOnLoading = task.TaskRandomMontage.HideOnLoading;
		BlendInTime = task.TaskRandomMontage.BlendInTime * 0.001f;
		RandomByClient = task.TaskRandomMontage.RandomByClient;
		return true;
	}

	public override void OnEnter(long? contextId = null)
	{
		if (Node.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			Node.TaskFinished = true;
			return;
		}
		Node.SkillComponent.StopGroup1Skill("AiStateMachineTaskRandomMontage.OnEnter");
		Node.TaskFinished = false;
		Loading = true;
		Playing = false;
		MontageIndex = (RandomByClient ? new int?(Random.Shared.Next(MontageNames.Length)) : ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.GetBlackboard(CombatStateMachineDefine.Fsm.EFsmSyncKey.RandomMontageIndex));
		CombatLog.Instance.Info(CombatLog.EDebugModule.StateMachineNew, Node.Entity, "随机Montage", ("MontageIndex", (object)MontageIndex));
		if (!MontageIndex.HasValue || MontageIndex < 0 || MontageIndex >= MontageNames.Length)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.StateMachineNew, Node.Entity, "播放随机Montage失败，MontageIndex非法", ("MontageIndex", (object)MontageIndex));
			MontageIndex = 0;
		}
		string text = "";
		CharacterMontageComponent montageComponent = Node.MontageComponent;
		if (!MontageHandle.HasValue)
		{
			if (HideOnLoading && !DisableHandle.HasValue)
			{
				DisableHandle = Node.ActorComponent.DisableActor("状态机加载动作");
			}
			for (int i = 0; i < MontageNames.Length; i++)
			{
				int num = (MontageIndex.Value + i) % MontageNames.Length;
				text = MontageNames[num];
				MontageHandle = montageComponent.CreateTaskWithName(text, OnLoadCompleted, OnMontageEnd, BlendInTime);
				if (MontageHandle.HasValue)
				{
					montageComponent.SetMontageTaskRemainCb(MontageHandle.Value, OnMontageRemain);
					break;
				}
			}
		}
		if (MontageHandle.HasValue)
		{
			Playing = true;
			montageComponent.PlayMontageTaskWhenReady(MontageHandle.Value, (float)((double)Node.ElapseTime * TimeUtil.Instance.Millisecond), contextId.Value, RemainedTrigger);
		}
		else
		{
			Node.TaskFinished = true;
		}
	}

	public override void OnExit(long? contextId = null)
	{
		if (HideOnLoading && Loading && DisableHandle.HasValue)
		{
			Node.ActorComponent.EnableActor(DisableHandle.Value);
			DisableHandle = null;
		}
		Node.MontageComponent.EndMontageTask(MontageHandle.GetValueOrDefault());
		MontageHandle = null;
		Node.TaskFinished = false;
		Playing = false;
	}

	protected override void OnTick(float deltaSeconds, long? contextId = null)
	{
		if (MontageHandle.HasValue)
		{
			Node.MontageComponent.GetMontageTimeRemaining(MontageHandle.Value);
		}
	}

	protected override void OnClear()
	{
		if (MontageHandle.HasValue)
		{
			Node.MontageComponent.EndMontageTask(MontageHandle.Value);
		}
		MontageHandle = null;
	}

	private void OnLoadCompleted()
	{
		Loading = false;
		if (((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Activated)
		{
			if (HideOnLoading && DisableHandle.HasValue)
			{
				Node.ActorComponent.EnableActor(DisableHandle.Value);
				DisableHandle = null;
			}
			Node.MoveComponent.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		}
	}

	private void OnMontageEnd(bool isInterrupted)
	{
		Node.TaskFinished = true;
	}

	private void OnMontageRemain(float remainTime)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("montage", GetNameByCurrentHandle());
		buffer[1] = ("remain time", remainTime);
		buffer[2] = ("remained trigger", RemainedTrigger);
		instance.Info((ELogModule)26, (ELogAuthor)85, "Random Montage Task OnMontageRemain", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.EmitWithTarget(this, EEventName.OnMontageRemain, remainTime);
	}

	public double GetTimeRemaining()
	{
		return MontageHandle.HasValue ? Node.MontageComponent.GetMontageTimeRemaining(MontageHandle.Value) : (-1f);
	}

	public double GetTimeElapsing()
	{
		return MontageHandle.HasValue ? Node.MontageComponent.GetMontageTimeElapsing(MontageHandle.Value) : (-1f);
	}

	public double GetTimeLength()
	{
		return MontageHandle.HasValue ? Node.MontageComponent.GetMontageTimeLength(MontageHandle.Value) : (-1f);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}

	private string? GetNameByHandle(int handle)
	{
		return Node.MontageComponent.GetMontageTaskNameByHandle(handle);
	}

	public string? GetNameByCurrentHandle()
	{
		if (MontageHandle.HasValue)
		{
			return GetNameByHandle(MontageHandle.Value);
		}
		return null;
	}
}
