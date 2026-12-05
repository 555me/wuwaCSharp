using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraEmptyHandleData : UiCameraHandleData
{
	public UiCameraEmptyHandleData()
	{
		SkipApply = true;
	}

	public override bool Refresh(UiCameraModel model)
	{
		ResetCameraData();
		CameraSettings = UiCameraConfig.Instance.GetUiCameraAnimationConfig(GetHandleName());
		TargetType = EUiCameraAnimationTargetType.None;
		return (UnrealScriptStructProxy)(object)CameraSettings != (UnrealScriptStructProxy)null;
	}
}
