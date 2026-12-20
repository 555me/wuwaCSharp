using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.UiComponent;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraLogicComponent : UiCameraComponent
{
	private float GamepadInputRate;

	private float MobileRotateInputRate;

	private float MobileZoomInputRate;

	private float SensitivityYaw;

	private float SensitivityPitch;

	private float SensitivityZoom;

	private float MinArmLength;

	private float MaxArmLength;

	private float PitchLimitMin;

	private float PitchLimitMax;

	private float YawLimitMin;

	private float YawLimitMax;

	private float CameraRelativeHeightLimitMin;

	private float CameraMaxAperture;

	private float CameraMinAperture;

	private float CameraFloatMaxOffset;

	private float CameraFloatMinOffset;

	private float CameraFloatMaxArmLength;

	private float CameraFloatMinArmLength;

	private float DefaultArmLength;

	private float RequestedArmLength;

	private float ArmHeight;

	private FVectorDouble TargetLocation;

	private FRotator DefaultArmOffsetRotation;

	private readonly Vector2D ReflectionScreenPosition = Vector2D.Create();

	private bool InputConfigInitialized;

	private bool DynamicCameraInitialized;

	private bool KeepFloorReflection;

	private int CachedReflectionRoleId = -1;

	private bool CachedIsAlwaysReflectionRole;

	private int StateVersion;

	public FVectorDouble SourceLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FVectorDouble DesiredLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FRotator DesiredRotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float DesiredArmLength { get; private set; }

	public FVectorDouble DesiredArmOffsetLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FRotator DesiredArmOffsetRotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool DesiredArmCollisionTest { get; private set; }

	public float DesiredFieldOfView { get; private set; }

	public float DesiredFocalDistance { get; private set; }

	public float DesiredAperture { get; private set; }

	public float DesiredFocalRegion { get; private set; }

	public float DesiredPostProcessBlendWeight { get; private set; }

	public bool NeedFloorReflection { get; private set; }

	public void InitDataByConfig(SUiRoleCameraSetting config)
	{
		GamepadInputRate = config.倍化手柄输入倍率;
		MobileRotateInputRate = config.移动端旋转输入倍率;
		MobileZoomInputRate = config.移动端缩放输入倍率;
		SensitivityYaw = config.镜头Yaw灵敏度系数;
		SensitivityPitch = config.镜头Pitch灵敏度系数;
		SensitivityZoom = config.镜头缩放灵敏度系数;
		MinArmLength = config.最小臂长;
		MaxArmLength = config.最大臂长;
		PitchLimitMin = config.Pitch限制Min;
		PitchLimitMax = config.Pitch限制Max;
		YawLimitMin = config.Yaw限制Min;
		YawLimitMax = config.Yaw限制Max;
		CameraRelativeHeightLimitMin = config.相机相对角色的最低高度;
		CameraMaxAperture = config.最大臂长时的光圈;
		CameraMinAperture = config.最小臂长时的光圈;
		InputConfigInitialized = true;
	}

	public void SetNeedFloorReflection(bool state)
	{
		NeedFloorReflection = state;
	}

	public void SetKeepFloorReflection(bool state)
	{
		if (KeepFloorReflection != state)
		{
			KeepFloorReflection = state;
			RefreshFloorReflection();
		}
	}

	public override void Clear()
	{
		SetKeepFloorReflection(state: false);
	}

	public void UpdateData(FVector sourceLocation, float cameraFloatMaxOffset, float cameraFloatMinOffset, float cameraFloatMaxArmLength, float cameraFloatMinArmLength)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateData(UKismetMathLibrary.Conv_VectorToVectorDouble(sourceLocation), cameraFloatMaxOffset, cameraFloatMinOffset, cameraFloatMaxArmLength, cameraFloatMinArmLength);
	}

	public void UpdateData(FVectorDouble sourceLocation, float cameraFloatMaxOffset, float cameraFloatMinOffset, float cameraFloatMaxArmLength, float cameraFloatMinArmLength)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		SourceLocation = sourceLocation;
		DefaultArmOffsetRotation = DesiredArmOffsetRotation;
		DefaultArmLength = DesiredArmLength;
		RequestedArmLength = DesiredArmLength;
		CameraFloatMaxOffset = cameraFloatMaxOffset;
		CameraFloatMinOffset = cameraFloatMinOffset;
		CameraFloatMaxArmLength = cameraFloatMaxArmLength;
		CameraFloatMinArmLength = cameraFloatMinArmLength;
		double num = Math.Sqrt(Math.Pow(SourceLocation.X - TargetLocation.X, 2.0) + Math.Pow(SourceLocation.Y - TargetLocation.Y, 2.0));
		float num2 = WrapAngle(DesiredArmOffsetRotation.Pitch);
		double num3 = TargetLocation.Z + num * Math.Tan((double)num2 * Math.PI / 180.0);
		ArmHeight = Convert.ToSingle(num3 - SourceLocation.Z - (double)CameraRelativeHeightLimitMin);
		DynamicCameraInitialized = true;
		RefreshDynamicCameraState();
		MarkOutputChanged();
	}

	public void ApplyInput(float yaw, float pitch, float zoom, float deltaTime)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		if (InputConfigInitialized && (!MathUtils.Instance.IsNearlyZero((double)yaw, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)pitch, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)zoom, (double?)null)))
		{
			float num = deltaTime * (float)TimeUtil.Instance.InverseMillisecond;
			if (Info.Instance.IsInGamepad())
			{
				yaw *= GamepadInputRate;
				pitch *= GamepadInputRate;
			}
			else if (Info.Instance.IsInTouch())
			{
				yaw *= MobileRotateInputRate;
				pitch *= MobileRotateInputRate;
				zoom *= MobileZoomInputRate;
			}
			DesiredArmOffsetRotation = new FRotator(MathUtils.Instance.Clamp(DesiredArmOffsetRotation.Pitch + pitch * SensitivityPitch * num, PitchLimitMin, PitchLimitMax), ClampYaw(DesiredArmOffsetRotation.Yaw + yaw * SensitivityYaw * num), DesiredArmOffsetRotation.Roll);
			RequestedArmLength = MathUtils.Instance.Clamp(RequestedArmLength + zoom * SensitivityZoom * num, MinArmLength, MaxArmLength);
			RefreshDynamicCameraState();
			MarkOutputChanged();
		}
	}

	internal void ResetForNewHandle()
	{
		DynamicCameraInitialized = false;
		NeedFloorReflection = false;
	}

	public void SetArmLength(float armLength)
	{
		RequestedArmLength = armLength;
		RefreshDynamicCameraState();
		MarkOutputChanged();
	}

	public void SetLocation(FVectorDouble location)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		TargetLocation = location;
		DesiredLocation = location;
		MarkOutputChanged();
	}

	public void SetRotation(FRotator rotation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DesiredRotation = rotation;
		MarkOutputChanged();
	}

	public void SetArmRotationByDefaultCamera()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DesiredArmOffsetRotation = DefaultArmOffsetRotation;
		MarkOutputChanged();
	}

	public int GetStateVersion()
	{
		return StateVersion;
	}

	public override void Apply(UiCameraHandleData data)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		DynamicCameraInitialized = false;
		TargetLocation = data.GetTargetLocation();
		DesiredLocation = TargetLocation;
		DesiredRotation = data.GetTargetRotation();
		DesiredArmLength = data.GetTargetArmLength();
		RequestedArmLength = DesiredArmLength;
		DesiredArmOffsetLocation = data.GetTargetArmOffsetLocation();
		DesiredArmOffsetRotation = data.GetTargetArmOffsetRotation();
		DesiredArmCollisionTest = data.GetTargetArmCollisionTest();
		DesiredFieldOfView = data.GetTargetFieldOfView();
		DesiredFocalDistance = data.GetTargetFocalDistance();
		DesiredAperture = data.GetTargetAperture();
		DesiredFocalRegion = data.GetTargetFocalRegion();
		DesiredPostProcessBlendWeight = data.GetTargetPostProcessBlendWeight();
		MarkOutputChanged();
	}

	public override void Tick(float deltaTime)
	{
		RefreshDynamicFieldOfView();
		RefreshFloorReflection();
	}

	private void RefreshDynamicFieldOfView()
	{
		if (Mode.GetComponent<UiCameraBlendComponent>().IsBlending && Mode.TryGetLastAppliedData() is UiCameraReplaceActorHandleData uiCameraReplaceActorHandleData)
		{
			float desiredFieldOfView = DesiredFieldOfView;
			uiCameraReplaceActorHandleData.RefreshDynamicFieldOfView();
			float targetFieldOfView = uiCameraReplaceActorHandleData.GetTargetFieldOfView();
			if (!MathUtils.Instance.IsNearlyEqual((double)desiredFieldOfView, (double)targetFieldOfView, (double?)9.999999747378752E-05))
			{
				DesiredFieldOfView = targetFieldOfView;
				MarkOutputChanged();
			}
		}
	}

	private void MarkOutputChanged()
	{
		StateVersion++;
	}

	private float ClampYaw(float yaw)
	{
		yaw %= 360f;
		yaw = ((yaw > 180f) ? (yaw - 360f) : yaw);
		if (!(Math.Abs(YawLimitMin) + Math.Abs(YawLimitMax) < 360f))
		{
			return yaw;
		}
		return MathUtils.Instance.Clamp(yaw, YawLimitMin, YawLimitMax);
	}

	private void RefreshDynamicCameraState()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		if (!InputConfigInitialized)
		{
			DesiredArmLength = RequestedArmLength;
			return;
		}
		DesiredArmLength = MathUtils.Instance.Clamp(RequestedArmLength, MinArmLength, MaxArmLength);
		if (DynamicCameraInitialized)
		{
			float num = WrapAngle(DesiredArmOffsetRotation.Pitch);
			if (num > 0f && !MathUtils.Instance.IsNearlyZero((double)num, (double?)null))
			{
				float num2 = Convert.ToSingle(Math.Abs((double)ArmHeight / Math.Sin((double)num * Math.PI / 180.0)));
				num2 = MathUtils.Instance.Clamp(num2, MinArmLength, MaxArmLength);
				DesiredArmLength = MathUtils.Instance.Clamp(DesiredArmLength, MinArmLength, num2);
			}
			float num3 = ((DesiredArmLength < DefaultArmLength) ? MathUtils.Instance.RangeClamp(DesiredArmLength, CameraFloatMinArmLength, DefaultArmLength, CameraFloatMinOffset, 0f) : MathUtils.Instance.RangeClamp(DesiredArmLength, DefaultArmLength, CameraFloatMaxArmLength, 0f, CameraFloatMaxOffset));
			FVectorDouble targetLocation = TargetLocation;
			targetLocation.Z = Math.Max(TargetLocation.Z + (double)num3, SourceLocation.Z + (double)CameraRelativeHeightLimitMin);
			DesiredLocation = targetLocation;
			DesiredAperture = MathUtils.Instance.RangeClamp(DesiredArmLength, CameraFloatMinArmLength, CameraFloatMaxArmLength, CameraMinAperture, CameraMaxAperture);
		}
	}

	private void RefreshFloorReflection()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!Owner.IsEntered)
		{
			return;
		}
		if (KeepFloorReflection)
		{
			UiSceneUtils.SetSceneFloorReflection(isShow: true, isForce: false);
		}
		else
		{
			if (!NeedFloorReflection)
			{
				return;
			}
			if (IsAlwaysReflectionRoleShowing())
			{
				UiSceneUtils.SetSceneFloorReflection(isShow: true, isForce: false);
				return;
			}
			FVectorDouble sourceLocation = SourceLocation;
			sourceLocation.Z += 30.0;
			bool flag = HudUnitUtils.PositionUtil.ProjectWorldToScreen(sourceLocation, ReflectionScreenPosition);
			if (flag)
			{
				UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
				flag = uiRootItem != null && Math.Abs(ReflectionScreenPosition.X) <= (double)(uiRootItem.GetWidth() / 2f) && Math.Abs(ReflectionScreenPosition.Y) <= (double)(uiRootItem.GetHeight() / 2f);
			}
			UiSceneUtils.SetSceneFloorReflection(flag, isForce: false);
		}
	}

	private bool IsAlwaysReflectionRoleShowing()
	{
		if (!UiSceneManager.Instance.HasRoleSystemRoleActor())
		{
			return false;
		}
		UiModelBase uiModelBase = UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model;
		UiModelDataComponent uiModelDataComponent = uiModelBase?.GetComponent<UiModelDataComponent>();
		if (uiModelDataComponent == null)
		{
			return false;
		}
		if (!((uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.IsLoading) ? (uiModelDataComponent.GetLoadingVisible() != false) : uiModelDataComponent.GetVisible()))
		{
			return false;
		}
		int num = uiModelBase.GetComponent<UiRoleDataComponent>()?.RoleConfigId ?? 0;
		if (num != CachedReflectionRoleId)
		{
			CachedReflectionRoleId = num;
			CachedIsAlwaysReflectionRole = UiRoleUtils.IsAlwaysEnableReflectionRole(num);
		}
		return CachedIsAlwaysReflectionRole;
	}

	private static float WrapAngle(float angle)
	{
		angle %= 360f;
		if (!(angle > 180f))
		{
			return angle;
		}
		return angle - 360f;
	}
}
