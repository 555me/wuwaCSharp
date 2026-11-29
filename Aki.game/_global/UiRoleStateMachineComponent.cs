using System;
using AkiClient.Game.Aki.Character.Role.Common;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class UiRoleStateMachineComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	private EPerformanceRoleState RoleState;

	private bool ReLoop;

	private bool WaitLaseStateEnd;

	private bool ReLoopFromLoopToStart;

	private bool InstantAttributeBlend;

	public event Action<EPerformanceRoleState, bool, bool, bool>? OnAnimationStateApplied;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
		OnAnimationStateApplied = null;
	}

	public void SetState(EPerformanceRoleState roleState, bool reLoop = false, bool reLoopFromLoopToStart = false, bool waitLaseStateEnd = false)
	{
		RoleState = roleState;
		ReLoop = reLoop;
		ReLoopFromLoopToStart = reLoopFromLoopToStart;
		WaitLaseStateEnd = waitLaseStateEnd;
		Execute();
	}

	public void SetInstantAttributeBlend(bool instantAttributeBlend)
	{
		InstantAttributeBlend = instantAttributeBlend;
		ApplyInstantAttributeBlend();
	}

	public void SetTriggerElementEnd(bool triggerElementEnd)
	{
		if (ModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
		{
			USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
			ActorComponent.GetAnimInstanceFromSkeletalMesh(mainMeshComponent)?.TriggerElementEnd(triggerElementEnd);
		}
	}

	private void Execute()
	{
		if (ModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
		{
			USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
			ABP_PerformanceRole_C animInstanceFromSkeletalMesh = ActorComponent.GetAnimInstanceFromSkeletalMesh(mainMeshComponent);
			if (animInstanceFromSkeletalMesh != null)
			{
				EPerformanceRoleState roleState = RoleState;
				animInstanceFromSkeletalMesh.SetState(roleState, ReLoop, ReLoopFromLoopToStart, WaitLaseStateEnd);
				OnAnimationStateApplied?.Invoke(roleState, animInstanceFromSkeletalMesh.DirectEnterLoop, animInstanceFromSkeletalMesh.reLoop, animInstanceFromSkeletalMesh.reLoopFromLoopToStart);
			}
		}
	}

	public void OnRoleMeshLoadComplete()
	{
		SetDefaultPerformDelay();
		ApplyInstantAttributeBlend();
		Execute();
	}

	private void ApplyInstantAttributeBlend()
	{
		if (ModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
		{
			USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
			ActorComponent.GetAnimInstanceFromSkeletalMesh(mainMeshComponent)?.SetInstantAttributeBlend(InstantAttributeBlend);
		}
	}

	private void SetDefaultPerformDelay()
	{
		USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
		ABP_PerformanceRole_C? animInstanceFromSkeletalMesh = ActorComponent.GetAnimInstanceFromSkeletalMesh(mainMeshComponent);
		float? rolePerformanceDelayTime = RoleConfig.Instance.GetRolePerformanceDelayTime();
		animInstanceFromSkeletalMesh?.SetPerformDelay(rolePerformanceDelayTime.Value);
	}
}
