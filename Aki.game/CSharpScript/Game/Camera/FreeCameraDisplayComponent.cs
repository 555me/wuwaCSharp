using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class FreeCameraDisplayComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	public ACameraActor? CameraActor { get; private set; }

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
		if (GameModeModel.Instance.WorldDone)
		{
			SpawnCamera();
		}
		return true;
	}

	private void OnWorldDone()
	{
		SpawnCamera();
	}

	private void SpawnCamera()
	{
		if (CameraActor == null)
		{
			CameraActor = CameraController.Instance.SpawnCameraActor();
			((AActor)CameraActor).CustomTimeDilation = ((EntityComponent)this).TimeDilation;
			if (CameraModelInstanceInternal.CameraMode == ECustomCameraMode.Free)
			{
				CameraController.Instance.SetViewTarget((AActor?)(object)CameraActor, "FreeCamera.OnWorldDone", 0f, (EViewTargetBlendFunction)0, 0f, false, false, CameraModelInstanceInternal.CameraName);
			}
		}
	}

	private void OnClearWorld()
	{
		if (CameraActor != null)
		{
			ActorSystem.Instance.Put("FreeCameraDisplayComponent.OnClearWorld", (AActor)(object)CameraActor, (TClearFunction)null);
			CameraActor = null;
		}
	}

	protected override bool OnClear()
	{
		if (CameraActor != null)
		{
			ActorSystem.Instance.Put("FreeCameraDisplayComponent.OnClear", (AActor)(object)CameraActor, (TClearFunction)null);
			CameraActor = null;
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
		ACameraActor? cameraActor = CameraActor;
		if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
		{
			((AActor)CameraActor).CustomTimeDilation = timeDilation;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		FreeCameraDisplayComponent freeCameraDisplayComponent = (FreeCameraDisplayComponent)(object)componentTemplate;
		if (freeCameraDisplayComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (freeCameraDisplayComponent.CameraActor == null)
		{
			CameraActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraActor), "CameraActor"))
		{
			return false;
		}
		return true;
	}
}
