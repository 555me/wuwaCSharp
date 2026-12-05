using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraAutoController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	public float AutoCameraArmLengthWhenTargetNearer;

	public float AutoCameraScreenStandardRectangleBottom;

	public float AutoCameraArmOffsetRateVertical;

	public float AutoCameraArmPullLagSpeed;

	public float AutoCameraArmMoveLagSpeed;

	public float CheckAdjustInScreenMinX;

	public float CheckAdjustInScreenMaxX;

	public float CheckAdjustInScreenMinY;

	public float CheckAdjustInScreenMaxY;

	public float AutoCameraArmOffsetSpeedVertical;

	public float ExtraArmLengthMinByDist;

	public float ExtraArmLengthMaxByDist;

	public float ExtraArmLengthDist;

	public CurveBase? ExtraArmLengthCurveByDist;

	public float ExtraArmLengthMinByHeight;

	public float ExtraArmLengthMaxByHeight;

	public float ExtraArmLengthHeight;

	public CurveBase? ExtraArmLengthCurveByHeight;

	public float ExtraArmHorizontalMinByDist;

	public float ExtraArmHorizontalMaxByDist;

	public float ExtraArmHorizontalDist;

	public CurveBase? ExtraArmHorizontalCurveByDist;

	public float ExtraArmVerticalMinByHeight;

	public float ExtraArmVerticalMaxByHeight;

	public float ExtraArmVerticalHeightMin;

	public float ExtraArmVerticalHeightMax;

	public CurveBase? ExtraArmVerticalCurveByHeight;

	public float CurrentAutoCameraArmLengthAddition;

	private float DesiredAutoCameraArmLengthAddition;

	public Vector CurrentAutoCameraArmOffset = Vector.Create();

	private readonly Vector DesiredAutoCameraArmOffset = Vector.Create();

	protected float DesiredOffsetHeight;

	protected float CurrentOffsetHeight;

	private readonly HashSet<object> ForceEnableSet = new HashSet<object>();

	protected FVector2D ResultPositionRef = new FVector2D();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	public override string Name()
	{
		return "AutoController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraAuto.目标比角色更靠近镜头时额外臂长, "AutoCameraArmLengthWhenTargetNearer");
		SetConfigMap(EFightCameraAuto.角色屏幕高度参考, "AutoCameraScreenStandardRectangleBottom");
		SetConfigMap(EFightCameraAuto.额外臂垂直偏移系数_角色屏幕高度与参考值差_, "AutoCameraArmOffsetRateVertical");
		SetConfigMap(EFightCameraAuto.臂长过渡速度, "AutoCameraArmPullLagSpeed");
		SetConfigMap(EFightCameraAuto.臂偏移过渡速度, "AutoCameraArmMoveLagSpeed");
		SetConfigMap(EFightCameraAuto.检测屏幕内MinX_外_, "CheckAdjustInScreenMinX");
		SetConfigMap(EFightCameraAuto.检测屏幕内MaxX_外_, "CheckAdjustInScreenMaxX");
		SetConfigMap(EFightCameraAuto.检测屏幕内MinY_外_, "CheckAdjustInScreenMinY");
		SetConfigMap(EFightCameraAuto.检测屏幕内MaxY_外_, "CheckAdjustInScreenMaxY");
		SetConfigMap(EFightCameraAuto.额外臂垂直偏移速度, "AutoCameraArmOffsetSpeedVertical");
		SetConfigMap(EFightCameraAuto.额外臂长最小增量_目标距离_, "ExtraArmLengthMinByDist");
		SetConfigMap(EFightCameraAuto.额外臂长最大增量_目标距离_, "ExtraArmLengthMaxByDist");
		SetConfigMap(EFightCameraAuto.额外臂长最大距离_目标距离_, "ExtraArmLengthDist");
		SetCurveConfigMap(EFightCameraAuto.额外臂长最大距离_目标距离_, "ExtraArmLengthCurveByDist");
		SetConfigMap(EFightCameraAuto.额外臂长最小增量_目标高度_, "ExtraArmLengthMinByHeight");
		SetConfigMap(EFightCameraAuto.额外臂长最大增量_目标高度_, "ExtraArmLengthMaxByHeight");
		SetConfigMap(EFightCameraAuto.额外臂长最大距离_目标高度_, "ExtraArmLengthHeight");
		SetCurveConfigMap(EFightCameraAuto.额外臂长最大距离_目标高度_, "ExtraArmLengthCurveByHeight");
		SetConfigMap(EFightCameraAuto.额外臂水平偏移最小偏移_目标距离_, "ExtraArmHorizontalMinByDist");
		SetConfigMap(EFightCameraAuto.额外臂水平偏移最大偏移_目标距离_, "ExtraArmHorizontalMaxByDist");
		SetConfigMap(EFightCameraAuto.额外臂水平偏移最大距离_目标距离_, "ExtraArmHorizontalDist");
		SetCurveConfigMap(EFightCameraAuto.额外臂水平偏移最大距离_目标距离_, "ExtraArmHorizontalCurveByDist");
		SetConfigMap(EFightCameraAuto.额外臂垂直偏移最小偏移_目标高度差_, "ExtraArmVerticalMinByHeight");
		SetConfigMap(EFightCameraAuto.额外臂垂直偏移最大偏移_目标高度差_, "ExtraArmVerticalMaxByHeight");
		SetConfigMap(EFightCameraAuto.额外臂垂直偏移与目标最小高度差_目标高度差_, "ExtraArmVerticalHeightMin");
		SetConfigMap(EFightCameraAuto.额外臂垂直偏移与目标最大高度差_目标高度差_, "ExtraArmVerticalHeightMax");
		SetCurveConfigMap(EFightCameraAuto.额外臂垂直偏移与目标最大高度差_目标高度差_, "ExtraArmVerticalCurveByHeight");
		RegisterPairConfigKey(EFightCameraAuto.检测屏幕内MinX_外_, EFightCameraAuto.检测屏幕内MaxX_外_);
		RegisterPairConfigKey(EFightCameraAuto.检测屏幕内MinY_外_, EFightCameraAuto.检测屏幕内MaxY_外_);
		RegisterPairConfigKey(EFightCameraAuto.额外臂长最小增量_目标距离_, EFightCameraAuto.额外臂长最大增量_目标距离_);
		RegisterPairConfigKey(EFightCameraAuto.额外臂长最小增量_目标高度_, EFightCameraAuto.额外臂长最大增量_目标高度_);
		RegisterPairConfigKey(EFightCameraAuto.额外臂水平偏移最小偏移_目标距离_, EFightCameraAuto.额外臂水平偏移最大偏移_目标距离_);
		RegisterPairConfigKey(EFightCameraAuto.额外臂垂直偏移最小偏移_目标高度差_, EFightCameraAuto.额外臂垂直偏移最大偏移_目标高度差_);
		RegisterPairConfigKey(EFightCameraAuto.额外臂垂直偏移与目标最小高度差_目标高度差_, EFightCameraAuto.额外臂垂直偏移与目标最大高度差_目标高度差_);
	}

	protected override void OnEnable()
	{
		DesiredOffsetHeight = 0f;
		CurrentOffsetHeight = 0f;
		Camera.CameraSidestepController.Lock(this);
	}

	protected override void OnDisable()
	{
		Camera.CameraSidestepController.Unlock(this);
	}

	public void EnableForce(object control)
	{
		ForceEnableSet.Add(control);
	}

	public void DisableForce(object control)
	{
		ForceEnableSet.Remove(control);
	}

	protected override bool UpdateCustomEnableCondition()
	{
		if (Camera.TargetEntity == null)
		{
			return false;
		}
		if (ForceEnableSet.Count > 0)
		{
			return true;
		}
		CameraUtility.GetSocketLocation(null, Camera.TargetSocketName, TmpVector, Camera.TargetEntity);
		if (IsActivate)
		{
			return Camera.CheckPositionInScreen(TmpVector, CheckAdjustInScreenMinX, CheckAdjustInScreenMaxX, CheckAdjustInScreenMinY, CheckAdjustInScreenMaxY);
		}
		return false;
	}

	protected override void UpdateInternal(float deltaTime)
	{
		if (Camera.TargetEntity != null && Camera.IsTargetLocationValid)
		{
			Vector playerLocation = Camera.PlayerLocation;
			Vector targetLocation = Camera.TargetLocation;
			Vector cameraForward = Camera.CameraForward;
			Vector val = Vector.Create();
			targetLocation.Subtraction(playerLocation, val);
			bool num = !val.IsNearlyZero(9.999999747378752E-05) && !cameraForward.IsNearlyZero(9.999999747378752E-05);
			double num2 = val.CosineAngle2D(cameraForward, 9.999999747378752E-05);
			double num3 = Vector.Dist(playerLocation, targetLocation);
			CameraUtility.GetVectorInGravity(targetLocation, TmpVector);
			DesiredAutoCameraArmLengthAddition = MathUtils.Instance.Lerp(ExtraArmLengthMinByDist, ExtraArmLengthMaxByDist, ExtraArmLengthCurveByDist.GetCurrentValue((float)(num3 / (double)ExtraArmLengthDist))) + MathUtils.Instance.Lerp(ExtraArmLengthMinByHeight, ExtraArmLengthMaxByHeight, ExtraArmLengthCurveByHeight.GetCurrentValue((float)(Math.Abs(Camera.PlayerLocationInGravity.Z - TmpVector.Z) / (double)ExtraArmLengthHeight)));
			if (num && num2 < 0.0)
			{
				DesiredAutoCameraArmLengthAddition += AutoCameraArmLengthWhenTargetNearer;
			}
			Vector val2 = Vector.Create();
			Vector tmpVector = TmpVector2;
			targetLocation.Subtraction(playerLocation, val2);
			CameraUtility.GetVectorInGravity(val2, tmpVector);
			float num4 = MathUtils.Instance.Lerp(ExtraArmHorizontalMinByDist, ExtraArmHorizontalMaxByDist, ExtraArmHorizontalCurveByDist.GetCurrentValue((float)(num3 / (double)ExtraArmHorizontalDist)));
			tmpVector.Z = 0.0;
			if (tmpVector.IsNearlyZero(9.999999747378752E-05))
			{
				DesiredAutoCameraArmOffset.Reset();
			}
			else
			{
				tmpVector.Multiply((double)num4 / tmpVector.Size2D(), DesiredAutoCameraArmOffset);
			}
			double num5 = TmpVector.Z - Camera.PlayerLocationInGravity.Z;
			double num6 = MathUtils.Instance.Lerp(ExtraArmVerticalMinByHeight, ExtraArmVerticalMaxByHeight, ExtraArmVerticalCurveByHeight.GetCurrentValue((float)MathUtils.Instance.RangeClamp(num5, (double)ExtraArmVerticalHeightMin, (double)ExtraArmVerticalHeightMax, 0.0, 1.0)));
			double? distanceToScreenCenter = GetDistanceToScreenCenter(playerLocation);
			DesiredOffsetHeight = (float)(((double)AutoCameraScreenStandardRectangleBottom - distanceToScreenCenter) * (double)AutoCameraArmOffsetRateVertical).Value;
			double num7 = DesiredOffsetHeight - CurrentOffsetHeight;
			CurrentOffsetHeight += (float)((Math.Abs(num7) > (double)AutoCameraArmOffsetSpeedVertical) ? ((double)((float)Math.Sign(num7) * AutoCameraArmOffsetSpeedVertical)) : num7);
			num6 += (double)CurrentOffsetHeight;
			if (Camera.IsInNormalGravityMode())
			{
				DesiredAutoCameraArmOffset.Z = num6;
			}
			else
			{
				CameraUtility.SetZnInGravity(DesiredAutoCameraArmOffset, num6, DesiredAutoCameraArmOffset);
			}
			UpdateInterp(deltaTime, isAutoCamera: true);
		}
	}

	protected override void UpdateDeactivateInternal(float deltaTime)
	{
		DesiredAutoCameraArmLengthAddition = 0f;
		DesiredAutoCameraArmOffset.Reset();
		UpdateInterp(deltaTime, isAutoCamera: false);
	}

	private void UpdateInterp(float deltaTime, bool isAutoCamera)
	{
		CameraModify? modifySettings = Camera.CameraModifyController.ModifySettings;
		if ((modifySettings == null || !modifySettings.IsModifiedArmLength) && !Camera.CameraModifyController.ModifyFadeOutData.ModifyArmLength)
		{
			CurrentAutoCameraArmLengthAddition = (float)MathUtils.Instance.InterpTo((double)CurrentAutoCameraArmLengthAddition, (double)DesiredAutoCameraArmLengthAddition, (double)deltaTime, (double)AutoCameraArmPullLagSpeed);
		}
		CameraModify? modifySettings2 = Camera.CameraModifyController.ModifySettings;
		if (modifySettings2 == null || !modifySettings2.IsLerpArmLocation)
		{
			MathUtils.Instance.VectorInterpTo(CurrentAutoCameraArmOffset, DesiredAutoCameraArmOffset, (double)deltaTime, (double)AutoCameraArmMoveLagSpeed, CurrentAutoCameraArmOffset);
		}
	}

	private double? GetDistanceToScreenCenter(Vector location)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (Camera.CharacterController == null)
		{
			return 0.0;
		}
		BP_CharacterController_C? characterController = Camera.CharacterController;
		FVectorDouble val = location.ToUeVector(false);
		UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ResultPositionRef, false);
		FVector2D resultPositionRef = ResultPositionRef;
		int num = 0;
		int num2 = 0;
		((APlayerController)Camera.CharacterController).GetViewportSize(ref num, ref num2);
		if (MathUtils.Instance.IsNearlyZero((double)num2, (double?)0.0001))
		{
			return 0.0;
		}
		return resultPositionRef.Y / (float)num2;
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		switch (key)
		{
		case "AutoCameraArmLengthWhenTargetNearer":
			value = AutoCameraArmLengthWhenTargetNearer;
			return true;
		case "AutoCameraScreenStandardRectangleBottom":
			value = AutoCameraScreenStandardRectangleBottom;
			return true;
		case "AutoCameraArmOffsetRateVertical":
			value = AutoCameraArmOffsetRateVertical;
			return true;
		case "AutoCameraArmPullLagSpeed":
			value = AutoCameraArmPullLagSpeed;
			return true;
		case "AutoCameraArmMoveLagSpeed":
			value = AutoCameraArmMoveLagSpeed;
			return true;
		case "CheckAdjustInScreenMinX":
			value = CheckAdjustInScreenMinX;
			return true;
		case "CheckAdjustInScreenMaxX":
			value = CheckAdjustInScreenMaxX;
			return true;
		case "CheckAdjustInScreenMinY":
			value = CheckAdjustInScreenMinY;
			return true;
		case "CheckAdjustInScreenMaxY":
			value = CheckAdjustInScreenMaxY;
			return true;
		case "AutoCameraArmOffsetSpeedVertical":
			value = AutoCameraArmOffsetSpeedVertical;
			return true;
		case "ExtraArmLengthMinByDist":
			value = ExtraArmLengthMinByDist;
			return true;
		case "ExtraArmLengthMaxByDist":
			value = ExtraArmLengthMaxByDist;
			return true;
		case "ExtraArmLengthDist":
			value = ExtraArmLengthDist;
			return true;
		case "ExtraArmLengthCurveByDist":
			value = ExtraArmLengthCurveByDist;
			return true;
		case "ExtraArmLengthMinByHeight":
			value = ExtraArmLengthMinByHeight;
			return true;
		case "ExtraArmLengthMaxByHeight":
			value = ExtraArmLengthMaxByHeight;
			return true;
		case "ExtraArmLengthHeight":
			value = ExtraArmLengthHeight;
			return true;
		case "ExtraArmLengthCurveByHeight":
			value = ExtraArmLengthCurveByHeight;
			return true;
		case "ExtraArmHorizontalMinByDist":
			value = ExtraArmHorizontalMinByDist;
			return true;
		case "ExtraArmHorizontalMaxByDist":
			value = ExtraArmHorizontalMaxByDist;
			return true;
		case "ExtraArmHorizontalDist":
			value = ExtraArmHorizontalDist;
			return true;
		case "ExtraArmHorizontalCurveByDist":
			value = ExtraArmHorizontalCurveByDist;
			return true;
		case "ExtraArmVerticalMinByHeight":
			value = ExtraArmVerticalMinByHeight;
			return true;
		case "ExtraArmVerticalMaxByHeight":
			value = ExtraArmVerticalMaxByHeight;
			return true;
		case "ExtraArmVerticalHeightMin":
			value = ExtraArmVerticalHeightMin;
			return true;
		case "ExtraArmVerticalHeightMax":
			value = ExtraArmVerticalHeightMax;
			return true;
		case "ExtraArmVerticalCurveByHeight":
			value = ExtraArmVerticalCurveByHeight;
			return true;
		case "CurrentAutoCameraArmLengthAddition":
			value = CurrentAutoCameraArmLengthAddition;
			return true;
		case "DesiredAutoCameraArmLengthAddition":
			value = DesiredAutoCameraArmLengthAddition;
			return true;
		case "CurrentAutoCameraArmOffset":
			value = CurrentAutoCameraArmOffset;
			return true;
		case "DesiredAutoCameraArmOffset":
			value = DesiredAutoCameraArmOffset;
			return true;
		case "DesiredOffsetHeight":
			value = DesiredOffsetHeight;
			return true;
		case "CurrentOffsetHeight":
			value = CurrentOffsetHeight;
			return true;
		case "ForceEnableSet":
			value = ForceEnableSet;
			return true;
		case "ResultPositionRef":
			value = ResultPositionRef;
			return true;
		case "TmpVector":
			value = TmpVector;
			return true;
		case "TmpVector2":
			value = TmpVector2;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_10a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb9: Expected Obj, but got Unknown
		//IL_0cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce1: Expected Obj, but got Unknown
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec2: Expected Obj, but got Unknown
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Expected Obj, but got Unknown
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Expected Obj, but got Unknown
		switch (key)
		{
		case "AutoCameraArmLengthWhenTargetNearer":
		{
			float currentOffsetHeight;
			if (value is double num25)
			{
				currentOffsetHeight = (float)num25;
			}
			else if (value is float num26)
			{
				currentOffsetHeight = num26;
			}
			else if (value is int num27)
			{
				currentOffsetHeight = num27;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			AutoCameraArmLengthWhenTargetNearer = currentOffsetHeight;
			break;
		}
		case "AutoCameraScreenStandardRectangleBottom":
		{
			float currentOffsetHeight;
			if (value is double num69)
			{
				currentOffsetHeight = (float)num69;
			}
			else if (value is float num70)
			{
				currentOffsetHeight = num70;
			}
			else if (value is int num71)
			{
				currentOffsetHeight = num71;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num72)) ? ((float)value) : ((float)num72));
			}
			AutoCameraScreenStandardRectangleBottom = currentOffsetHeight;
			break;
		}
		case "AutoCameraArmOffsetRateVertical":
		{
			float currentOffsetHeight;
			if (value is double num81)
			{
				currentOffsetHeight = (float)num81;
			}
			else if (value is float num82)
			{
				currentOffsetHeight = num82;
			}
			else if (value is int num83)
			{
				currentOffsetHeight = num83;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num84)) ? ((float)value) : ((float)num84));
			}
			AutoCameraArmOffsetRateVertical = currentOffsetHeight;
			break;
		}
		case "AutoCameraArmPullLagSpeed":
		{
			float currentOffsetHeight;
			if (value is double num9)
			{
				currentOffsetHeight = (float)num9;
			}
			else if (value is float num10)
			{
				currentOffsetHeight = num10;
			}
			else if (value is int num11)
			{
				currentOffsetHeight = num11;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			AutoCameraArmPullLagSpeed = currentOffsetHeight;
			break;
		}
		case "AutoCameraArmMoveLagSpeed":
		{
			float currentOffsetHeight;
			if (value is double num13)
			{
				currentOffsetHeight = (float)num13;
			}
			else if (value is float num14)
			{
				currentOffsetHeight = num14;
			}
			else if (value is int num15)
			{
				currentOffsetHeight = num15;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			AutoCameraArmMoveLagSpeed = currentOffsetHeight;
			break;
		}
		case "CheckAdjustInScreenMinX":
		{
			float currentOffsetHeight;
			if (value is double num53)
			{
				currentOffsetHeight = (float)num53;
			}
			else if (value is float num54)
			{
				currentOffsetHeight = num54;
			}
			else if (value is int num55)
			{
				currentOffsetHeight = num55;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			CheckAdjustInScreenMinX = currentOffsetHeight;
			break;
		}
		case "CheckAdjustInScreenMaxX":
		{
			float currentOffsetHeight;
			if (value is double num33)
			{
				currentOffsetHeight = (float)num33;
			}
			else if (value is float num34)
			{
				currentOffsetHeight = num34;
			}
			else if (value is int num35)
			{
				currentOffsetHeight = num35;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			CheckAdjustInScreenMaxX = currentOffsetHeight;
			break;
		}
		case "CheckAdjustInScreenMinY":
		{
			float currentOffsetHeight;
			if (value is double num57)
			{
				currentOffsetHeight = (float)num57;
			}
			else if (value is float num58)
			{
				currentOffsetHeight = num58;
			}
			else if (value is int num59)
			{
				currentOffsetHeight = num59;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			CheckAdjustInScreenMinY = currentOffsetHeight;
			break;
		}
		case "CheckAdjustInScreenMaxY":
		{
			float currentOffsetHeight;
			if (value is double num61)
			{
				currentOffsetHeight = (float)num61;
			}
			else if (value is float num62)
			{
				currentOffsetHeight = num62;
			}
			else if (value is int num63)
			{
				currentOffsetHeight = num63;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			CheckAdjustInScreenMaxY = currentOffsetHeight;
			break;
		}
		case "AutoCameraArmOffsetSpeedVertical":
		{
			float currentOffsetHeight;
			if (value is double num29)
			{
				currentOffsetHeight = (float)num29;
			}
			else if (value is float num30)
			{
				currentOffsetHeight = num30;
			}
			else if (value is int num31)
			{
				currentOffsetHeight = num31;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			AutoCameraArmOffsetSpeedVertical = currentOffsetHeight;
			break;
		}
		case "ExtraArmLengthMinByDist":
		{
			float currentOffsetHeight;
			if (value is double num65)
			{
				currentOffsetHeight = (float)num65;
			}
			else if (value is float num66)
			{
				currentOffsetHeight = num66;
			}
			else if (value is int num67)
			{
				currentOffsetHeight = num67;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num68)) ? ((float)value) : ((float)num68));
			}
			ExtraArmLengthMinByDist = currentOffsetHeight;
			break;
		}
		case "ExtraArmLengthMaxByDist":
		{
			float currentOffsetHeight;
			if (value is double num85)
			{
				currentOffsetHeight = (float)num85;
			}
			else if (value is float num86)
			{
				currentOffsetHeight = num86;
			}
			else if (value is int num87)
			{
				currentOffsetHeight = num87;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num88)) ? ((float)value) : ((float)num88));
			}
			ExtraArmLengthMaxByDist = currentOffsetHeight;
			break;
		}
		case "ExtraArmLengthDist":
		{
			float currentOffsetHeight;
			if (value is double num5)
			{
				currentOffsetHeight = (float)num5;
			}
			else if (value is float num6)
			{
				currentOffsetHeight = num6;
			}
			else if (value is int num7)
			{
				currentOffsetHeight = num7;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			ExtraArmLengthDist = currentOffsetHeight;
			break;
		}
		case "ExtraArmLengthCurveByDist":
			ExtraArmLengthCurveByDist = (CurveBase)value;
			break;
		case "ExtraArmLengthMinByHeight":
		{
			float currentOffsetHeight;
			if (value is double num101)
			{
				currentOffsetHeight = (float)num101;
			}
			else if (value is float num102)
			{
				currentOffsetHeight = num102;
			}
			else if (value is int num103)
			{
				currentOffsetHeight = num103;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num104)) ? ((float)value) : ((float)num104));
			}
			ExtraArmLengthMinByHeight = currentOffsetHeight;
			break;
		}
		case "ExtraArmLengthMaxByHeight":
		{
			float currentOffsetHeight;
			if (value is double num21)
			{
				currentOffsetHeight = (float)num21;
			}
			else if (value is float num22)
			{
				currentOffsetHeight = num22;
			}
			else if (value is int num23)
			{
				currentOffsetHeight = num23;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			ExtraArmLengthMaxByHeight = currentOffsetHeight;
			break;
		}
		case "ExtraArmLengthHeight":
		{
			float currentOffsetHeight;
			if (value is double num93)
			{
				currentOffsetHeight = (float)num93;
			}
			else if (value is float num94)
			{
				currentOffsetHeight = num94;
			}
			else if (value is int num95)
			{
				currentOffsetHeight = num95;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num96)) ? ((float)value) : ((float)num96));
			}
			ExtraArmLengthHeight = currentOffsetHeight;
			break;
		}
		case "ExtraArmLengthCurveByHeight":
			ExtraArmLengthCurveByHeight = (CurveBase)value;
			break;
		case "ExtraArmHorizontalMinByDist":
		{
			float currentOffsetHeight;
			if (value is double num89)
			{
				currentOffsetHeight = (float)num89;
			}
			else if (value is float num90)
			{
				currentOffsetHeight = num90;
			}
			else if (value is int num91)
			{
				currentOffsetHeight = num91;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num92)) ? ((float)value) : ((float)num92));
			}
			ExtraArmHorizontalMinByDist = currentOffsetHeight;
			break;
		}
		case "ExtraArmHorizontalMaxByDist":
		{
			float currentOffsetHeight;
			if (value is double num41)
			{
				currentOffsetHeight = (float)num41;
			}
			else if (value is float num42)
			{
				currentOffsetHeight = num42;
			}
			else if (value is int num43)
			{
				currentOffsetHeight = num43;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			ExtraArmHorizontalMaxByDist = currentOffsetHeight;
			break;
		}
		case "ExtraArmHorizontalDist":
		{
			float currentOffsetHeight;
			if (value is double num97)
			{
				currentOffsetHeight = (float)num97;
			}
			else if (value is float num98)
			{
				currentOffsetHeight = num98;
			}
			else if (value is int num99)
			{
				currentOffsetHeight = num99;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num100)) ? ((float)value) : ((float)num100));
			}
			ExtraArmHorizontalDist = currentOffsetHeight;
			break;
		}
		case "ExtraArmHorizontalCurveByDist":
			ExtraArmHorizontalCurveByDist = (CurveBase)value;
			break;
		case "ExtraArmVerticalMinByHeight":
		{
			float currentOffsetHeight;
			if (value is double num49)
			{
				currentOffsetHeight = (float)num49;
			}
			else if (value is float num50)
			{
				currentOffsetHeight = num50;
			}
			else if (value is int num51)
			{
				currentOffsetHeight = num51;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			ExtraArmVerticalMinByHeight = currentOffsetHeight;
			break;
		}
		case "ExtraArmVerticalMaxByHeight":
		{
			float currentOffsetHeight;
			if (value is double num17)
			{
				currentOffsetHeight = (float)num17;
			}
			else if (value is float num18)
			{
				currentOffsetHeight = num18;
			}
			else if (value is int num19)
			{
				currentOffsetHeight = num19;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			ExtraArmVerticalMaxByHeight = currentOffsetHeight;
			break;
		}
		case "ExtraArmVerticalHeightMin":
		{
			float currentOffsetHeight;
			if (value is double num77)
			{
				currentOffsetHeight = (float)num77;
			}
			else if (value is float num78)
			{
				currentOffsetHeight = num78;
			}
			else if (value is int num79)
			{
				currentOffsetHeight = num79;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num80)) ? ((float)value) : ((float)num80));
			}
			ExtraArmVerticalHeightMin = currentOffsetHeight;
			break;
		}
		case "ExtraArmVerticalHeightMax":
		{
			float currentOffsetHeight;
			if (value is double num45)
			{
				currentOffsetHeight = (float)num45;
			}
			else if (value is float num46)
			{
				currentOffsetHeight = num46;
			}
			else if (value is int num47)
			{
				currentOffsetHeight = num47;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			ExtraArmVerticalHeightMax = currentOffsetHeight;
			break;
		}
		case "ExtraArmVerticalCurveByHeight":
			ExtraArmVerticalCurveByHeight = (CurveBase)value;
			break;
		case "CurrentAutoCameraArmLengthAddition":
		{
			float currentOffsetHeight;
			if (value is double num105)
			{
				currentOffsetHeight = (float)num105;
			}
			else if (value is float num106)
			{
				currentOffsetHeight = num106;
			}
			else if (value is int num107)
			{
				currentOffsetHeight = num107;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num108)) ? ((float)value) : ((float)num108));
			}
			CurrentAutoCameraArmLengthAddition = currentOffsetHeight;
			break;
		}
		case "DesiredAutoCameraArmLengthAddition":
		{
			float currentOffsetHeight;
			if (value is double num73)
			{
				currentOffsetHeight = (float)num73;
			}
			else if (value is float num74)
			{
				currentOffsetHeight = num74;
			}
			else if (value is int num75)
			{
				currentOffsetHeight = num75;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num76)) ? ((float)value) : ((float)num76));
			}
			DesiredAutoCameraArmLengthAddition = currentOffsetHeight;
			break;
		}
		case "CurrentAutoCameraArmOffset":
			CurrentAutoCameraArmOffset = (Vector)value;
			break;
		case "DesiredOffsetHeight":
		{
			float currentOffsetHeight;
			if (value is double num37)
			{
				currentOffsetHeight = (float)num37;
			}
			else if (value is float num38)
			{
				currentOffsetHeight = num38;
			}
			else if (value is int num39)
			{
				currentOffsetHeight = num39;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			DesiredOffsetHeight = currentOffsetHeight;
			break;
		}
		case "CurrentOffsetHeight":
		{
			float currentOffsetHeight;
			if (value is double num)
			{
				currentOffsetHeight = (float)num;
			}
			else if (value is float num2)
			{
				currentOffsetHeight = num2;
			}
			else if (value is int num3)
			{
				currentOffsetHeight = num3;
			}
			else
			{
				currentOffsetHeight = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			CurrentOffsetHeight = currentOffsetHeight;
			break;
		}
		case "ResultPositionRef":
			ResultPositionRef = (FVector2D)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("AutoCameraArmLengthWhenTargetNearer", AutoCameraArmLengthWhenTargetNearer);
		yield return ("AutoCameraScreenStandardRectangleBottom", AutoCameraScreenStandardRectangleBottom);
		yield return ("AutoCameraArmOffsetRateVertical", AutoCameraArmOffsetRateVertical);
		yield return ("AutoCameraArmPullLagSpeed", AutoCameraArmPullLagSpeed);
		yield return ("AutoCameraArmMoveLagSpeed", AutoCameraArmMoveLagSpeed);
		yield return ("CheckAdjustInScreenMinX", CheckAdjustInScreenMinX);
		yield return ("CheckAdjustInScreenMaxX", CheckAdjustInScreenMaxX);
		yield return ("CheckAdjustInScreenMinY", CheckAdjustInScreenMinY);
		yield return ("CheckAdjustInScreenMaxY", CheckAdjustInScreenMaxY);
		yield return ("AutoCameraArmOffsetSpeedVertical", AutoCameraArmOffsetSpeedVertical);
		yield return ("ExtraArmLengthMinByDist", ExtraArmLengthMinByDist);
		yield return ("ExtraArmLengthMaxByDist", ExtraArmLengthMaxByDist);
		yield return ("ExtraArmLengthDist", ExtraArmLengthDist);
		yield return ("ExtraArmLengthCurveByDist", ExtraArmLengthCurveByDist);
		yield return ("ExtraArmLengthMinByHeight", ExtraArmLengthMinByHeight);
		yield return ("ExtraArmLengthMaxByHeight", ExtraArmLengthMaxByHeight);
		yield return ("ExtraArmLengthHeight", ExtraArmLengthHeight);
		yield return ("ExtraArmLengthCurveByHeight", ExtraArmLengthCurveByHeight);
		yield return ("ExtraArmHorizontalMinByDist", ExtraArmHorizontalMinByDist);
		yield return ("ExtraArmHorizontalMaxByDist", ExtraArmHorizontalMaxByDist);
		yield return ("ExtraArmHorizontalDist", ExtraArmHorizontalDist);
		yield return ("ExtraArmHorizontalCurveByDist", ExtraArmHorizontalCurveByDist);
		yield return ("ExtraArmVerticalMinByHeight", ExtraArmVerticalMinByHeight);
		yield return ("ExtraArmVerticalMaxByHeight", ExtraArmVerticalMaxByHeight);
		yield return ("ExtraArmVerticalHeightMin", ExtraArmVerticalHeightMin);
		yield return ("ExtraArmVerticalHeightMax", ExtraArmVerticalHeightMax);
		yield return ("ExtraArmVerticalCurveByHeight", ExtraArmVerticalCurveByHeight);
		yield return ("CurrentAutoCameraArmLengthAddition", CurrentAutoCameraArmLengthAddition);
		yield return ("DesiredAutoCameraArmLengthAddition", DesiredAutoCameraArmLengthAddition);
		yield return ("CurrentAutoCameraArmOffset", CurrentAutoCameraArmOffset);
		yield return ("DesiredAutoCameraArmOffset", DesiredAutoCameraArmOffset);
		yield return ("DesiredOffsetHeight", DesiredOffsetHeight);
		yield return ("CurrentOffsetHeight", CurrentOffsetHeight);
		yield return ("ForceEnableSet", ForceEnableSet);
		yield return ("ResultPositionRef", ResultPositionRef);
		yield return ("TmpVector", TmpVector);
		yield return ("TmpVector2", TmpVector2);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
