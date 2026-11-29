using System;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Debug)]
public class PhotoCameraDebugComponent : PhotoCameraComponentBase
{
	private const float POINT_RADIUS = 8f;

	private const int SPHERE_SEGMENTS = 12;

	private const float DRAW_DURATION = 0f;

	private const float LINE_THICKNESS = 1f;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor PivotColor = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor DesiredColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor WorldColor = new FLinearColor(1f, 0f, 0f, 1f);

	private readonly FVectorDouble PivotVector = new FVectorDouble();

	private readonly FVectorDouble DesiredVector = new FVectorDouble();

	private readonly FVectorDouble WorldVector = new FVectorDouble();

	protected override void OnTick(float deltaTime)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (Host.IsDebugEnable)
		{
			UWorld world = GlobalData.World;
			if (world != null)
			{
				VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
				FVectorDouble pivotVector = PivotVector;
				FVectorDouble desiredVector = DesiredVector;
				FVectorDouble worldVector = WorldVector;
				pivotVector.X = virtualCamera.CameraCenter.X;
				pivotVector.Y = virtualCamera.CameraCenter.Y;
				pivotVector.Z = virtualCamera.CameraCenter.Z;
				desiredVector.X = virtualCamera.DesiredWorldLocation.X;
				desiredVector.Y = virtualCamera.DesiredWorldLocation.Y;
				desiredVector.Z = virtualCamera.DesiredWorldLocation.Z;
				worldVector.X = virtualCamera.WorldLocation.X;
				worldVector.Y = virtualCamera.WorldLocation.Y;
				worldVector.Z = virtualCamera.WorldLocation.Z;
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, pivotVector, 8f, 12, (Nullable)PivotColor, 0f, 1f);
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, desiredVector, 8f, 12, (Nullable)DesiredColor, 0f, 1f);
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, worldVector, 8f, 12, (Nullable)WorldColor, 0f, 1f);
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, pivotVector, desiredVector, DesiredColor, 0f, 1f);
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, pivotVector, worldVector, WorldColor, 0f, 1f);
			}
		}
	}

	public PhotoCameraDebugComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}

	static PhotoCameraDebugComponent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
	}
}
