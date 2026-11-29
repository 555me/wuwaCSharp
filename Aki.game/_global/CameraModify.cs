using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

public class CameraModify
{
	public string Name;

	public float ArmLength;

	public float ArmLengthAdditional;

	public Rotator ArmRotation;

	public Rotator ArmRotationAdditional;

	public float CameraFov;

	public Vector CameraOffset;

	public Vector CameraOffsetAdditional;

	public bool IsLockInput;

	public bool IsModifiedArmLength;

	public bool IsModifiedArmRotation;

	public bool IsModifiedArmRotationPitch;

	public bool IsModifiedArmRotationRoll;

	public bool IsModifiedArmRotationYaw;

	public bool IsModifiedCameraFov;

	public bool IsModifiedCameraOffset;

	public bool IsModifiedCameraOffsetX;

	public bool IsModifiedCameraOffsetY;

	public bool IsModifiedCameraOffsetZ;

	public bool IsModifiedCameraLens;

	public bool OverrideCameraInput;

	public bool ResetFinalArmLength;

	public bool IsResetFinalArmLengthToSpecificValue;

	public float ResetFinalArmLengthToSpecificValue;

	public bool IsResetFinalArmLengthToDynamicValue;

	public List<ResetFinalArmLengthToDynamicValueData> ResetFinalArmLengthToDynamicValueList = new List<ResetFinalArmLengthToDynamicValueData>();

	public bool ResetFinalArmRotation;

	public bool IsResetFinalArmRotationToSpecificPitch;

	public float ResetFinalArmRotationToSpecificPitch;

	public bool IsResetFinalArmRotationToSpecificYaw;

	public float ResetFinalArmRotationToSpecificYaw;

	public bool StopModifyOnMontageEnd;

	public bool StopModifyOnZoomInput;

	public bool IsLerpArmLocation;

	public bool IsSwitchModifier;

	public bool IsUseArmLengthFloatCurve;

	public CurveBase? ArmLengthFloatCurve;

	public bool IsUseArmRotationFloatCurve;

	public CurveBase? ArmRotationFloatCurve;

	public bool IsUseFovFloatCurve;

	public CurveBase? FovFloatCurve;

	public bool IsUseLensFloatCurve;

	public CurveBase? LensFloatCurve;

	public SCameraModifier_Lens CameraLens;

	public bool IsForcePlayModify;

	public bool IsUseCameraOffsetFloatCurve;

	public CurveBase? CameraOffsetFloatCurve;

	public bool IsModifiedArmOffset;

	public Vector ArmOffset = Vector.Create();

	public bool IsUseArmOffsetFloatCurve;

	public CurveBase? ArmOffsetFloatCurve;

	public IModifyParamEvaluator? ArmRotationPitchEval;

	public IModifyParamEvaluator? ArmRotationYawEval;

	public IModifyParamEvaluator? ArmRotationRollEval;

	public IModifyParamEvaluator? ArmRotationAdditionalPitchEval;

	public IModifyParamEvaluator? ArmRotationAdditionalYawEval;

	public IModifyParamEvaluator? ArmRotationAdditionalRollEval;

	public IVectorParamEvaluator? CameraOffsetEval;

	public IVectorParamEvaluator? CameraOffsetAdditionalEval;

