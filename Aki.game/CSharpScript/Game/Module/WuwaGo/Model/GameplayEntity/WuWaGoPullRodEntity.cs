using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class WuWaGoPullRodEntity(int pbDataId, Vector coordinate, Rotator rotator, IWuWaGoPullRod config) : WuWaGoGameplayEntityBase((EWuWaGoEntityType)2, pbDataId, coordinate, rotator)
{
	public readonly IReadOnlyList<IWuWaGoInteractStateAction> InteractConfig = config.InteractConfig;

	public IPullRodInteractResult Interact()
	{
		EGameplayEntityState state = State;
		EGameplayEntityState eGameplayEntityState = ((State != EGameplayEntityState.Normal) ? EGameplayEntityState.Normal : EGameplayEntityState.Activated);
		SetState(eGameplayEntityState);
		return new PullRodInteractResult
		{
			PreviousState = state,
			CurrentState = eGameplayEntityState,
			StateAction = GetActionByState(state)
		};
	}

	public IWuWaGoInteractStateAction? GetActionByState()
	{
		return GetActionByState(State);
	}

	public IWuWaGoInteractStateAction? GetActionByState(EGameplayEntityState state)
	{
		for (int i = 0; i < InteractConfig.Count; i++)
		{
			IWuWaGoInteractStateAction val = InteractConfig[i];
			if (EGameplayEntityStateExtensions.TryFromString(val.EntityState, out var value) && value == state)
			{
				return val;
			}
		}
		return null;
	}

	public override void RestoreInitialStateForGameOver()
	{
		RestoreInitialStateWithStateChanged();
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new PullRodRollbackCapture(this);
	}

	public void SyncPresentationForRollback()
	{
		SwitchSceneItemStateByGameplayEntityState(State, needTransition: false, jumpToEnd: true);
	}

	public Vector? GetFacingTargetWorldPosition()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		AActor actorRaw = GetActorRaw();
		if (actorRaw == null || !((UnrealObject)actorRaw).IsValid())
		{
			return null;
		}
		TArray<AActor> val = new TArray<AActor>();
		actorRaw.GetAttachedActors(ref val, true);
		AActor val2 = ((val.Num() > 0) ? val.Get(0) : null);
		AActor val3 = ((val2 != null && ((UnrealObject)val2).IsValid()) ? val2 : actorRaw);
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			TArray<AActor> val4 = new TArray<AActor>();
			val2.GetAttachedActors(ref val4, true);
			AActor val5 = ((val4.Num() > 0) ? val4.Get(0) : null);
			if (val5 != null && ((UnrealObject)val5).IsValid())
			{
				val3 = val5;
			}
		}
		return Vector.Create((IVector)(object)val3.D_K2_GetActorLocation());
	}

	protected override void OnStateChanged(EGameplayEntityState newState)
	{
		SwitchSceneItemStateByGameplayEntityState(newState);
	}
}
