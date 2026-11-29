using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class WidgetCameraDisplayComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	public BP_CineCamera_C? CineCamera { get; private set; }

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
		bool result = RefreshCineCamera();
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnUiManagerClearAsync, (Action)OnUiManagerClearAsync);
		return result;
	}

	private void OnWorldDone()
	{
		if (RefreshCineCamera() && CameraModelInstanceInternal.CameraMode == ECustomCameraMode.Widget)
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)CineCamera, "WidgetCamera.OnWorldDone", 0f, (EViewTargetBlendFunction)0, 0f, false, false, CameraModelInstanceInternal.CameraName);
		}
	}

	public bool RefreshCineCamera()
	{
		BP_CineCamera_C? cineCamera = CineCamera;
		if (cineCamera != null && ((UnrealObject)cineCamera).IsValid())
		{
			return true;
		}
		CineCamera = CameraController.Instance.SpawnCineCamera();
		BP_CineCamera_C? cineCamera2 = CineCamera;
		if (cineCamera2 == null)
		{
			return false;
		}
		return ((UnrealObject)cineCamera2).IsValid();
	}

	private void OnUiManagerClearAsync()
	{
		if (CineCamera != null)
		{
			ActorSystem.Instance.Put("WidgetCameraDisplayComponent.OnUiManagerClearAsync", (AActor)(object)CineCamera, (TClearFunction)null);
			CineCamera = null;
		}
	}

	protected override bool OnClear()
	{
		if (CineCamera != null)
		{
			ActorSystem.Instance.Put("WidgetCameraDisplayComponent.OnClear", (AActor)(object)CineCamera, (TClearFunction)null);
			CineCamera = null;
		}
		if (EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		}
		if (EventSystem.Instance.Has(EEventName.OnUiManagerClearAsync, OnUiManagerClearAsync))
		{
			EventSystem.Instance.Remove(EEventName.OnUiManagerClearAsync, (Action)OnUiManagerClearAsync);
		}
		CameraModelInstanceInternal = null;
		return true;
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		BP_CineCamera_C? cineCamera = CineCamera;
		if (cineCamera != null && ((UnrealObject)cineCamera).IsValid())
		{
			((AActor)CineCamera).CustomTimeDilation = timeDilation;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		WidgetCameraDisplayComponent widgetCameraDisplayComponent = (WidgetCameraDisplayComponent)(object)componentTemplate;
		if (widgetCameraDisplayComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (widgetCameraDisplayComponent.CineCamera == null)
		{
			CineCamera = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CineCamera), "CineCamera"))
		{
			return false;
		}
		return true;
	}
}
