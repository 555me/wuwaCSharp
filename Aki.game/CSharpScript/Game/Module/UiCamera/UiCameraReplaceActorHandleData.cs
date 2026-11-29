using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraReplaceActorHandleData : UiCameraConfigHandleData
{
	private ACineCameraActor? ReplaceCameraActor;

	private UCineCameraComponent? ReplaceCameraComponent;

	internal void SetReplaceCameraActor(ACineCameraActor replaceCameraActor)
	{
		ReplaceCameraActor = replaceCameraActor;
	}

	public ACineCameraActor? GetReplaceCameraActor()
	{
		return ReplaceCameraActor;
	}

	public UCineCameraComponent? GetReplaceCameraComponent()
	{
		return ReplaceCameraComponent;
	}

	public override bool Refresh(UiCameraModel model)
	{
		if (!RefreshConfigData(model))
		{
			return false;
		}
		return RefreshReplaceCameraData(ReplaceCameraActor);
	}

	protected bool RefreshReplaceCameraData(ACineCameraActor? replaceCameraActor)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		ReplaceCameraActor = replaceCameraActor;
		ACineCameraActor? replaceCameraActor2 = ReplaceCameraActor;
		ReplaceCameraComponent = ((replaceCameraActor2 != null) ? replaceCameraActor2.GetCineCameraComponent() : null);
		if (!((UnrealScriptStructProxy)(object)CameraSettings == (UnrealScriptStructProxy)null))
		{
			ACineCameraActor? replaceCameraActor3 = ReplaceCameraActor;
			if (replaceCameraActor3 != null && ((UnrealObject)replaceCameraActor3).IsValid())
			{
				UCineCameraComponent? replaceCameraComponent = ReplaceCameraComponent;
				if (replaceCameraComponent != null && ((UnrealObject)replaceCameraComponent).IsValid())
				{
					RefreshCommonCameraData(CameraSettings);
					int num;
					if (CameraSettings.bTargetActorAsCenter)
					{
						AActor? targetActor = GetTargetActor();
						num = ((targetActor != null && ((UnrealObject)targetActor).IsValid()) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
					bool flag = (byte)num != 0;
					FVectorDouble val = ((AActor)ReplaceCameraActor).D_K2_GetActorLocation();
					FRotator val2 = ((AActor)ReplaceCameraActor).K2_GetActorRotation();
					FVectorDouble val3 = (Location = (flag ? CalculateCameraCenterLocation(GetTargetActor().D_K2_GetActorLocation(), val, val2) : val));
					Rotation = (flag ? FRotator.ZeroRotator : val2);
					float armLength;
					if (!flag)
					{
						armLength = 0f;
					}
					else
					{
						FVectorDouble val5 = GetTargetActor().D_K2_GetActorLocation();
						FVector val6 = FVectorDouble.op_Implicit(ref val5);
						FVector val7 = FVectorDouble.op_Implicit(ref val);
						armLength = FVector.Dist2D(ref val6, ref val7);
					}
					ArmLength = armLength;
					ArmOffsetLocation = FVectorDouble.ZeroVector;
					ArmOffsetRotation = (flag ? UKismetMathLibrary.D_FindLookAtRotation(ref val, ref val3) : CameraSettings.ArmOffsetRotation);
					ArmCollisionTest = false;
					FieldOfView = ((UCameraComponent)ReplaceCameraComponent).FieldOfView;
					RefreshDynamicFieldOfView();
					if (CameraSettings.IsDynamicFov)
					{
						Vector2D viewportSize = UiLayer.Instance.GetViewportSize();
						int value = 0;
						int value2 = 0;
						TsCharacterController characterController = Global.CharacterController;
						if (characterController != null)
						{
							((APlayerController)characterController).GetViewportSize(ref value, ref value2);
						}
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray13<(string, object)> buffer = default;
						buffer[0] = ("HandleData", ToString());
						buffer[1] = ("ReplaceCameraActor", ((UnrealUObject)ReplaceCameraActor).GetName());
						buffer[2] = ("ReplaceCameraTag", CameraSettings.ReplaceCameraTag);
						buffer[3] = ("SourceFieldOfView", ((UCameraComponent)ReplaceCameraComponent).FieldOfView);
						buffer[4] = ("BaseAspectRatio", ((UCameraComponent)ReplaceCameraComponent).AspectRatio);
						buffer[5] = ("FilmbackAspectRatio", ReplaceCameraComponent.Filmback.SensorAspectRatio);
						buffer[6] = ("SourceFocalLength", ReplaceCameraComponent.CurrentFocalLength);
						buffer[7] = ("DynamicBaseResolution", CameraSettings.DynamicBaseResolution);
						buffer[8] = ("ConfigFieldOfView", CameraSettings.CameraFieldOfView);
						buffer[9] = ("ConfigAperture", CameraSettings.Aperture);
						buffer[10] = ("UiViewportSize", viewportSize);
						buffer[11] = ("GameViewportSize", $"{value}x{value2}");
						buffer[12] = ("TargetFieldOfView", FieldOfView);
						instance.Info((ELogModule)69, (ELogAuthor)59, "刷新替换相机动态FOV", (ReadOnlySpan<(string, object)>)buffer);
					}
					FocalDistance = ReplaceCameraComponent.FocusSettings.ManualFocusDistance;
					Aperture = ReplaceCameraComponent.CurrentAperture;
					FocalRegion = ReplaceCameraComponent.CurrentFocalRegion;
					PostProcessBlendWeight = ((UCameraComponent)ReplaceCameraComponent).PostProcessBlendWeight;
					return true;
				}
			}
		}
		return false;
	}

	internal void RefreshDynamicFieldOfView()
	{
		bool num = CameraSettings?.IsDynamicFov ?? false;
		UCineCameraComponent? replaceCameraComponent = ReplaceCameraComponent;
		bool flag = replaceCameraComponent != null && ((UnrealObject)replaceCameraComponent).IsValid();
		if (num && flag)
		{
			FieldOfView = CalculateDynamicFieldOfView(((UCameraComponent)ReplaceCameraComponent).FieldOfView, ((UCameraComponent)ReplaceCameraComponent).AspectRatio);
		}
	}

	private static FVectorDouble CalculateCameraCenterLocation(FVectorDouble targetActorLocation, FVectorDouble cameraLocation, FRotator cameraRotation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		FVector val = FVectorDouble.op_Implicit(ref targetActorLocation);
		FVector val2 = FVectorDouble.op_Implicit(ref cameraLocation);
		float num = FVector.Dist2D(ref val, ref val2);
		float num2 = MathCommon.WrapAngle(cameraRotation.Pitch);
		double num3 = cameraLocation.Z + (double)(num * MathF.Tan(MathCommon.DegreeToRadian(num2)));
		return new FVectorDouble(targetActorLocation.X, targetActorLocation.Y, num3);
	}

	private static float CalculateDynamicFieldOfView(float fieldOfView, float baseAspectRatio)
	{
		Vector2D viewportSize = UiLayer.Instance.GetViewportSize();
		if (viewportSize.Y <= 0.0)
		{
			return fieldOfView;
		}
		float num = (float)(viewportSize.X / viewportSize.Y);
		float num2 = MathCommon.DegreeToRadian(fieldOfView);
		return MathF.Max(MathCommon.RadianToDegree(MathF.Atan(baseAspectRatio / num * MathF.Tan(num2 / 2f)) * 2f), fieldOfView);
	}
}
