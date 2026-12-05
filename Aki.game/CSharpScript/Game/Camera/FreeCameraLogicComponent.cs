using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class FreeCameraLogicComponent : EntityComponent
{
	public enum ECameraState
	{
		None,
		Blending
	}

	public interface ICameraMoveData
	{
		float Distance { get; set; }

		bool IsMoveBySelf { get; set; }
	}

	public class CameraMoveDataImpl : ICameraMoveData
	{
		public float Distance { get; set; }

		public bool IsMoveBySelf { get; set; }
	}

	private const int YAW_MAX = 180;

	private const int PITCH_MAX = 90;

	private const int FOV_MIN = 0;

	private const int FOV_MAX = 170;

	private FreeCameraDisplayComponent? DisplayComponent;

	private readonly Vector InitLocation = Vector.Create();

	private readonly Rotator InitRotation = Rotator.Create();

	private float InitFov;

	private ECameraState CameraState;

	private float BlendTime;

	private float BlendElapsedTime;

	private CurveBase? BlendCurve;

	private Action? BlendFinishCallback;

	private readonly Rotator CameraRotation = Rotator.Create();

	private readonly Rotator StartCameraRotation = Rotator.Create();

	private readonly Rotator DesiredCameraRotation = Rotator.Create();

	private bool IsBlendFov;

	private float StartFov;

	private float DesiredFov;

	private float CurrentFov;

	private readonly Vector StartCameraLocation = Vector.Create();

	private readonly Vector DesiredCameraLocation = Vector.Create();

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Vector CameraForward = Vector.Create();

	private readonly Vector CameraRight = Vector.Create();

	private readonly Vector CameraUp = Vector.Create();

	private readonly Vector TempForwardVector = Vector.Create();

	private readonly Vector TempRightVector = Vector.Create();

	private readonly Vector TempUpVector = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator TempCameraRotation = Rotator.Create();

	private readonly Quat TempQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public Dictionary<TEnumAsByte<EFreeCameraLimit>, float> LimitConfigs = new Dictionary<TEnumAsByte<EFreeCameraLimit>, float>();

	private ACameraActor? CameraActor => DisplayComponent?.CameraActor;

	public override bool NeedInitInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnInit()
	{
		DisplayComponent = ((EntityComponent)this).Entity.GetComponent<FreeCameraDisplayComponent>();
		return true;
	}

	public void InitConfig(float[] configIdList)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsMobileInputModel();
		SFreeCamera sFreeCamera = null;
		foreach (float num in configIdList)
		{
			SFreeCamera dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SFreeCamera>(EDataTable.FreeCameraConfig, num.ToString());
			if (!((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null) && ((!flag && dataTableRowFromName.PC生效) || (flag && dataTableRowFromName.手机生效)))
			{
				sFreeCamera = dataTableRowFromName;
			}
		}
		if (!((UnrealScriptStructProxy)(object)sFreeCamera == (UnrealScriptStructProxy)null))
		{
			Vector initLocation = InitLocation;
			FVector 初始位置 = sFreeCamera.初始位置;
			initLocation.FromUeVector(ref 初始位置);
			Rotator initRotation = InitRotation;
			FRotator 初始旋转 = sFreeCamera.初始旋转;
			initRotation.FromUeRotator(ref 初始旋转);
			LimitConfigs = TMapToMap<EFreeCameraLimit>(sFreeCamera.限制);
			InitFov = sFreeCamera.初始FOV;
			ResetToInit();
		}
	}

	public void ResetToInit(float blendTime = 0f, CurveBase? blendCurve = null, Action? callback = null)
	{
		ApplyCameraBlend(InitLocation, InitRotation, 0f, blendTime, blendCurve, InitFov, callback);
	}

	public void ReceiveCameraInput(ICameraMoveData forwardData, ICameraMoveData rightData, ICameraMoveData upData, float deltaLookUp, float deltaTurn, float deltaFov, float blendTime = 0f, CurveBase? blendCurve = null, bool blendOnlyWhenExceedLimit = false)
	{
		HandleCameraInput(forwardData, rightData, upData, deltaLookUp, deltaTurn, deltaFov, blendTime, blendCurve, blendOnlyWhenExceedLimit);
	}

	public void HandleCameraInput(ICameraMoveData forwardData, ICameraMoveData rightData, ICameraMoveData upData, float lookUp, float turn, float deltaFov, float blendTime, CurveBase? blendCurve = null, bool blendOnlyWhenExceedLimit = false, Action? callback = null)
	{
		if (CameraState == ECameraState.Blending)
		{
			BlendFinish();
		}
		ACameraActor cameraActor = CameraActor;
		UCameraComponent val = ((cameraActor != null) ? cameraActor.CameraComponent : null);
		if (cameraActor == null || !((UnrealObject)cameraActor).IsValid() || val == null || !((UnrealObject)val).IsValid())
		{
			callback?.Invoke();
			return;
		}
		CameraRotation.Quaternion(TempQuat);
		if (forwardData.IsMoveBySelf)
		{
			TempQuat.RotateVector(Vector.ForwardVectorProxy, CameraForward);
		}
		else
		{
			TempCameraRotation.DeepCopy(CameraRotation);
			TempCameraRotation.Pitch = 0f;
			TempCameraRotation.Quaternion(TempQuat2);
			TempQuat2.RotateVector(Vector.ForwardVectorProxy, CameraForward);
		}
		if (rightData.IsMoveBySelf)
		{
			TempQuat.RotateVector(Vector.RightVectorProxy, CameraRight);
		}
		else
		{
			TempCameraRotation.DeepCopy(CameraRotation);
			TempCameraRotation.Roll = 0f;
			TempCameraRotation.Quaternion(TempQuat2);
			TempQuat2.RotateVector(Vector.RightVectorProxy, CameraRight);
		}
		if (upData.IsMoveBySelf)
		{
			TempQuat.RotateVector(Vector.UpVectorProxy, CameraUp);
		}
		else
		{
			TempCameraRotation.DeepCopy(CameraRotation);
			TempCameraRotation.Yaw = 0f;
			TempCameraRotation.Quaternion(TempQuat2);
			TempQuat2.RotateVector(Vector.UpVectorProxy, CameraUp);
		}
		CameraForward.Multiply((double)forwardData.Distance, TempForwardVector);
		CameraRight.Multiply((double)rightData.Distance, TempRightVector);
		CameraUp.Multiply((double)upData.Distance, TempUpVector);
		CameraLocation.Addition(TempForwardVector, DesiredCameraLocation);
		DesiredCameraLocation.Addition(TempRightVector, DesiredCameraLocation);
		DesiredCameraLocation.Addition(TempUpVector, DesiredCameraLocation);
		TempRotator.Set(lookUp, turn, 0f);
		TempRotator.AdditionEqual((IRotator)(object)CameraRotation);
		Rotator tempRotator = TempRotator;
		float num = CorrectFOV(CurrentFov - deltaFov);
		DesiredCameraRotation.DeepCopy(tempRotator);
		if (blendTime == 0f)
		{
			CorrectLocation(DesiredCameraLocation);
			CorrectRotation(tempRotator);
			CameraLocation.DeepCopy(DesiredCameraLocation);
			CameraRotation.DeepCopy(tempRotator);
			if (num > 0f)
			{
				val.FieldOfView = num;
				CurrentFov = num;
			}
			callback?.Invoke();
			return;
		}
		BlendTime = blendTime;
		BlendElapsedTime = 0f;
		if (blendCurve != null)
		{
			BlendCurve = blendCurve;
		}
		else
		{
			BlendCurve = CurveUtils.CreateCurve(ECurveType.Linear);
		}
		StartFov = val.FieldOfView;
		if (num > 0f)
		{
			DesiredFov = num;
			IsBlendFov = true;
		}
		bool flag = CorrectLocation(CameraLocation);
		CorrectRotation(CameraRotation);
		BlendFinishCallback = callback;
		StartCameraLocation.DeepCopy(CameraLocation);
		StartCameraRotation.DeepCopy(CameraRotation);
		CameraState = ((!blendOnlyWhenExceedLimit || (blendOnlyWhenExceedLimit & flag)) ? ECameraState.Blending : ECameraState.None);
	}

	public void ApplyCameraBlend(Vector lookAtPosition, Rotator? lookAtRotation, float forwardDistance, float blendTime, CurveBase? blendCurve = null, float fov = -1f, Action? callback = null)
	{
		if (CameraState == ECameraState.Blending)
		{
			BlendFinish();
		}
		ACameraActor cameraActor = CameraActor;
		UCameraComponent val = ((cameraActor != null) ? cameraActor.CameraComponent : null);
		if (cameraActor == null || !((UnrealObject)cameraActor).IsValid() || val == null || !((UnrealObject)val).IsValid())
		{
			callback?.Invoke();
			return;
		}
		CameraRotation.Quaternion(TempQuat);
		TempQuat.RotateVector(Vector.ForwardVectorProxy, CameraForward);
		TempQuat.RotateVector(Vector.RightVectorProxy, CameraRight);
		CameraForward.Multiply((double)(0f - forwardDistance), TempForwardVector);
		lookAtPosition.Addition(TempForwardVector, DesiredCameraLocation);
		DesiredCameraLocation.Addition(TempRightVector, DesiredCameraLocation);
		Rotator val2 = lookAtRotation;
		if (val2 == null)
		{
			val2 = InitRotation;
		}
		float num = ((fov > 0f) ? fov : InitFov);
		DesiredCameraRotation.DeepCopy(val2);
		if (blendTime == 0f)
		{
			CameraLocation.DeepCopy(DesiredCameraLocation);
			CameraRotation.DeepCopy(val2);
			if (num > 0f)
			{
				val.FieldOfView = num;
				CurrentFov = num;
			}
			callback?.Invoke();
			return;
		}
		BlendTime = blendTime;
		BlendElapsedTime = 0f;
		if (blendCurve != null)
		{
			BlendCurve = blendCurve;
		}
		else
		{
			BlendCurve = CurveUtils.CreateCurve(ECurveType.Linear);
		}
		StartFov = val.FieldOfView;
		if (num > 0f)
		{
			DesiredFov = num;
			IsBlendFov = true;
		}
		BlendFinishCallback = callback;
		StartCameraLocation.DeepCopy(CameraLocation);
		StartCameraRotation.DeepCopy(CameraRotation);
		CameraState = ECameraState.Blending;
	}

	private void BlendFinish()
	{
		DesiredFov = -1f;
		IsBlendFov = false;
		BlendTime = 0f;
		BlendElapsedTime = 0f;
		BlendCurve = null;
		CameraState = ECameraState.None;
		BlendFinishCallback?.Invoke();
		BlendFinishCallback = null;
	}

	protected override void OnAfterTick(float deltaTime)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ACameraActor cameraActor = CameraActor;
		UCameraComponent val = ((cameraActor != null) ? cameraActor.CameraComponent : null);
		if (cameraActor != null && ((UnrealObject)cameraActor).IsValid() && val != null && ((UnrealObject)val).IsValid())
		{
			if (IsBlendFov)
			{
				val.FieldOfView = CurrentFov;
			}
			float deltaSeconds = deltaTime * 0.001f;
			UpdateBlending(deltaSeconds);
			ACameraActor? cameraActor2 = CameraActor;
			if (cameraActor2 != null)
			{
				((AActor)cameraActor2).D_K2_SetActorLocationAndRotation(CameraLocation.ToUeVector(false), CameraRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, true);
			}
		}
	}

	private void UpdateBlending(float deltaSeconds)
	{
		if (CameraState == ECameraState.None)
		{
			return;
		}
		if (BlendElapsedTime >= BlendTime)
		{
			BlendFinish();
			return;
		}
		BlendElapsedTime += deltaSeconds;
		float currentValue = BlendCurve.GetCurrentValue(BlendElapsedTime / BlendTime);
		Vector.Lerp(StartCameraLocation, DesiredCameraLocation, (double)currentValue, CameraLocation);
		Rotator.Lerp(StartCameraRotation, DesiredCameraRotation, currentValue, CameraRotation);
		if (IsBlendFov)
		{
			CurrentFov = MathUtils.Instance.Lerp(StartFov, DesiredFov, currentValue);
		}
	}

	public static Dictionary<TEnumAsByte<T>, float> TMapToMap<T>(TMap<TEnumAsByte<T>, float> tMap) where T : Enum
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int num = tMap.Num();
		Dictionary<TEnumAsByte<T>, float> dictionary = new Dictionary<TEnumAsByte<T>, float>(num);
		if (num == 0)
		{
			return dictionary;
		}
		Enumerator<TEnumAsByte<T>, float> enumerator = tMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (key, value) = enumerator.Current;
				dictionary[key] = value;
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	protected bool CorrectLocation(Vector location)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界X轴偏移上界)))
		{
			double num = InitLocation.X + (double)LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界X轴偏移上界)];
			location.X = Math.Min(num, location.X);
			flag = flag || location.X == num;
		}
		if (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界X轴偏移下界)))
		{
			double num2 = InitLocation.X + (double)LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界X轴偏移下界)];
			location.X = Math.Max(num2, location.X);
			flag = flag || location.X == num2;
		}
		if (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Y轴偏移上界)))
		{
			double num3 = InitLocation.Y + (double)LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Y轴偏移上界)];
			location.Y = Math.Min(num3, location.Y);
			flag = flag || location.Y == num3;
		}
		if (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Y轴偏移下界)))
		{
			double num4 = InitLocation.Y + (double)LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Y轴偏移下界)];
			location.Y = Math.Max(num4, location.Y);
			flag = flag || location.Y == num4;
		}
		if (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Z轴偏移上界)))
		{
			double num5 = InitLocation.Z + (double)LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Z轴偏移上界)];
			location.Z = Math.Min(num5, location.Z);
			flag = flag || location.Z == num5;
		}
		if (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Z轴偏移下界)))
		{
			double num6 = InitLocation.Z + (double)LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.世界Z轴偏移下界)];
			location.Z = Math.Max(num6, location.Z);
			flag = flag || location.Z == num6;
		}
		return flag;
	}

	protected void CorrectRotation(Rotator Rotation)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		float num = (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Yaw限制Max)) ? MathUtils.Instance.WrapAngle(LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Yaw限制Max)]) : 180f);
		float num2 = (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Yaw限制Min)) ? MathUtils.Instance.WrapAngle(LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Yaw限制Min)]) : (-180f));
		Rotation.Yaw = MathUtils.Instance.Clamp(Rotation.Yaw, num2, num);
		float num3 = (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Pitch限制Max)) ? MathUtils.Instance.WrapAngle(LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Pitch限制Max)]) : 90f);
		float num4 = (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Pitch限制Min)) ? MathUtils.Instance.WrapAngle(LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.Pitch限制Min)]) : (-90f));
		Rotation.Pitch = MathUtils.Instance.Clamp(Rotation.Pitch, num4, num3);
	}

	protected float CorrectFOV(float FoV)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		float num = (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.最小FOV)) ? LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.最小FOV)] : 0f);
		float num2 = (LimitConfigs.ContainsKey(TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.最大FOV)) ? LimitConfigs[TEnumAsByte<EFreeCameraLimit>.op_Implicit(EFreeCameraLimit.最大FOV)] : 170f);
		return MathUtils.Instance.Clamp(FoV, num, num2);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		FreeCameraLogicComponent freeCameraLogicComponent = (FreeCameraLogicComponent)(object)componentTemplate;
		if (freeCameraLogicComponent.DisplayComponent == null)
		{
			DisplayComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisplayComponent), "DisplayComponent"))
		{
			return false;
		}
		if (freeCameraLogicComponent.InitLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InitLocation), "InitLocation"))
		{
			return false;
		}
		if (freeCameraLogicComponent.InitRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InitRotation), "InitRotation"))
		{
			return false;
		}
		InitFov = freeCameraLogicComponent.InitFov;
		CameraState = freeCameraLogicComponent.CameraState;
		BlendTime = freeCameraLogicComponent.BlendTime;
		BlendElapsedTime = freeCameraLogicComponent.BlendElapsedTime;
		if (freeCameraLogicComponent.BlendCurve == null)
		{
			BlendCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BlendCurve), "BlendCurve"))
		{
			return false;
		}
		if (freeCameraLogicComponent.BlendFinishCallback == null)
		{
			BlendFinishCallback = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BlendFinishCallback), "BlendFinishCallback"))
		{
			return false;
		}
		if (freeCameraLogicComponent.CameraRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraRotation), "CameraRotation"))
		{
			return false;
		}
		if (freeCameraLogicComponent.StartCameraRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartCameraRotation), "StartCameraRotation"))
		{
			return false;
		}
		if (freeCameraLogicComponent.DesiredCameraRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DesiredCameraRotation), "DesiredCameraRotation"))
		{
			return false;
		}
		IsBlendFov = freeCameraLogicComponent.IsBlendFov;
		StartFov = freeCameraLogicComponent.StartFov;
		DesiredFov = freeCameraLogicComponent.DesiredFov;
		CurrentFov = freeCameraLogicComponent.CurrentFov;
		if (freeCameraLogicComponent.StartCameraLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartCameraLocation), "StartCameraLocation"))
		{
			return false;
		}
		if (freeCameraLogicComponent.DesiredCameraLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DesiredCameraLocation), "DesiredCameraLocation"))
		{
			return false;
		}
		if (freeCameraLogicComponent.CameraLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraLocation), "CameraLocation"))
		{
			return false;
		}
		if (freeCameraLogicComponent.CameraForward != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraForward), "CameraForward"))
		{
			return false;
		}
		if (freeCameraLogicComponent.CameraRight != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraRight), "CameraRight"))
		{
			return false;
		}
		if (freeCameraLogicComponent.CameraUp != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraUp), "CameraUp"))
		{
			return false;
		}
		if (freeCameraLogicComponent.TempForwardVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempForwardVector), "TempForwardVector"))
		{
			return false;
		}
		if (freeCameraLogicComponent.TempRightVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRightVector), "TempRightVector"))
		{
			return false;
		}
		if (freeCameraLogicComponent.TempUpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempUpVector), "TempUpVector"))
		{
			return false;
		}
		if (freeCameraLogicComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		if (freeCameraLogicComponent.TempQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempQuat), "TempQuat"))
		{
			return false;
		}
		if (freeCameraLogicComponent.TempCameraRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempCameraRotation), "TempCameraRotation"))
		{
			return false;
		}
		if (freeCameraLogicComponent.TempQuat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempQuat2), "TempQuat2"))
		{
			return false;
		}
		if (freeCameraLogicComponent.LimitConfigs == null)
		{
			LimitConfigs = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LimitConfigs), "LimitConfigs"))
		{
			return false;
		}
		return true;
	}
}
