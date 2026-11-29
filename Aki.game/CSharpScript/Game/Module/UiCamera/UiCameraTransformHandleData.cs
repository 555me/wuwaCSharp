using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraTransformHandleData : UiCameraActorTagHandleData
{
	private Nullable Transform;

	internal void SetTransform(Nullable transform)
	{
		Transform = transform;
	}

	public override bool Refresh(UiCameraModel model)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (!Transform.HasValue || !Transform.HasValue)
		{
			return base.Refresh(model);
		}
		if (!RefreshConfigData(model) || (UnrealScriptStructProxy)(object)CameraSettings == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		RefreshCommonCameraData(CameraSettings);
		ACineCameraActor val = FindReplaceCameraActor();
		if (val != null && ((UnrealObject)val).IsValid() && !RefreshReplaceCameraData(val))
		{
			return false;
		}
		FTransformDouble value = Transform.Value;
		Location = value.GetLocation();
		value = Transform.Value;
		FQuat rotation = value.GetRotation();
		Rotation = rotation.Rotator();
		return true;
	}
}
