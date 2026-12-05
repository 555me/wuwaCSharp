using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraInputBindingData
{
	public UUIDraggableComponent DragComponent { get; set; }

	public SUiRoleCameraSetting CameraSettingConfig { get; set; }

	public SUiRoleCameraOffsetSetting? CameraOffsetConfig { get; set; }

	public FVector SourceLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
