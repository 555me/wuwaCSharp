using System;
using System.Collections.Generic;
using System.Text;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskBeHitMontage : AiStateMachineTask, IAiTaskMontage
{
	private float BlendInTime;

	private int? MontageHandle;

	private string DefaultMontageName = "";

	private readonly Dictionary<EHitAnim, string> MontageMap = new Dictionary<EHitAnim, string>();

	private string? MontageName = "";

	public bool Playing { get; set; }

	public float RemainedTrigger { get; set; } = -1f;

	public bool HasResource => MontageHandle.HasValue;

	public AiStateMachineTaskBeHitMontage(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Task task)
	{
		DefaultMontageName = task.TaskBeHitMontage.DefaultMontageName;
		foreach (var item in task.TaskBeHitMontage.MontageMap)
		{
			MontageMap[(EHitAnim)item.Item1] = item.Item2;
		}
		BlendInTime = task.TaskBeHitMontage.BlendInTime * 0.001f;
		return true;
	}

	private void ActivateHitStateByHitAnim(EHitAnim beHitAnim)
	{
		if (Node.UnifiedStateComponent.PositionState == ECharPositionState.Air)
		{
			Node.UnifiedStateComponent.SetMoveState(ECharMoveState.KnockUp);
			return;
		}
		switch (beHitAnim)
		{
		case EHitAnim.轻左:
		case EHitAnim.轻右:
		case EHitAnim.轻前:
		case EHitAnim.轻后:
			Node.UnifiedStateComponent.SetMoveState(ECharMoveState.SoftKnock);
			break;
		case EHitAnim.重左:
		case EHitAnim.重右:
		case EHitAnim.压制:
		case EHitAnim.重前:
		case EHitAnim.重后:
			Node.UnifiedStateComponent.SetMoveState(ECharMoveState.HeavyKnock);
			break;
		case EHitAnim.击飞:
		case EHitAnim.击倒:
			Node.UnifiedStateComponent.SetMoveState(ECharMoveState.KnockUp);
			break;
		case EHitAnim.被弹反:
			Node.UnifiedStateComponent.SetMoveState(ECharMoveState.Parry);
			break;
		case EHitAnim.被破弱:
			Node.UnifiedStateComponent.SetMoveState(ECharMoveState.BreakWeakness);
			break;
		}
	}

	public override void OnEnter(long? contextId = null)
	{
		if (Node.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			Node.TaskFinished = true;
			return;
		}
		EHitAnim beHitAnim = Node.HitComponent.BeHitAnim;
		ActivateHitStateByHitAnim(beHitAnim);
		MontageName = MontageMap.GetValueOrDefault(beHitAnim);
		if (string.IsNullOrEmpty(MontageName))
		{
			MontageName = DefaultMontageName;
		}
		if (string.IsNullOrEmpty(MontageName))
		{
			CreatureDataComponent component = Node.Entity.GetComponent<CreatureDataComponent>();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComponent = Node.ActorComponent;
			reference = ("actorName", (actorComponent != null) ? ((UnrealUObject)actorComponent.Actor).GetName() : null);
			buffer[1] = ("pbDataId", component.GetPbDataId());
			buffer[2] = ("nodeName", Node?.Name);
			instance.Error((ELogModule)20, (ELogAuthor)14, "受击动画播放失败，MontageName为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		Node.SkillComponent.StopGroup1Skill("AiStateMachineTaskBeHitMontage.OnEnter");
		Node.TaskFinished = false;
		Playing = false;
		CharacterMontageComponent montageComponent = Node.MontageComponent;
		if (!MontageHandle.HasValue)
		{
			MontageHandle = montageComponent.CreateTaskWithName(MontageName, null, OnMontageEnd, BlendInTime);
			if (!MontageHandle.HasValue && MontageName != DefaultMontageName)
			{
				if (string.IsNullOrEmpty(DefaultMontageName))
				{
					CombatLog instance2 = CombatLog.Instance;
					Entity? entity = Node.Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("MontageName", MontageName);
					buffer2[1] = ("DefaultMontageName", DefaultMontageName);
					instance2.Error(CombatLog.EDebugModule.StateMachine, entity, "播放空白蒙太奇路径", buffer2);
				}
				MontageName = DefaultMontageName;
				MontageHandle = montageComponent.CreateTaskWithName(MontageName, null, OnMontageEnd, BlendInTime);
			}
		}
		if (MontageHandle.HasValue)
		{
			Node.HitComponent?.ConfirmExecutedBeHitState();
			Playing = true;
			montageComponent.PlayMontageTaskWhenReady(MontageHandle.Value, (float)((double)Node.ElapseTime * TimeUtil.Instance.Millisecond), contextId.GetValueOrDefault());
		}
		else
		{
			Node.TaskFinished = true;
		}
	}

	public override void OnExit(long? contextId = null)
	{
		if (MontageHandle.HasValue)
		{
			Node.MontageComponent.EndMontageTask(MontageHandle.Value);
		}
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

	private void OnMontageEnd(bool isInterrupted)
	{
		Node.TaskFinished = true;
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
