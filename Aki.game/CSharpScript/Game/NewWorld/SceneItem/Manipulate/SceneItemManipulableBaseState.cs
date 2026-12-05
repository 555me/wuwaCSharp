using System;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableBaseState
{
	protected readonly SceneItemManipulatableComponent? SceneItem;

	protected readonly SceneItemPropertyComponent? PropComp;

	private UCameraShakeBase? CurrentCameraShake;

	protected Action? EnterCallback;

	protected readonly Action? ExitCallback;

	protected float Timer;

	protected UActorComponent? UeActorComp;

	public SceneItemManipulableBaseState(SceneItemManipulatableComponent sceneItem)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SceneItem = sceneItem;
		PropComp = sceneItem.PropComp;
		SceneItemActorComponent? actorComp = sceneItem.ActorComp;
		object ueActorComp;
		if (actorComp == null)
		{
			ueActorComp = null;
		}
		else
		{
			AActor? owner = actorComp.Owner;
			ueActorComp = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass())) : null);
		}
		UeActorComp = (UActorComponent?)ueActorComp;
	}

	public void ChangeMoveController(bool isAutonomous)
	{
		OnChangeMoveController(isAutonomous);
	}

	protected virtual void OnChangeMoveController(bool isAutonomous)
	{
		if (isAutonomous)
		{
			SceneItemManipulatableComponent.EManipulatableState? eManipulatableState = SceneItem?.GetState();
			if (eManipulatableState.HasValue)
			{
				switch (eManipulatableState.GetValueOrDefault())
				{
				case SceneItemManipulatableComponent.EManipulatableState.BeDrawing:
				case SceneItemManipulatableComponent.EManipulatableState.BeHolding:
				case SceneItemManipulatableComponent.EManipulatableState.BeCastingToTarget:
				case SceneItemManipulatableComponent.EManipulatableState.BeCastingToOutlet:
				case SceneItemManipulatableComponent.EManipulatableState.BeCastingProjectile:
				case SceneItemManipulatableComponent.EManipulatableState.BeDropping:
					SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.BeCastingFree, "OnChangeMoveController");
					break;
				case SceneItemManipulatableComponent.EManipulatableState.BePrecasting:
				case SceneItemManipulatableComponent.EManipulatableState.BeCastingFree:
				case SceneItemManipulatableComponent.EManipulatableState.MatchingOutlet:
					break;
				}
			}
		}
		else
		{
			OnExit();
		}
	}

	public void Enter(bool isAutonomous)
	{
		if (isAutonomous)
		{
			OnEnter();
		}
		else
		{
			OnSimulateEnter();
		}
	}

	protected virtual void OnEnter()
	{
	}

	protected virtual void OnSimulateEnter()
	{
	}

	public void Tick(float delta, bool isAutonomous)
	{
		if (isAutonomous)
		{
			OnTick(delta);
		}
		else
		{
			OnSimulateTick(delta);
		}
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnSimulateTick(float delta)
	{
	}

	public void Exit(bool isAutonomous)
	{
		if (isAutonomous)
		{
			OnExit();
		}
		else
		{
			OnSimulateExit();
		}
	}

	protected virtual void OnExit()
	{
	}

	protected virtual void OnSimulateExit()
	{
	}

	protected void StartCameraShake(Nullable shakeClass)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if (characterCameraManager != null && ((UnrealObject)characterCameraManager).IsValid() && shakeClass.HasValue && shakeClass.GetValueOrDefault().IsValid())
		{
			CurrentCameraShake = (UCameraShakeBase?)(object)characterCameraManager.StartMatineeCameraShake(shakeClass.Value.As<UMatineeCameraShake>(), 1f, (ECameraShakePlaySpace)0, default(FRotator), 1f);
		}
	}

	protected void StopCameraShake()
	{
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if (characterCameraManager != null && ((UnrealObject)characterCameraManager).IsValid())
		{
			UCameraShakeBase? currentCameraShake = CurrentCameraShake;
			if (currentCameraShake != null && ((UnrealObject)currentCameraShake).IsValid())
			{
				characterCameraManager.StopCameraShake(CurrentCameraShake, true);
			}
		}
	}

	protected void StartGamepadShake(UKuroForceFeedbackEffect? gamepadShake)
	{
		if (gamepadShake != null && ((UnrealObject)gamepadShake).IsValid())
		{
			GamepadController.Instance.TriggerGamepadShakeByManipulatable(gamepadShake);
		}
	}

	protected void StopGamepadShake(UKuroForceFeedbackEffect? gamepadShake)
	{
		if (gamepadShake != null && ((UnrealObject)gamepadShake).IsValid())
		{
			GamepadController.Instance.StopManipulatableGamepadShake(gamepadShake);
		}
	}

	protected void OpenPhysicsSplit()
	{
		UActorComponent? ueActorComp = UeActorComp;
		if (ueActorComp != null && ((UnrealObject)ueActorComp).IsValid())
		{
			UeActorComp.bEnableAutoPhysicsSplit = true;
		}
	}

	protected void ClosePhysicsSplit()
	{
		UActorComponent? ueActorComp = UeActorComp;
		if (ueActorComp != null && ((UnrealObject)ueActorComp).IsValid())
		{
			UeActorComp.bEnableAutoPhysicsSplit = false;
			UeActorComp.KuroCreatePhysicsState(false);
		}
	}

	public virtual bool IsNoLockCasting()
	{
		return false;
	}
}
