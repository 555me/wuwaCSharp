using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SeamlessTravel;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class FightCameraDisplayComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	private ACameraActor? CameraActorInternal;

	public ACameraActor? CameraActor => CameraActorInternal;

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		CameraModelInstanceInternal = ((args != null) ? args.GetP1<CameraModelInstance>() : null);
		return ((EntityComponent)this).OnCreate(args);
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		return true;
	}

	private void OnWorldDone()
	{
		if (SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			CameraController.Instance.ReturnLockOnCameraMode(0f, (EViewTargetBlendFunction)0, 0f, null, CameraModelInstanceInternal.CameraName);
			return;
		}
		CameraActorInternal = CameraController.Instance.SpawnCameraActor();
		if (CameraModelInstanceInternal.CameraMode == ECustomCameraMode.LockOn)
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)CameraActorInternal, "FightCamera.OnWorldDone", 0f, (EViewTargetBlendFunction)0, 0f, false, false, CameraModelInstanceInternal.CameraName);
		}
	}

	private void OnClearWorld()
	{
		if (SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			CameraController.Instance.ReturnLockOnCameraMode(0f, (EViewTargetBlendFunction)0, 0f, null, CameraModelInstanceInternal.CameraName);
		}
		else if (CameraActorInternal != null)
		{
			ActorSystem.Instance.Put("FightCameraDisplayComponent.OnClearWorld", (AActor)(object)CameraActorInternal, (TClearFunction)null);
			CameraActorInternal = null;
		}
	}

	protected override bool OnClear()
	{
		if (CameraActorInternal != null)
		{
			ActorSystem.Instance.Put("FightCameraDisplayComponent.OnClear", (AActor)(object)CameraActorInternal, (TClearFunction)null);
			CameraActorInternal = null;
		}
		if (EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		}
		if (EventSystem.Instance.Has(EEventName.ClearWorld, OnClearWorld))
		{
			EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		}
		CameraModelInstanceInternal = null;
		return true;
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		ACameraActor? cameraActorInternal = CameraActorInternal;
		if (cameraActorInternal != null && ((UnrealObject)cameraActorInternal).IsValid())
		{
			((AActor)CameraActorInternal).CustomTimeDilation = timeDilation;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		FightCameraDisplayComponent fightCameraDisplayComponent = (FightCameraDisplayComponent)(object)componentTemplate;
		if (fightCameraDisplayComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (fightCameraDisplayComponent.CameraActorInternal == null)
		{
			CameraActorInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraActorInternal), "CameraActorInternal"))
		{
			return false;
		}
		return true;
	}
}
