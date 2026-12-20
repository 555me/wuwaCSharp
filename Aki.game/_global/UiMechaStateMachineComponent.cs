using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiMechaStateMachineComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	private EPerformanceMechaState MechaState;

	private bool IsForceState;

	private bool ForceEnterLoop;

	private bool ForceBlend;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMechaMeshLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMechaMeshLoadComplete);
	}

	public void SetState(EPerformanceMechaState mechaState)
	{
		MechaState = mechaState;
		IsForceState = false;
		ForceEnterLoop = false;
		ForceBlend = false;
		Execute();
	}

	public void ForceSetState(EPerformanceMechaState mechaState, bool forceEnterLoop, bool forceBlend)
	{
		MechaState = mechaState;
		IsForceState = true;
		ForceEnterLoop = forceEnterLoop;
		ForceBlend = forceBlend;
		Execute();
	}

	public bool IsPartState(EPerformanceMechaState mechaState)
	{
		return GetMechaBp()?.IsPartState(mechaState) ?? false;
	}

	public bool IsStateLooping(EPerformanceMechaState mechaState)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ABP_Performance_MechaUI_C mechaBp = GetMechaBp();
		if (mechaBp == null)
		{
			return false;
		}
		if (TEnumAsByte<EPerformanceMechaState>.op_Implicit(mechaBp.StateInternal) != mechaState)
		{
			return false;
		}
		bool isLooping = false;
		mechaBp.GetIsLooping(ref isLooping);
		return isLooping;
	}

	public bool IsDiyLooping()
	{
		ABP_Performance_MechaUI_C mechaBp = GetMechaBp();
		if (mechaBp == null)
		{
			return false;
		}
		bool IsDiyLooping = false;
		mechaBp.GetIsDiyLooping(ref IsDiyLooping);
		return IsDiyLooping;
	}

	public ABP_Performance_MechaUI_C? GetMechaBp()
	{
		USkeletalMeshComponent val = ActorComponent?.MainMeshComponent;
		if (val == null)
		{
			return null;
		}
		return ActorComponent?.GetMechaAnimInstanceFromSkeletalMesh(val);
	}

	public void OnMechaMeshLoadComplete()
	{
		Execute();
	}

	private void Execute()
	{
		if (ModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			return;
		}
		ABP_Performance_MechaUI_C mechaBp = GetMechaBp();
		if (mechaBp != null)
		{
			if (IsForceState)
			{
				mechaBp.ForceSetState(MechaState, ForceEnterLoop, ForceBlend);
			}
			else
			{
				mechaBp.SetState(MechaState);
			}
		}
	}
}
