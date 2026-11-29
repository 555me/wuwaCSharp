using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraSidestepController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	public double YawInterpSpeed;

	public double PitchInterpSpeed;

	public double PitchAccelerate;

	private double PitchSpeed;

	public double PitchOffset;

	public double MaxYawSpeed;

	public double MaxPitch;

	public double MinPitch;

	public double MoveDurationThreshold = 1.0;

	private double YawSpeed;

	private double MoveDuration;

	public double InputRecoverArmLengthMin;

	public double InputRecoverArmLengthMax;

	public double InputRecoverArmLengthSpeedMin;

	public double InputRecoverArmLengthSpeedMax;

	public double InputRecoverArmLengthLimit;

	public CurveBase? InputRecoverArmLengthCurve;

	private readonly Vector CameraFacing = Vector.Create();

	private readonly Vector CharacterFacing = Vector.Create();

	private readonly Vector GravityUp = Vector.Create();

	private readonly Vector MoveNormal = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Rotator TempRotator2 = Rotator.Create();

	private readonly Vector TempVector = Vector.Create();

	private bool EnableDebugZoomModifier = true;

	public override string Name()
	{
		return "SidestepController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraSidestep.旋转角速度插值速率, "YawInterpSpeed");
		SetConfigMap(EFightCameraSidestep.俯仰角插值速率, "PitchInterpSpeed");
		SetConfigMap(EFightCameraSidestep.俯仰角加速度, "PitchAccelerate");
		SetConfigMap(EFightCameraSidestep.最大仰角, "MaxPitch");
		SetConfigMap(EFightCameraSidestep.最大俯角, "MinPitch");
		SetConfigMap(EFightCameraSidestep.相机俯角偏移, "PitchOffset");
		SetConfigMap(EFightCameraSidestep.俯仰修正时间阈值, "MoveDurationThreshold");
		SetConfigMap(EFightCameraSidestep.自动偏转最大角速度, "MaxYawSpeed");
		SetConfigMap(EFightCameraSidestep.移动输入恢复臂长目标值下限, "InputRecoverArmLengthMin");
		SetConfigMap(EFightCameraSidestep.移动输入恢复臂长目标值上限, "InputRecoverArmLengthMax");
		SetConfigMap(EFightCameraSidestep.移动输入恢复臂长最小速度, "InputRecoverArmLengthSpeedMin");
		SetConfigMap(EFightCameraSidestep.移动输入恢复臂长最大速度, "InputRecoverArmLengthSpeedMax");
		SetConfigMap(EFightCameraSidestep.移动输入恢复臂长与目标臂长最大差值, "InputRecoverArmLengthLimit");
		SetCurveConfigMap(EFightCameraSidestep.移动输入恢复臂长与目标臂长最大差值, "InputRecoverArmLengthCurve");
		RegisterPairConfigKey(EFightCameraSidestep.移动输入恢复臂长目标值下限, EFightCameraSidestep.移动输入恢复臂长目标值上限);
		RegisterPairConfigKey(EFightCameraSidestep.移动输入恢复臂长最小速度, EFightCameraSidestep.移动输入恢复臂长最大速度);
	}

	protected override void UpdateInternal(float deltaTime)
	{
		if (CameraModel.IsEnableSidestepCamera && Camera.Character != null)
		{
			UpdateCameraInfo(deltaTime);
			if (!(MoveDuration <= 0.0))
			{
				UpdateInternalSidestep(deltaTime);
				UpdateInternalSlope(deltaTime);
				RecoverArmLength(deltaTime);
			}
		}
	}

	private void UpdateCameraInfo(double deltaTime)
	{
		Camera.GetCameraTargetRotator(TempRotator);
		CameraUtility.GetRotatorInGravity(TempRotator, TempRotator);
		CameraUtility.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, TempRotator2);
		Rotator val = Rotator.Create(0f, TempRotator.Yaw, 0f);
		Rotator val2 = Rotator.Create(0f, TempRotator2.Yaw, 0f);
		val.Vector(CharacterFacing);
		val2.Vector(CameraFacing);
		if (Camera.IsModifiedArmRotationPitch || Camera.IsModifiedArmRotationYaw || Camera.IsModifiedArmLength || !IsCharacterMoving())
		{
			MoveDuration = 0.0;
			YawSpeed = 0.0;
		}
		else
		{
			MoveDuration += deltaTime;
			YawSpeed = MathUtils.Instance.InterpTo(YawSpeed, MaxYawSpeed, deltaTime, YawInterpSpeed);
		}
	}

	private void UpdateInternalSidestep(double deltaTime)
	{
		double num = CameraFacing.SineAngle2D(CharacterFacing, 9.999999747378752E-05) * deltaTime * YawSpeed;
		if (Camera.IsInNormalGravityMode())
		{
			Rotator armRotation = Camera.DesiredCamera.ArmRotation;
			armRotation.Yaw = (float)(((double)armRotation.Yaw + num) % 360.0);
		}
		else
		{
			CameraUtility.AddYawInGravity(Camera.DesiredCamera.ArmRotation, num, Camera.DesiredCamera.ArmRotation);
		}
		Camera.IsModifiedArmRotationYaw = true;
	}

	private void UpdateInternalSlope(double deltaTime)
	{
		if (MoveDuration < MoveDurationThreshold)
		{
			return;
		}
		EntityHandle? characterEntityHandle = Camera.CharacterEntityHandle;
		object obj;
		if (characterEntityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = characterEntityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
		if (characterAnimationComponent == null || !((EntityComponent)characterAnimationComponent).Valid)
		{
			return;
		}
		EntityHandle? characterEntityHandle2 = Camera.CharacterEntityHandle;
		object obj2;
		if (characterEntityHandle2 == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = characterEntityHandle2.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterMoveComponent>() : null);
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj2;
		if (characterMoveComponent == null || !((EntityComponent)characterMoveComponent).Valid)
		{
			return;
		}
		CharacterDriveVehicleComponent? characterDriveVehicleComponent = Camera.CharacterDriveVehicleComponent;
		if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle)
		{
			VehicleAnimationComponent? vehicleAnimationComponent = Camera.VehicleAnimationComponent;
			if (vehicleAnimationComponent != null && ((EntityComponent)vehicleAnimationComponent).Valid)
			{
				GravityUp.FromUeVector(Camera.VehicleMoveComponent.GravityUp);
				MoveNormal.FromUeVector(Camera.VehicleAnimationComponent.MovementNormal);
				goto IL_0107;
			}
		}
		GravityUp.FromUeVector(characterMoveComponent.GravityUp);
		MoveNormal.FromUeVector(characterAnimationComponent.MovementTerrainNormal);
		goto IL_0107;
		IL_0107:
		CameraUtility.GetVectorInGravity(GravityUp, GravityUp);
		CameraUtility.GetVectorInGravity(MoveNormal, MoveNormal);
		Vector tempVector = TempVector;
		GravityUp.CrossProduct(CameraFacing, tempVector);
		tempVector.CrossProduct(MoveNormal, tempVector);
		float pitch = Camera.CameraRotationInGravity.Pitch;
		double num = MathUtils.Instance.Clamp(Math.Atan2(tempVector.Z, tempVector.Size2D() + 9.999999747378752E-05) * 57.295780181884766 - PitchOffset, MinPitch, MaxPitch) - (double)pitch;
		double num2 = Math.Abs(num);
		double num3 = PitchInterpSpeed * num;
		PitchSpeed = MathUtils.Instance.InterpConstantTo(PitchSpeed, num3, deltaTime, PitchAccelerate);
		if (Camera.IsInNormalGravityMode())
		{
			Camera.DesiredCamera.ArmRotation.Pitch = (float)((double)pitch + MathUtils.Instance.Clamp(PitchSpeed * deltaTime, 0.0 - num2, num2));
		}
		else
		{
			CameraUtility.AddPitchInGravity(Camera.DesiredCamera.ArmRotation, MathUtils.Instance.Clamp(PitchSpeed * deltaTime, 0.0 - num2, num2), Camera.DesiredCamera.ArmRotation);
		}
		Camera.IsModifiedArmRotationPitch = true;
	}

	protected bool IsCharacterMoving()
	{
		if (Camera.Character == null)
		{
			return false;
		}
		if (Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) || Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return false;
		}
		CharacterDriveVehicleComponent? characterDriveVehicleComponent = Camera.CharacterDriveVehicleComponent;
		if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle)
		{
			VehicleMoveComponent? vehicleMoveComponent = Camera.VehicleMoveComponent;
			if (vehicleMoveComponent != null && ((EntityComponent)vehicleMoveComponent).Valid)
			{
				return Camera.VehicleMoveComponent.Speed > 70f;
			}
		}
		CharacterMoveComponent component = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterMoveComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.Speed > 70f;
		}
		return false;
	}

	private void RecoverArmLength(double deltaTime)
	{
		TsBaseCharacter? character = Camera.Character;
		CharacterMoveComponent obj = ((character != null) ? ((EntityComponent)character.CharacterActorComponent).Entity.GetComponent<CharacterMoveComponent>() : null);
		if (obj == null || !obj.HasMoveInput)
		{
			CharacterDriveVehicleComponent? characterDriveVehicleComponent = Camera.CharacterDriveVehicleComponent;
			if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle)
			{
				VehicleMoveComponent? vehicleMoveComponent = Camera.VehicleMoveComponent;
				if (vehicleMoveComponent == null || !vehicleMoveComponent.HasMoveInput)
				{
					return;
				}
			}
		}
		float num = 0f;
		float armLengthWithSettingAndZoom = Camera.GetArmLengthWithSettingAndZoom(Camera.CurrentCamera);
		float armLengthWithSetting = Camera.GetArmLengthWithSetting(Camera.CurrentCamera);
		float num2 = armLengthWithSetting - Camera.CurrentCamera.ArmLength;
		double num3 = InputRecoverArmLengthMin + (double)num2;
		double num4 = Math.Max(armLengthWithSetting, InputRecoverArmLengthMax);
		if ((double)armLengthWithSettingAndZoom < num3)
		{
			double num5 = num3 - (double)armLengthWithSettingAndZoom;
			num = (float)Math.Min(MathUtils.Instance.Lerp(InputRecoverArmLengthSpeedMin, InputRecoverArmLengthSpeedMax, (double)InputRecoverArmLengthCurve.GetCurrentValue((float)(num5 / InputRecoverArmLengthLimit))) * deltaTime, num5);
		}
		else if ((double)armLengthWithSettingAndZoom > num4)
		{
			double num6 = (double)armLengthWithSettingAndZoom - num4;
			num = (float)(0.0 - Math.Min(MathUtils.Instance.Lerp(InputRecoverArmLengthSpeedMin, InputRecoverArmLengthSpeedMax, (double)InputRecoverArmLengthCurve.GetCurrentValue((float)(num6 / InputRecoverArmLengthLimit))) * deltaTime, num6));
		}
		float num7 = armLengthWithSettingAndZoom + num;
		float num8 = armLengthWithSettingAndZoom / Camera.DesiredCamera.ZoomModifier;
		Camera.DesiredCamera.ZoomModifier = num7 / num8;
		if ((double)Camera.DesiredCamera.ZoomModifier <= 1E-08 && EnableDebugZoomModifier)
		{
			EnableDebugZoomModifier = false;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("DesiredCamera.ZoomModifier", Camera.DesiredCamera.ZoomModifier);
			buffer[1] = ("currentArmLength", armLengthWithSettingAndZoom);
			buffer[2] = ("delta", num);
			buffer[3] = ("newArmLength", num7);
			buffer[4] = ("armLengthBeforeModify", num8);
			buffer[5] = ("CameraConfigTags", Camera.CameraConfigController.GetCameraConfigTagsContent());
			instance.Info((ELogModule)28, (ELogAuthor)58, "[DebugZoomModifier RecoverArmLength]", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "YawInterpSpeed":
			value = YawInterpSpeed;
			return true;
		case "PitchInterpSpeed":
			value = PitchInterpSpeed;
			return true;
		case "PitchAccelerate":
			value = PitchAccelerate;
			return true;
		case "PitchSpeed":
			value = PitchSpeed;
			return true;
		case "PitchOffset":
			value = PitchOffset;
			return true;
		case "MaxYawSpeed":
			value = MaxYawSpeed;
			return true;
		case "MaxPitch":
			value = MaxPitch;
			return true;
		case "MinPitch":
			value = MinPitch;
			return true;
		case "MoveDurationThreshold":
			value = MoveDurationThreshold;
			return true;
		case "YawSpeed":
			value = YawSpeed;
			return true;
		case "MoveDuration":
			value = MoveDuration;
			return true;
		case "InputRecoverArmLengthMin":
			value = InputRecoverArmLengthMin;
			return true;
		case "InputRecoverArmLengthMax":
			value = InputRecoverArmLengthMax;
			return true;
		case "InputRecoverArmLengthSpeedMin":
			value = InputRecoverArmLengthSpeedMin;
			return true;
		case "InputRecoverArmLengthSpeedMax":
			value = InputRecoverArmLengthSpeedMax;
			return true;
		case "InputRecoverArmLengthLimit":
			value = InputRecoverArmLengthLimit;
			return true;
		case "InputRecoverArmLengthCurve":
			value = InputRecoverArmLengthCurve;
			return true;
		case "CameraFacing":
			value = CameraFacing;
			return true;
		case "CharacterFacing":
			value = CharacterFacing;
			return true;
		case "GravityUp":
			value = GravityUp;
			return true;
		case "MoveNormal":
			value = MoveNormal;
			return true;
		case "TempRotator":
			value = TempRotator;
			return true;
		case "TempRotator2":
			value = TempRotator2;
			return true;
		case "TempVector":
			value = TempVector;
			return true;
		case "EnableDebugZoomModifier":
			value = EnableDebugZoomModifier;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Expected Obj, but got Unknown
		switch (key)
		{
		case "YawInterpSpeed":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num57)
			{
				inputRecoverArmLengthLimit = num57;
			}
			else if (value is float num58)
			{
				inputRecoverArmLengthLimit = num58;
			}
			else if (value is int num59)
			{
				inputRecoverArmLengthLimit = num59;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num60)) ? ((double)value) : ((double)num60));
			}
			YawInterpSpeed = inputRecoverArmLengthLimit;
			break;
		}
		case "PitchInterpSpeed":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num5)
			{
				inputRecoverArmLengthLimit = num5;
			}
			else if (value is float num6)
			{
				inputRecoverArmLengthLimit = num6;
			}
			else if (value is int num7)
			{
				inputRecoverArmLengthLimit = num7;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num8)) ? ((double)value) : ((double)num8));
			}
			PitchInterpSpeed = inputRecoverArmLengthLimit;
			break;
		}
		case "PitchAccelerate":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num61)
			{
				inputRecoverArmLengthLimit = num61;
			}
			else if (value is float num62)
			{
				inputRecoverArmLengthLimit = num62;
			}
			else if (value is int num63)
			{
				inputRecoverArmLengthLimit = num63;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num64)) ? ((double)value) : ((double)num64));
			}
			PitchAccelerate = inputRecoverArmLengthLimit;
			break;
		}
		case "PitchSpeed":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num45)
			{
				inputRecoverArmLengthLimit = num45;
			}
			else if (value is float num46)
			{
				inputRecoverArmLengthLimit = num46;
			}
			else if (value is int num47)
			{
				inputRecoverArmLengthLimit = num47;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num48)) ? ((double)value) : ((double)num48));
			}
			PitchSpeed = inputRecoverArmLengthLimit;
			break;
		}
		case "PitchOffset":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num29)
			{
				inputRecoverArmLengthLimit = num29;
			}
			else if (value is float num30)
			{
				inputRecoverArmLengthLimit = num30;
			}
			else if (value is int num31)
			{
				inputRecoverArmLengthLimit = num31;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num32)) ? ((double)value) : ((double)num32));
			}
			PitchOffset = inputRecoverArmLengthLimit;
			break;
		}
		case "MaxYawSpeed":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num49)
			{
				inputRecoverArmLengthLimit = num49;
			}
			else if (value is float num50)
			{
				inputRecoverArmLengthLimit = num50;
			}
			else if (value is int num51)
			{
				inputRecoverArmLengthLimit = num51;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num52)) ? ((double)value) : ((double)num52));
			}
			MaxYawSpeed = inputRecoverArmLengthLimit;
			break;
		}
		case "MaxPitch":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num21)
			{
				inputRecoverArmLengthLimit = num21;
			}
			else if (value is float num22)
			{
				inputRecoverArmLengthLimit = num22;
			}
			else if (value is int num23)
			{
				inputRecoverArmLengthLimit = num23;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num24)) ? ((double)value) : ((double)num24));
			}
			MaxPitch = inputRecoverArmLengthLimit;
			break;
		}
		case "MinPitch":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num25)
			{
				inputRecoverArmLengthLimit = num25;
			}
			else if (value is float num26)
			{
				inputRecoverArmLengthLimit = num26;
			}
			else if (value is int num27)
			{
				inputRecoverArmLengthLimit = num27;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num28)) ? ((double)value) : ((double)num28));
			}
			MinPitch = inputRecoverArmLengthLimit;
			break;
		}
		case "MoveDurationThreshold":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num53)
			{
				inputRecoverArmLengthLimit = num53;
			}
			else if (value is float num54)
			{
				inputRecoverArmLengthLimit = num54;
			}
			else if (value is int num55)
			{
				inputRecoverArmLengthLimit = num55;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num56)) ? ((double)value) : ((double)num56));
			}
			MoveDurationThreshold = inputRecoverArmLengthLimit;
			break;
		}
		case "YawSpeed":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num9)
			{
				inputRecoverArmLengthLimit = num9;
			}
			else if (value is float num10)
			{
				inputRecoverArmLengthLimit = num10;
			}
			else if (value is int num11)
			{
				inputRecoverArmLengthLimit = num11;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num12)) ? ((double)value) : ((double)num12));
			}
			YawSpeed = inputRecoverArmLengthLimit;
			break;
		}
		case "MoveDuration":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num33)
			{
				inputRecoverArmLengthLimit = num33;
			}
			else if (value is float num34)
			{
				inputRecoverArmLengthLimit = num34;
			}
			else if (value is int num35)
			{
				inputRecoverArmLengthLimit = num35;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num36)) ? ((double)value) : ((double)num36));
			}
			MoveDuration = inputRecoverArmLengthLimit;
			break;
		}
		case "InputRecoverArmLengthMin":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num17)
			{
				inputRecoverArmLengthLimit = num17;
			}
			else if (value is float num18)
			{
				inputRecoverArmLengthLimit = num18;
			}
			else if (value is int num19)
			{
				inputRecoverArmLengthLimit = num19;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num20)) ? ((double)value) : ((double)num20));
			}
			InputRecoverArmLengthMin = inputRecoverArmLengthLimit;
			break;
		}
		case "InputRecoverArmLengthMax":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num37)
			{
				inputRecoverArmLengthLimit = num37;
			}
			else if (value is float num38)
			{
				inputRecoverArmLengthLimit = num38;
			}
			else if (value is int num39)
			{
				inputRecoverArmLengthLimit = num39;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num40)) ? ((double)value) : ((double)num40));
			}
			InputRecoverArmLengthMax = inputRecoverArmLengthLimit;
			break;
		}
		case "InputRecoverArmLengthSpeedMin":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num13)
			{
				inputRecoverArmLengthLimit = num13;
			}
			else if (value is float num14)
			{
				inputRecoverArmLengthLimit = num14;
			}
			else if (value is int num15)
			{
				inputRecoverArmLengthLimit = num15;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num16)) ? ((double)value) : ((double)num16));
			}
			InputRecoverArmLengthSpeedMin = inputRecoverArmLengthLimit;
			break;
		}
		case "InputRecoverArmLengthSpeedMax":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num41)
			{
				inputRecoverArmLengthLimit = num41;
			}
			else if (value is float num42)
			{
				inputRecoverArmLengthLimit = num42;
			}
			else if (value is int num43)
			{
				inputRecoverArmLengthLimit = num43;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num44)) ? ((double)value) : ((double)num44));
			}
			InputRecoverArmLengthSpeedMax = inputRecoverArmLengthLimit;
			break;
		}
		case "InputRecoverArmLengthLimit":
		{
			double inputRecoverArmLengthLimit;
			if (value is double num)
			{
				inputRecoverArmLengthLimit = num;
			}
			else if (value is float num2)
			{
				inputRecoverArmLengthLimit = num2;
			}
			else if (value is int num3)
			{
				inputRecoverArmLengthLimit = num3;
			}
			else
			{
				inputRecoverArmLengthLimit = ((!(value is long num4)) ? ((double)value) : ((double)num4));
			}
			InputRecoverArmLengthLimit = inputRecoverArmLengthLimit;
			break;
		}
		case "InputRecoverArmLengthCurve":
			InputRecoverArmLengthCurve = (CurveBase)value;
			break;
		case "EnableDebugZoomModifier":
			EnableDebugZoomModifier = (bool)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("YawInterpSpeed", YawInterpSpeed);
		yield return ("PitchInterpSpeed", PitchInterpSpeed);
		yield return ("PitchAccelerate", PitchAccelerate);
		yield return ("PitchSpeed", PitchSpeed);
		yield return ("PitchOffset", PitchOffset);
		yield return ("MaxYawSpeed", MaxYawSpeed);
		yield return ("MaxPitch", MaxPitch);
		yield return ("MinPitch", MinPitch);
		yield return ("MoveDurationThreshold", MoveDurationThreshold);
		yield return ("YawSpeed", YawSpeed);
		yield return ("MoveDuration", MoveDuration);
		yield return ("InputRecoverArmLengthMin", InputRecoverArmLengthMin);
		yield return ("InputRecoverArmLengthMax", InputRecoverArmLengthMax);
		yield return ("InputRecoverArmLengthSpeedMin", InputRecoverArmLengthSpeedMin);
		yield return ("InputRecoverArmLengthSpeedMax", InputRecoverArmLengthSpeedMax);
		yield return ("InputRecoverArmLengthLimit", InputRecoverArmLengthLimit);
		yield return ("InputRecoverArmLengthCurve", InputRecoverArmLengthCurve);
		yield return ("CameraFacing", CameraFacing);
		yield return ("CharacterFacing", CharacterFacing);
		yield return ("GravityUp", GravityUp);
		yield return ("MoveNormal", MoveNormal);
		yield return ("TempRotator", TempRotator);
		yield return ("TempRotator2", TempRotator2);
		yield return ("TempVector", TempVector);
		yield return ("EnableDebugZoomModifier", EnableDebugZoomModifier);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