	public CameraModify(SCameraModifier_Settings cameraModify)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		Name = cameraModify.ModifySettingsAdditional.Name;
		ArmLength = cameraModify.ArmLength;
		ArmLengthAdditional = cameraModify.ArmLengthAdditional;
		ArmRotation = Rotator.Create((IRotator)(object)cameraModify.ArmRotation);
		ArmRotationAdditional = Rotator.Create((IRotator)(object)cameraModify.ArmRotationAdditional);
		CameraFov = cameraModify.CameraFov;
		CameraOffset = Vector.Create((IVector)(object)cameraModify.CameraOffset);
		CameraOffsetAdditional = Vector.Create((IVector)(object)cameraModify.CameraOffsetAdditional);
		IsLockInput = cameraModify.IsLockInput;
		IsModifiedArmLength = cameraModify.IsModifiedArmLength;
		IsModifiedArmRotation = cameraModify.IsModifiedArmRotation;
		IsModifiedArmRotationPitch = cameraModify.IsModifiedArmRotationPitch;
		IsModifiedArmRotationRoll = cameraModify.IsModifiedArmRotationRoll;
		IsModifiedArmRotationYaw = cameraModify.IsModifiedArmRotationYaw;
		IsModifiedCameraFov = cameraModify.IsModifiedCameraFov;
		IsModifiedCameraOffset = cameraModify.IsModifiedCameraOffset;
		IsModifiedCameraOffsetX = cameraModify.IsModifiedCameraOffsetX;
		IsModifiedCameraOffsetY = cameraModify.IsModifiedCameraOffsetY;
		IsModifiedCameraOffsetZ = cameraModify.IsModifiedCameraOffsetZ;
		IsModifiedCameraLens = cameraModify.ModifySettingsAdditional.IsModifiedCameraLens;
		OverrideCameraInput = cameraModify.OverrideCameraInput;
		ResetFinalArmLength = cameraModify.ResetFinalArmLength;
		IsResetFinalArmLengthToSpecificValue = cameraModify.IsResetFinalArmLengthToSpecificValue;
		ResetFinalArmLengthToSpecificValue = cameraModify.ResetFinalArmLengthToSpecificValue;
		IsResetFinalArmLengthToDynamicValue = cameraModify.IsResetFinalArmLengthToDynamicValue;
		ResetFinalArmLengthToDynamicValueList.Clear();
		for (int i = 0; i < cameraModify.ResetFinalArmLengthToDynamicValue.Num(); i++)
		{
			ResetFinalArmLengthToDynamicValueList.Add(new ResetFinalArmLengthToDynamicValueData(cameraModify.ResetFinalArmLengthToDynamicValue.Get(i)));
		}
		ResetFinalArmRotation = cameraModify.ResetFinalArmRotation;
		IsResetFinalArmRotationToSpecificPitch = cameraModify.IsResetFinalArmRotationToSpecificPitch;
		ResetFinalArmRotationToSpecificPitch = cameraModify.ResetFinalArmRotationToSpecificPitch;
		IsResetFinalArmRotationToSpecificYaw = cameraModify.IsResetFinalArmRotationToSpecificYaw;
		ResetFinalArmRotationToSpecificYaw = cameraModify.ResetFinalArmRotationToSpecificYaw;
		StopModifyOnMontageEnd = cameraModify.StopModifyOnMontageEnd;
		StopModifyOnZoomInput = cameraModify.StopModifyOnZoomInput;
		IsLerpArmLocation = cameraModify.IsLerpArmLocation;
		IsSwitchModifier = cameraModify.IsSwitchModifier;
		IsUseArmLengthFloatCurve = cameraModify.ModifySettingsAdditional.IsUseArmLengthFloatCurve;
		if (IsUseArmLengthFloatCurve)
		{
			ArmLengthFloatCurve = CurveUtils.CreateCurveByStruct(cameraModify.ModifySettingsAdditional.ArmLengthFloatCurve);
		}
		IsUseArmRotationFloatCurve = cameraModify.ModifySettingsAdditional.IsUseArmRotationFloatCurve;
		if (IsUseArmRotationFloatCurve)
		{
			ArmRotationFloatCurve = CurveUtils.CreateCurveByStruct(cameraModify.ModifySettingsAdditional.ArmRotationFloatCurve);
		}
		IsUseFovFloatCurve = cameraModify.ModifySettingsAdditional.IsUseFovFloatCurve;
		if (IsUseFovFloatCurve)
		{
			FovFloatCurve = CurveUtils.CreateCurveByStruct(cameraModify.ModifySettingsAdditional.FovFloatCurve);
		}
		IsUseLensFloatCurve = cameraModify.ModifySettingsAdditional.IsUseLensFloatCurve;
		if (IsUseLensFloatCurve)
		{
			LensFloatCurve = CurveUtils.CreateCurveByStruct(cameraModify.ModifySettingsAdditional.LensFloatCurve);
		}
		CameraLens = cameraModify.ModifySettingsAdditional.CameraLens;
		IsForcePlayModify = cameraModify.IsForcePlayModify;
		IsUseCameraOffsetFloatCurve = cameraModify.ModifySettingsAdditional.IsUseCameraOffsetFloatCurve;
		if (IsUseCameraOffsetFloatCurve)
		{
			CameraOffsetFloatCurve = CurveUtils.CreateCurveByStruct(cameraModify.ModifySettingsAdditional.CameraOffsetFloatCurve);
		}
		IsModifiedArmOffset = cameraModify.ModifySettingsAdditional.IsModifiedArmOffset;
		Vector armOffset = ArmOffset;
		FVector armOffset2 = cameraModify.ModifySettingsAdditional.ArmOffset;
		FVectorDouble val = FVectorDouble.op_Implicit(ref armOffset2);
		armOffset.DeepCopy(ref val);
		IsUseArmOffsetFloatCurve = cameraModify.ModifySettingsAdditional.IsUseArmOffsetFloatCurve;
		if (IsUseArmOffsetFloatCurve)
		{
			ArmOffsetFloatCurve = CurveUtils.CreateCurveByStruct(cameraModify.ModifySettingsAdditional.ArmOffsetFloatCurve);
		}
		if (cameraModify.ArmRotationType == TEnumAsByte<ECameraModifyParamType>.op_Implicit(ECameraModifyParamType.曲线) && cameraModify.ArmRotationCurve != null)
		{
			ArmRotationPitchEval = new CurveFloatEvaluator(cameraModify.ArmRotationCurve, "Y");
			ArmRotationYawEval = new CurveFloatEvaluator(cameraModify.ArmRotationCurve, "Z");
			ArmRotationRollEval = new CurveFloatEvaluator(cameraModify.ArmRotationCurve, "X");
		}
		else
		{
			ArmRotationPitchEval = new ConstEvaluator(cameraModify.ArmRotation.Pitch);
			ArmRotationYawEval = new ConstEvaluator(cameraModify.ArmRotation.Yaw);
			ArmRotationRollEval = new ConstEvaluator(cameraModify.ArmRotation.Roll);
		}
		if (cameraModify.ArmRotationAdditionalType == TEnumAsByte<ECameraModifyParamType>.op_Implicit(ECameraModifyParamType.曲线) && cameraModify.ArmRotationAdditionalCurve != null)
		{
			ArmRotationAdditionalPitchEval = new CurveFloatEvaluator(cameraModify.ArmRotationAdditionalCurve, "Y");
			ArmRotationAdditionalYawEval = new CurveFloatEvaluator(cameraModify.ArmRotationAdditionalCurve, "Z");
			ArmRotationAdditionalRollEval = new CurveFloatEvaluator(cameraModify.ArmRotationAdditionalCurve, "X");
		}
		else
		{
			ArmRotationAdditionalPitchEval = new ConstEvaluator(cameraModify.ArmRotationAdditional.Pitch);
			ArmRotationAdditionalYawEval = new ConstEvaluator(cameraModify.ArmRotationAdditional.Yaw);
			ArmRotationAdditionalRollEval = new ConstEvaluator(cameraModify.ArmRotationAdditional.Roll);
		}
		if (cameraModify.CameraOffsetType == TEnumAsByte<ECameraModifyParamType>.op_Implicit(ECameraModifyParamType.曲线) && cameraModify.CameraOffsetCurve != null)
		{
			CameraOffsetEval = new CurveVectorEvaluator(cameraModify.CameraOffsetCurve);
		}
		else
		{
			CameraOffsetEval = new ConstVectorEvaluator(cameraModify.CameraOffset);
		}
		if (cameraModify.CameraOffsetAdditionalType == TEnumAsByte<ECameraModifyParamType>.op_Implicit(ECameraModifyParamType.曲线) && cameraModify.CameraOffsetAdditionalCurve != null)
		{
			CameraOffsetAdditionalEval = new CurveVectorEvaluator(cameraModify.CameraOffsetAdditionalCurve);
		}
		else
		{
			CameraOffsetAdditionalEval = new ConstVectorEvaluator(cameraModify.CameraOffsetAdditional);
		}
	}
}
