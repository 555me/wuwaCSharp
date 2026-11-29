using System;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameAssemblyCameraHandle : UiCameraHandleData
{
	private readonly ACameraActor SceneCamera;

	internal DiceGameAssemblyCameraHandle(ACameraActor sceneCamera, int viewId)
	{
		SceneCamera = sceneCamera;
		Initialize("DiceGameAssemblyScene", EUiViewName.DiceGameAssemblyView.ToString());
		SetViewId(viewId);
	}

	public override bool Refresh(UiCameraModel model)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		ResetCameraData();
		UCameraComponent val = (((UnrealObject)SceneCamera).IsValid() ? SceneCamera.CameraComponent : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		Location = ((AActor)SceneCamera).D_K2_GetActorLocation();
		Rotation = ((AActor)SceneCamera).K2_GetActorRotation();
		FieldOfView = val.FieldOfView;
		PostProcessBlendWeight = val.PostProcessBlendWeight;
		UCineCameraComponent val2 = (UCineCameraComponent)(object)((val is UCineCameraComponent) ? val : null);
		if (val2 != null)
		{
			FocalDistance = val2.FocusSettings.ManualFocusDistance;
			Aperture = val2.CurrentAperture;
			FocalRegion = val2.CurrentFocalRegion;
		}
		else
		{
			FocalDistance = val.PostProcessSettings.DepthOfFieldFocalDistance;
			Aperture = Math.Max(1f, val.PostProcessSettings.DepthOfFieldFstop);
		}
		return true;
	}
}
