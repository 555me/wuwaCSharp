using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SequenceCameraDisplayComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	private BP_CineCamera_C? CineCameraInternal;

	public BP_CineCamera_C? CineCamera
	{
		get
		{
			BP_CineCamera_C? cineCameraInternal = CineCameraInternal;
			if (cineCameraInternal == null || !((UnrealObject)cineCameraInternal).IsValid())
			{
				CineCameraInternal = CameraController.Instance.SpawnCineCamera();
			}
			return CineCameraInternal;
		}
	}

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
		CineCameraInternal = CameraController.Instance.SpawnCineCamera();
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		return true;
	}

	protected void OnWorldDone()
	{
		CineCameraInternal = CameraController.Instance.SpawnCineCamera();
		if (CameraModelInstanceInternal.CameraMode == ECustomCameraMode.Sequence)
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)CineCameraInternal, "SequenceCamera.OnWorldDone", 0f, (EViewTargetBlendFunction)0, 0f, false, false, CameraModelInstanceInternal.CameraName);
		}
	}

	protected void OnClearWorld()
	{
		if (CineCameraInternal != null)
		{
			ActorSystem.Instance.Put("SequenceCameraDisplayComponent.OnClearWorld", (AActor)(object)CineCameraInternal, (TClearFunction)null);
			CineCameraInternal = null;
		}
	}

	protected override bool OnClear()
	{
		if (CineCameraInternal != null)
		{
			ActorSystem.Instance.Put("SequenceCameraDisplayComponent.OnClearWorld", (AActor)(object)CineCameraInternal, (TClearFunction)null);
			CineCameraInternal = null;
		}
		if (EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		}
		if (EventSystem.Instance.Has(EEventName.ClearWorld, OnClearWorld))
		{
			EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		}
		return true;
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		BP_CineCamera_C? cineCameraInternal = CineCameraInternal;
		if (cineCameraInternal != null && ((UnrealObject)cineCameraInternal).IsValid())
		{
			((AActor)CineCameraInternal).CustomTimeDilation = timeDilation;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SequenceCameraDisplayComponent sequenceCameraDisplayComponent = (SequenceCameraDisplayComponent)(object)componentTemplate;
		if (sequenceCameraDisplayComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (sequenceCameraDisplayComponent.CineCameraInternal == null)
		{
			CineCameraInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CineCameraInternal), "CineCameraInternal"))
		{
			return false;
		}
		return true;
	}
}
