using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraClimbController : CameraControllerBase, ICanGetConfigMapValue
{
	public enum ECameraState
	{
		Default,
		Center,
		Ready,
		Adjust,
		FadeOut,
		ReachThePeak
	}

	public class DefaultState : StateBase<CameraClimbController, ECameraState>
	{
		private float ElapseTime;

		public DefaultState(CameraClimbController owner, ECameraState state, StateMachine<CameraClimbController, ECameraState>? stateMachine = null)
			: base(owner, state, stateMachine)
		{
		}

		protected override void OnEnter(ECameraState? stat)
		{
			ElapseTime = 0f;
		}

		protected override void OnUpdate(float delta)
		{
			ElapseTime += delta * base.Owner.ElapseTimeScale;
			if (ElapseTime > base.Owner.PrepTime)
			{
				base.StateMachine.Switch(ECameraState.Ready);
			}
		}
	}

	public class CenterState(CameraClimbController owner, ECameraState state, StateMachine<CameraClimbController, ECameraState>? stateMachine = null) : StateBase<CameraClimbController, ECameraState>(owner, state, stateMachine)
	{
		private readonly Rotator StartRotator = Rotator.Create();

		private readonly Rotator DesiredRotator = Rotator.Create();

		private float ElapseTime;

		private readonly Rotator TmpRotator = Rotator.Create();

		public override bool CanReEnter()
		{
			return true;
		}

		protected override void OnReEnter()
		{
			((StateBase<CameraClimbController, ECameraState>)(object)this).OnEnter((ECameraState?)null);
		}

		protected override void OnEnter(ECameraState? state)
		{
			if (base.Owner.Camera.IsInNormalGravityMode())
			{
				StartRotator.DeepCopy(base.Owner.Camera.CurrentCamera.ArmRotation);
				DesiredRotator.DeepCopy(base.Owner.Camera.PlayerRotator);
			}
			else
			{
				CameraUtility.GetRotatorInGravity(base.Owner.Camera.CurrentCamera.ArmRotation, StartRotator);
				DesiredRotator.DeepCopy(base.Owner.Camera.PlayerRotatorInGravity);
			}
			ElapseTime = 0f;
		}

		protected override void OnUpdate(float delta)
		{
			if (base.Owner.Camera.IsModifiedArmRotationPitch || base.Owner.Camera.IsModifiedArmRotationYaw)
			{
				base.StateMachine.Switch(ECameraState.Default);
				return;
			}
			float num = delta / base.Owner.FadeInCenterTime * base.Owner.AdditionalArmLength * base.Owner.ElapseTimeScale;
			base.Owner.Camera.DesiredCamera.ArmLength = base.Owner.Camera.CurrentCamera.ArmLength + num;
			base.Owner.Camera.IsModifiedArmLength = true;
			ElapseTime += delta;
			float num2 = ElapseTime / base.Owner.FadeInCenterTime;
			num2 = (float)MathUtils.Instance.BlendEaseIn(0.0, 1.0, num2, (double)base.Owner.CenterStateBlendInExp);
			Rotator.Lerp(StartRotator, DesiredRotator, num2, TmpRotator);
			if (base.Owner.Camera.IsInNormalGravityMode())
			{
				base.Owner.Camera.DesiredCamera.ArmRotation.DeepCopy(TmpRotator);
			}
			else
			{
				CameraUtility.SetRotatorInGravity(base.Owner.Camera.DesiredCamera.ArmRotation, TmpRotator);
			}
			base.Owner.Camera.IsModifiedArmRotationPitch = true;
			base.Owner.Camera.IsModifiedArmRotationYaw = true;
			if (ElapseTime > base.Owner.FadeInCenterTime)
			{
				base.StateMachine.Switch(ECameraState.Ready);
			}
		}
	}

	public class ReadyState : StateBase<CameraClimbController, ECameraState>
	{
		private float ElapseTime;

		public ReadyState(CameraClimbController owner, ECameraState state, StateMachine<CameraClimbController, ECameraState>? stateMachine = null)
			: base(owner, state, stateMachine)
		{
		}

		protected override void OnEnter(ECameraState? lastState)
		{
			ElapseTime = 0f;
		}

		protected override void OnUpdate(float delta)
		{
			if (base.Owner.Camera.IsModifiedArmRotationPitch || base.Owner.Camera.IsModifiedArmRotationYaw)
			{
				base.StateMachine.Switch(ECameraState.Default);
				return;
			}
			if (!base.Owner.IsMoving)
			{
				ElapseTime = 0f;
				return;
			}
			ElapseTime += delta * base.Owner.ElapseTimeScale;
			if (ElapseTime > base.Owner.MoveDelayTime)
			{
				base.StateMachine.Switch(ECameraState.Adjust);
			}
		}
	}

	public class AdjustState(CameraClimbController owner, ECameraState state, StateMachine<CameraClimbController, ECameraState>? stateMachine = null) : StateBase<CameraClimbController, ECameraState>(owner, state, stateMachine)
	{
		private bool Applicable;

		private readonly Vector PlayerFacing = Vector.Create();

		private readonly Vector CameraFacing = Vector.Create();

		protected override void OnEnter(ECameraState? lastState)
		{
			Applicable = false;
		}

		protected override void OnUpdate(float delta)
		{
			if (base.Owner.Camera.IsModifiedArmRotationPitch || base.Owner.Camera.IsModifiedArmRotationYaw)
			{
				base.StateMachine.Switch(ECameraState.Default);
				return;
			}
			if (!base.Owner.IsMoving)
			{
				base.StateMachine.Switch(ECameraState.FadeOut);
				return;
			}
			base.Owner.Camera.PlayerRotator.Vector(PlayerFacing);
			base.Owner.UpdateInterp(delta, base.Owner.DefaultInterpSpeed, base.Owner.MoveDirection);
			base.Owner.Camera.DesiredCamera.ArmRotation.Vector(CameraFacing);
			if (!base.Owner.Camera.IsInNormalGravityMode())
			{
				CameraUtility.GetVectorInGravity(PlayerFacing, PlayerFacing);
				CameraUtility.GetVectorInGravity(CameraFacing, CameraFacing);
			}
			bool flag = Math.Abs(Math.Acos(Vector.DotProduct(PlayerFacing, CameraFacing)) * 57.295780181884766) <= (double)base.Owner.ApplicableAngleWithCharacter;
			if (!flag && Applicable)
			{
				Vector val = Vector.Create();
				PlayerFacing.CrossProduct(CameraFacing, val);
				Vector val2 = Vector.Create();
				if (val.Normalize(9.99999993922529E-09))
				{
					PlayerFacing.RotateAngleAxis((double)base.Owner.ApplicableAngleWithCharacter, val, val2);
				}
				else
				{
					val2.DeepCopy(PlayerFacing);
				}
				val2.Rotation((IRotator)(object)base.Owner.Camera.DesiredCamera.ArmRotation);
				base.Owner.Camera.IsModifiedArmRotationPitch = true;
				base.Owner.Camera.IsModifiedArmRotationYaw = true;
				Applicable = true;
			}
			else
			{
				Applicable = flag;
			}
			if (!MathUtils.Instance.IsNearlyEqual((double)base.Owner.Camera.CurrentCamera.ArmLength, (double)base.Owner.DefaultArmLength, (double?)null))
			{
				float num = base.Owner.DefaultArmLength - base.Owner.Camera.CurrentCamera.ArmLength;
				float num2 = base.Owner.ArmLengthSpeed * delta;
				if (Math.Abs(num2) > Math.Abs(num))
				{
					base.Owner.Camera.DesiredCamera.ArmLength = base.Owner.DefaultArmLength;
				}
				else
				{
					num2 = ((num > 0f) ? num2 : (0f - num2));
					base.Owner.Camera.DesiredCamera.ArmLength = base.Owner.Camera.CurrentCamera.ArmLength + num2;
				}
				base.Owner.Camera.IsModifiedArmLength = true;
			}
		}
	}

	public class FadeOutState : StateBase<CameraClimbController, ECameraState>
	{
		private float ElapseTime;

		public FadeOutState(CameraClimbController owner, ECameraState state, StateMachine<CameraClimbController, ECameraState>? stateMachine = null)
			: base(owner, state, stateMachine)
		{
		}

		protected override void OnEnter(ECameraState? state)
		{
			ElapseTime = 0f;
		}

		protected override void OnUpdate(float delta)
		{
			if (base.Owner.Camera.IsModifiedArmRotationPitch || base.Owner.Camera.IsModifiedArmRotationYaw)
			{
				base.StateMachine.Switch(ECameraState.Default);
				return;
			}
			if (base.Owner.IsMoving)
			{
				base.StateMachine.Switch(ECameraState.Adjust);
				return;
			}
			if (ElapseTime >= base.Owner.FadeOutDuration)
			{
				base.StateMachine.Switch(ECameraState.Ready);
				return;
			}
			ElapseTime += delta;
			float interpSpeed = MathUtils.Instance.RangeClamp(ElapseTime, 0f, base.Owner.FadeOutDuration, base.Owner.DefaultInterpSpeed, 0f);
			base.Owner.UpdateInterp(delta, interpSpeed, base.Owner.MoveDirection);
		}
	}

	public class ReachThePeakState(CameraClimbController owner, ECameraState state, StateMachine<CameraClimbController, ECameraState>? stateMachine = null) : StateBase<CameraClimbController, ECameraState>(owner, state, stateMachine)
	{
		private readonly Vector TargetLookAt = Vector.Create();

		private readonly Rotator TargetRotator = Rotator.Create();

		protected override void OnEnter(ECameraState? state)
		{
			TargetRotator.DeepCopy(base.Owner.Camera.PlayerRotator);
			TargetRotator.Pitch = base.Owner.ReachThePeakPitch;
			TargetRotator.Vector(TargetLookAt);
		}

		protected override void OnUpdate(float delta)
		{
			if (base.Owner.Camera.IsModifiedArmRotationPitch || base.Owner.Camera.IsModifiedArmRotationYaw)
			{
				base.StateMachine.Switch(ECameraState.Default);
			}
			else
			{
				base.Owner.UpdateInterp(delta, base.Owner.ReachThePeakSpeed, TargetLookAt);
			}
		}
	}

	public const bool IsDebug = false;

	public float FadeOutDuration;

	public float PrepTime;

	public float MoveDelayTime;

	public float DefaultInterpSpeed;

	public float ReferToMoveSpeed;

	public float AdditionalArmLength;

	public float FadeInCenterTime;

	public float CenterStateBlendInExp;

	public float DefaultArmLength;

	public float ArmLengthSpeed;

	public float DesiredAngle;

	public float PitchUpRate;

	public float PitchDownRate;

	public float ApplicableAngleWithCharacter;

	public float StopInputDelay;

	public float ReachThePeakSpeed;

	public float ReachThePeakPitch;

	public float LargeAngleTurnThreshold;

	public float LargeAngleTurnDelay;

	public float StartInputDelay;

	public float ElapseTimeScale = 1f;

	public bool IsMoving;

	private readonly Vector LastValidInput = Vector.Create();

	private float NextChangeInputTime;

	private float NextStopTime;

	public readonly Vector MoveDirection = Vector.Create();

	private readonly StateMachine<CameraClimbController, ECameraState> StateMachine;

	private readonly Vector ActorForwardInGravity = Vector.Create();

	private readonly Vector MoveDirectionInGravity = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	public override string Name()
	{
		return "ClimbController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraClimb.退出攀爬淡出时间, "FadeOutDuration");
		SetConfigMap(EFightCameraClimb.无操作等待时间, "PrepTime");
		SetConfigMap(EFightCameraClimb.持续移动进入修正时间, "MoveDelayTime");
		SetConfigMap(EFightCameraClimb.镜头角度插值速度, "DefaultInterpSpeed");
		SetConfigMap(EFightCameraClimb.角色移动基准速度, "ReferToMoveSpeed");
		SetConfigMap(EFightCameraClimb.进入攀爬增加臂长, "AdditionalArmLength");
		SetConfigMap(EFightCameraClimb.进入攀爬修正时间, "FadeInCenterTime");
		SetConfigMap(EFightCameraClimb.进入攀爬淡出系数, "CenterStateBlendInExp");
		SetConfigMap(EFightCameraClimb.攀爬基准臂长, "DefaultArmLength");
		SetConfigMap(EFightCameraClimb.臂长插值速度, "ArmLengthSpeed");
		SetConfigMap(EFightCameraClimb.镜头预期朝向与角色移动方向夹角, "DesiredAngle");
		SetConfigMap(EFightCameraClimb.镜头预期朝向仰视角压缩倍率, "PitchUpRate");
		SetConfigMap(EFightCameraClimb.镜头预期朝向俯视角压缩倍率, "PitchDownRate");
		SetConfigMap(EFightCameraClimb.镜头预期朝向和角色面朝方向夹角合法范围, "ApplicableAngleWithCharacter");
		SetConfigMap(EFightCameraClimb.登顶镜头插值速度, "ReachThePeakSpeed");
		SetConfigMap(EFightCameraClimb.登顶镜头预期Pitch, "ReachThePeakPitch");
		SetConfigMap(EFightCameraClimb.大跨度输入角度阈值, "LargeAngleTurnThreshold");
		SetConfigMap(EFightCameraClimb.大跨度输入角度延迟响应时间, "LargeAngleTurnDelay");
		SetConfigMap(EFightCameraClimb.输入粘滞时间, "StopInputDelay");
		SetConfigMap(EFightCameraClimb.停止输入延迟响应时间, "StartInputDelay");
	}

	public CameraClimbController(FightCameraLogicComponent camera)
		: base(camera)
	{
		StateMachine = new StateMachine<CameraClimbController, ECameraState>(this, (Action<ECameraState, ECameraState>)null);
		StateMachine.AddState<DefaultState>(ECameraState.Default, (IEntityArgs)null);
		StateMachine.AddState<CenterState>(ECameraState.Center, (IEntityArgs)null);
		StateMachine.AddState<ReadyState>(ECameraState.Ready, (IEntityArgs)null);
		StateMachine.AddState<AdjustState>(ECameraState.Adjust, (IEntityArgs)null);
		StateMachine.AddState<FadeOutState>(ECameraState.FadeOut, (IEntityArgs)null);
		StateMachine.AddState<ReachThePeakState>(ECameraState.ReachThePeak, (IEntityArgs)null);
		StateMachine.Start(ECameraState.Default);
	}

	protected override void OnEnable()
	{
		EExitClimb exitClimbType = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterClimbComponent>().GetExitClimbType();
		if (CheckReachThePeak(exitClimbType))
		{
			StateMachine.Switch(ECameraState.Default);
		}
		else
		{
			StateMachine.Switch(ECameraState.Center);
		}
		Camera.CameraAdjustController.Lock(this);
		Camera.CameraAutoController.Lock(this);
		Camera.CameraSidestepController.Lock(this);
		LastValidInput.Reset();
		NextChangeInputTime = (float)(Time.Instance.Now + (double)(StartInputDelay * (float)TimeUtil.Instance.InverseMillisecond));
		NextStopTime = 0f;
		IsMoving = false;
		EventSystem.Instance.Add<int, EExitClimb>(EEventName.CharClimbStartExit, OnCharClimbStartExit);
	}

	protected override void OnDisable()
	{
		Camera.CameraAdjustController.Unlock(this);
		Camera.CameraAutoController.Unlock(this);
		Camera.CameraSidestepController.Unlock(this);
		if (EventSystem.Instance.Has<int, EExitClimb>(EEventName.CharClimbStartExit, OnCharClimbStartExit))
		{
			EventSystem.Instance.Remove<int, EExitClimb>(EEventName.CharClimbStartExit, OnCharClimbStartExit);
		}
	}

	protected override bool UpdateCustomEnableCondition()
	{
		return Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]);
	}

	protected override void UpdateInternal(float deltaSeconds)
	{
		((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetMoveVector(TmpVector);
		if (CheckStateMayChange(TmpVector))
		{
			if (Time.Instance.Now > (double)NextChangeInputTime)
			{
				LastValidInput.DeepCopy(TmpVector);
				TmpVector.Set(0.0, LastValidInput.Y, LastValidInput.X);
				Camera.Character.CharacterActorComponent.ActorQuatProxy.RotateVector(TmpVector, MoveDirection);
				IsMoving = true;
				float speed = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterMoveComponent>().Speed;
				ElapseTimeScale = ((speed > ReferToMoveSpeed) ? (speed / ReferToMoveSpeed) : 1f);
				NextChangeInputTime = (float)(Time.Instance.Now + (double)(LargeAngleTurnDelay * (float)TimeUtil.Instance.InverseMillisecond));
			}
			else if (IsMoving && Time.Instance.Now > (double)NextStopTime)
			{
				IsMoving = false;
				NextChangeInputTime = (float)(Time.Instance.Now + (double)(StartInputDelay * (float)TimeUtil.Instance.InverseMillisecond));
			}
		}
		else if (IsMoving)
		{
			float speed2 = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterMoveComponent>().Speed;
			ElapseTimeScale = ((speed2 > ReferToMoveSpeed) ? (speed2 / ReferToMoveSpeed) : 1f);
		}
		StateMachine.Update(deltaSeconds);
	}

	private bool CheckStateMayChange(Vector inputDirect)
	{
		bool flag = inputDirect.X != 0.0 || inputDirect.Y != 0.0;
		if (IsMoving)
		{
			if (flag)
			{
				NextStopTime = (float)(Time.Instance.Now + (double)(StopInputDelay * (float)TimeUtil.Instance.InverseMillisecond));
				if (LastValidInput.X * inputDirect.X + LastValidInput.Y * inputDirect.Y > Math.Cos(LargeAngleTurnThreshold * ((float)Math.PI / 180f)))
				{
					NextChangeInputTime = (float)(Time.Instance.Now + (double)(LargeAngleTurnDelay * (float)TimeUtil.Instance.InverseMillisecond));
					float speed = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterMoveComponent>().Speed;
					ElapseTimeScale = ((speed > ReferToMoveSpeed) ? (speed / ReferToMoveSpeed) : 1f);
					return false;
				}
			}
			else
			{
				NextChangeInputTime = (float)(Time.Instance.Now + (double)(LargeAngleTurnDelay * (float)TimeUtil.Instance.InverseMillisecond));
			}
		}
		else
		{
			NextStopTime = (float)(Time.Instance.Now + (double)(StopInputDelay * (float)TimeUtil.Instance.InverseMillisecond));
			if (!flag)
			{
				NextChangeInputTime = (float)(Time.Instance.Now + (double)(StartInputDelay * (float)TimeUtil.Instance.InverseMillisecond));
				return false;
			}
		}
		return true;
	}

	public void UpdateInterp(float deltaTime, float interpSpeed, Vector moveDirection)
	{
		CameraUtility.GetVectorInGravity(Camera.Character.CharacterActorComponent.ActorForwardProxy, ActorForwardInGravity);
		CameraUtility.GetVectorInGravity(moveDirection, MoveDirectionInGravity);
		TmpVector.DeepCopy(ActorForwardInGravity);
		TmpVector2.DeepCopy(MoveDirectionInGravity);
		if (Math.Abs(Math.Acos(TmpVector.DotProduct(TmpVector2)) * 57.295780181884766) > (double)DesiredAngle)
		{
			TmpVector.CrossProduct(TmpVector2, TmpVector2);
			TmpVector2.CrossProduct(TmpVector, TmpVector2);
			float num = DesiredAngle * ((float)Math.PI / 180f);
			TmpVector.MultiplyEqual(Math.Cos(num));
			TmpVector2.MultiplyEqual(Math.Sin(num));
			TmpVector.AdditionEqual(TmpVector2);
		}
		else
		{
			TmpVector.DeepCopy(MoveDirectionInGravity);
		}
		if (Camera.IsInNormalGravityMode())
		{
			Camera.CurrentCamera.ArmRotation.Vector(TmpVector2);
		}
		else
		{
			CameraUtility.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, TmpRotator);
			TmpRotator.Vector(TmpVector2);
		}
		double num2 = TmpVector2.X * ActorForwardInGravity.Y - TmpVector2.Y * ActorForwardInGravity.X;
		double num3 = TmpVector2.X * TmpVector.Y - TmpVector2.Y * TmpVector.X;
		double num4 = TmpVector.X * ActorForwardInGravity.Y - TmpVector.Y * ActorForwardInGravity.X;
		bool flag = num2 * num3 < 0.0 && num2 * num4 < 0.0;
		MathUtils.Instance.LerpDirect2dByMaxAngle(TmpVector2, TmpVector, (double)((TmpVector.Z < 0.0) ? PitchDownRate : PitchUpRate), (double)(deltaTime * interpSpeed * ElapseTimeScale), flag, TmpVector);
		if (Camera.IsInNormalGravityMode())
		{
			Rotator armRotation = Camera.DesiredCamera.ArmRotation;
			MathUtils.Instance.LookRotationForwardFirst(TmpVector, Vector.UpVectorProxy, (object)armRotation);
		}
		else
		{
			TmpVector.Rotation((IRotator)(object)TmpRotator);
			CameraUtility.SetRotatorInGravity(Camera.DesiredCamera.ArmRotation, TmpRotator);
		}
		Camera.IsModifiedArmRotationPitch = true;
		Camera.IsModifiedArmRotationYaw = true;
	}

	public void OnCharClimbStartExit(int charId, EExitClimb exitClimbType)
	{
		if (Camera.CharacterEntityHandle.Id == charId && CheckReachThePeak(exitClimbType))
		{
			if (StateMachine.CurrentState == ECameraState.Adjust)
			{
				StateMachine.Switch(ECameraState.ReachThePeak);
			}
			else if (StateMachine.CurrentState == ECameraState.Center)
			{
				StateMachine.Switch(ECameraState.Default);
			}
		}
	}

	private bool CheckReachThePeak(EExitClimb exitClimbType)
	{
		if (exitClimbType == EExitClimb.到顶退出 || exitClimbType - 7 <= EExitClimb.到顶退出)
		{
			return true;
		}
		return false;
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "FadeOutDuration":
			value = FadeOutDuration;
			return true;
		case "PrepTime":
			value = PrepTime;
			return true;
		case "MoveDelayTime":
			value = MoveDelayTime;
			return true;
		case "DefaultInterpSpeed":
			value = DefaultInterpSpeed;
			return true;
		case "ReferToMoveSpeed":
			value = ReferToMoveSpeed;
			return true;
		case "AdditionalArmLength":
			value = AdditionalArmLength;
			return true;
		case "FadeInCenterTime":
			value = FadeInCenterTime;
			return true;
		case "CenterStateBlendInExp":
			value = CenterStateBlendInExp;
			return true;
		case "DefaultArmLength":
			value = DefaultArmLength;
			return true;
		case "ArmLengthSpeed":
			value = ArmLengthSpeed;
			return true;
		case "DesiredAngle":
			value = DesiredAngle;
			return true;
		case "PitchUpRate":
			value = PitchUpRate;
			return true;
		case "PitchDownRate":
			value = PitchDownRate;
			return true;
		case "ApplicableAngleWithCharacter":
			value = ApplicableAngleWithCharacter;
			return true;
		case "StopInputDelay":
			value = StopInputDelay;
			return true;
		case "ReachThePeakSpeed":
			value = ReachThePeakSpeed;
			return true;
		case "ReachThePeakPitch":
			value = ReachThePeakPitch;
			return true;
		case "LargeAngleTurnThreshold":
			value = LargeAngleTurnThreshold;
			return true;
		case "LargeAngleTurnDelay":
			value = LargeAngleTurnDelay;
			return true;
		case "StartInputDelay":
			value = StartInputDelay;
			return true;
		case "ElapseTimeScale":
			value = ElapseTimeScale;
			return true;
		case "IsMoving":
			value = IsMoving;
			return true;
		case "LastValidInput":
			value = LastValidInput;
			return true;
		case "NextChangeInputTime":
			value = NextChangeInputTime;
			return true;
		case "NextStopTime":
			value = NextStopTime;
			return true;
		case "MoveDirection":
			value = MoveDirection;
			return true;
		case "StateMachine":
			value = StateMachine;
			return true;
		case "ActorForwardInGravity":
			value = ActorForwardInGravity;
			return true;
		case "MoveDirectionInGravity":
			value = MoveDirectionInGravity;
			return true;
		case "TmpVector":
			value = TmpVector;
			return true;
		case "TmpVector2":
			value = TmpVector2;
			return true;
		case "TmpRotator":
			value = TmpRotator;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		switch (key)
		{
		case "FadeOutDuration":
		{
			float nextStopTime;
			if (value is double num13)
			{
				nextStopTime = (float)num13;
			}
			else if (value is float num14)
			{
				nextStopTime = num14;
			}
			else if (value is int num15)
			{
				nextStopTime = num15;
			}
			else
			{
				nextStopTime = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			FadeOutDuration = nextStopTime;
			break;
		}
		case "PrepTime":
		{
			float nextStopTime;
			if (value is double num49)
			{
				nextStopTime = (float)num49;
			}
			else if (value is float num50)
			{
				nextStopTime = num50;
			}
			else if (value is int num51)
			{
				nextStopTime = num51;
			}
			else
			{
				nextStopTime = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			PrepTime = nextStopTime;
			break;
		}
		case "MoveDelayTime":
		{
			float nextStopTime;
			if (value is double num5)
			{
				nextStopTime = (float)num5;
			}
			else if (value is float num6)
			{
				nextStopTime = num6;
			}
			else if (value is int num7)
			{
				nextStopTime = num7;
			}
			else
			{
				nextStopTime = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			MoveDelayTime = nextStopTime;
			break;
		}
		case "DefaultInterpSpeed":
		{
			float nextStopTime;
			if (value is double num85)
			{
				nextStopTime = (float)num85;
			}
			else if (value is float num86)
			{
				nextStopTime = num86;
			}
			else if (value is int num87)
			{
				nextStopTime = num87;
			}
			else
			{
				nextStopTime = ((!(value is long num88)) ? ((float)value) : ((float)num88));
			}
			DefaultInterpSpeed = nextStopTime;
			break;
		}
		case "ReferToMoveSpeed":
		{
			float nextStopTime;
			if (value is double num29)
			{
				nextStopTime = (float)num29;
			}
			else if (value is float num30)
			{
				nextStopTime = num30;
			}
			else if (value is int num31)
			{
				nextStopTime = num31;
			}
			else
			{
				nextStopTime = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			ReferToMoveSpeed = nextStopTime;
			break;
		}
		case "AdditionalArmLength":
		{
			float nextStopTime;
			if (value is double num25)
			{
				nextStopTime = (float)num25;
			}
			else if (value is float num26)
			{
				nextStopTime = num26;
			}
			else if (value is int num27)
			{
				nextStopTime = num27;
			}
			else
			{
				nextStopTime = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			AdditionalArmLength = nextStopTime;
			break;
		}
		case "FadeInCenterTime":
		{
			float nextStopTime;
			if (value is double num65)
			{
				nextStopTime = (float)num65;
			}
			else if (value is float num66)
			{
				nextStopTime = num66;
			}
			else if (value is int num67)
			{
				nextStopTime = num67;
			}
			else
			{
				nextStopTime = ((!(value is long num68)) ? ((float)value) : ((float)num68));
			}
			FadeInCenterTime = nextStopTime;
			break;
		}
		case "CenterStateBlendInExp":
		{
			float nextStopTime;
			if (value is double num61)
			{
				nextStopTime = (float)num61;
			}
			else if (value is float num62)
			{
				nextStopTime = num62;
			}
			else if (value is int num63)
			{
				nextStopTime = num63;
			}
			else
			{
				nextStopTime = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			CenterStateBlendInExp = nextStopTime;
			break;
		}
		case "DefaultArmLength":
		{
			float nextStopTime;
			if (value is double num37)
			{
				nextStopTime = (float)num37;
			}
			else if (value is float num38)
			{
				nextStopTime = num38;
			}
			else if (value is int num39)
			{
				nextStopTime = num39;
			}
			else
			{
				nextStopTime = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			DefaultArmLength = nextStopTime;
			break;
		}
		case "ArmLengthSpeed":
		{
			float nextStopTime;
			if (value is double num45)
			{
				nextStopTime = (float)num45;
			}
			else if (value is float num46)
			{
				nextStopTime = num46;
			}
			else if (value is int num47)
			{
				nextStopTime = num47;
			}
			else
			{
				nextStopTime = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			ArmLengthSpeed = nextStopTime;
			break;
		}
		case "DesiredAngle":
		{
			float nextStopTime;
			if (value is double num9)
			{
				nextStopTime = (float)num9;
			}
			else if (value is float num10)
			{
				nextStopTime = num10;
			}
			else if (value is int num11)
			{
				nextStopTime = num11;
			}
			else
			{
				nextStopTime = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			DesiredAngle = nextStopTime;
			break;
		}
		case "PitchUpRate":
		{
			float nextStopTime;
			if (value is double num53)
			{
				nextStopTime = (float)num53;
			}
			else if (value is float num54)
			{
				nextStopTime = num54;
			}
			else if (value is int num55)
			{
				nextStopTime = num55;
			}
			else
			{
				nextStopTime = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			PitchUpRate = nextStopTime;
			break;
		}
		case "PitchDownRate":
		{
			float nextStopTime;
			if (value is double num21)
			{
				nextStopTime = (float)num21;
			}
			else if (value is float num22)
			{
				nextStopTime = num22;
			}
			else if (value is int num23)
			{
				nextStopTime = num23;
			}
			else
			{
				nextStopTime = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			PitchDownRate = nextStopTime;
			break;
		}
		case "ApplicableAngleWithCharacter":
		{
			float nextStopTime;
			if (value is double num57)
			{
				nextStopTime = (float)num57;
			}
			else if (value is float num58)
			{
				nextStopTime = num58;
			}
			else if (value is int num59)
			{
				nextStopTime = num59;
			}
			else
			{
				nextStopTime = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			ApplicableAngleWithCharacter = nextStopTime;
			break;
		}
		case "StopInputDelay":
		{
			float nextStopTime;
			if (value is double num17)
			{
				nextStopTime = (float)num17;
			}
			else if (value is float num18)
			{
				nextStopTime = num18;
			}
			else if (value is int num19)
			{
				nextStopTime = num19;
			}
			else
			{
				nextStopTime = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			StopInputDelay = nextStopTime;
			break;
		}
		case "ReachThePeakSpeed":
		{
			float nextStopTime;
			if (value is double num77)
			{
				nextStopTime = (float)num77;
			}
			else if (value is float num78)
			{
				nextStopTime = num78;
			}
			else if (value is int num79)
			{
				nextStopTime = num79;
			}
			else
			{
				nextStopTime = ((!(value is long num80)) ? ((float)value) : ((float)num80));
			}
			ReachThePeakSpeed = nextStopTime;
			break;
		}
		case "ReachThePeakPitch":
		{
			float nextStopTime;
			if (value is double num89)
			{
				nextStopTime = (float)num89;
			}
			else if (value is float num90)
			{
				nextStopTime = num90;
			}
			else if (value is int num91)
			{
				nextStopTime = num91;
			}
			else
			{
				nextStopTime = ((!(value is long num92)) ? ((float)value) : ((float)num92));
			}
			ReachThePeakPitch = nextStopTime;
			break;
		}
		case "LargeAngleTurnThreshold":
		{
			float nextStopTime;
			if (value is double num73)
			{
				nextStopTime = (float)num73;
			}
			else if (value is float num74)
			{
				nextStopTime = num74;
			}
			else if (value is int num75)
			{
				nextStopTime = num75;
			}
			else
			{
				nextStopTime = ((!(value is long num76)) ? ((float)value) : ((float)num76));
			}
			LargeAngleTurnThreshold = nextStopTime;
			break;
		}
		case "LargeAngleTurnDelay":
		{
			float nextStopTime;
			if (value is double num69)
			{
				nextStopTime = (float)num69;
			}
			else if (value is float num70)
			{
				nextStopTime = num70;
			}
			else if (value is int num71)
			{
				nextStopTime = num71;
			}
			else
			{
				nextStopTime = ((!(value is long num72)) ? ((float)value) : ((float)num72));
			}
			LargeAngleTurnDelay = nextStopTime;
			break;
		}
		case "StartInputDelay":
		{
			float nextStopTime;
			if (value is double num33)
			{
				nextStopTime = (float)num33;
			}
			else if (value is float num34)
			{
				nextStopTime = num34;
			}
			else if (value is int num35)
			{
				nextStopTime = num35;
			}
			else
			{
				nextStopTime = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			StartInputDelay = nextStopTime;
			break;
		}
		case "ElapseTimeScale":
		{
			float nextStopTime;
			if (value is double num81)
			{
				nextStopTime = (float)num81;
			}
			else if (value is float num82)
			{
				nextStopTime = num82;
			}
			else if (value is int num83)
			{
				nextStopTime = num83;
			}
			else
			{
				nextStopTime = ((!(value is long num84)) ? ((float)value) : ((float)num84));
			}
			ElapseTimeScale = nextStopTime;
			break;
		}
		case "IsMoving":
			IsMoving = (bool)value;
			break;
		case "NextChangeInputTime":
		{
			float nextStopTime;
			if (value is double num41)
			{
				nextStopTime = (float)num41;
			}
			else if (value is float num42)
			{
				nextStopTime = num42;
			}
			else if (value is int num43)
			{
				nextStopTime = num43;
			}
			else
			{
				nextStopTime = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			NextChangeInputTime = nextStopTime;
			break;
		}
		case "NextStopTime":
		{
			float nextStopTime;
			if (value is double num)
			{
				nextStopTime = (float)num;
			}
			else if (value is float num2)
			{
				nextStopTime = num2;
			}
			else if (value is int num3)
			{
				nextStopTime = num3;
			}
			else
			{
				nextStopTime = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			NextStopTime = nextStopTime;
			break;
		}
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("FadeOutDuration", FadeOutDuration);
		yield return ("PrepTime", PrepTime);
		yield return ("MoveDelayTime", MoveDelayTime);
		yield return ("DefaultInterpSpeed", DefaultInterpSpeed);
		yield return ("ReferToMoveSpeed", ReferToMoveSpeed);
		yield return ("AdditionalArmLength", AdditionalArmLength);
		yield return ("FadeInCenterTime", FadeInCenterTime);
		yield return ("CenterStateBlendInExp", CenterStateBlendInExp);
		yield return ("DefaultArmLength", DefaultArmLength);
		yield return ("ArmLengthSpeed", ArmLengthSpeed);
		yield return ("DesiredAngle", DesiredAngle);
		yield return ("PitchUpRate", PitchUpRate);
		yield return ("PitchDownRate", PitchDownRate);
		yield return ("ApplicableAngleWithCharacter", ApplicableAngleWithCharacter);
		yield return ("StopInputDelay", StopInputDelay);
		yield return ("ReachThePeakSpeed", ReachThePeakSpeed);
		yield return ("ReachThePeakPitch", ReachThePeakPitch);
		yield return ("LargeAngleTurnThreshold", LargeAngleTurnThreshold);
		yield return ("LargeAngleTurnDelay", LargeAngleTurnDelay);
		yield return ("StartInputDelay", StartInputDelay);
		yield return ("ElapseTimeScale", ElapseTimeScale);
		yield return ("IsMoving", IsMoving);
		yield return ("LastValidInput", LastValidInput);
		yield return ("NextChangeInputTime", NextChangeInputTime);
		yield return ("NextStopTime", NextStopTime);
		yield return ("MoveDirection", MoveDirection);
		yield return ("StateMachine", StateMachine);
		yield return ("ActorForwardInGravity", ActorForwardInGravity);
		yield return ("MoveDirectionInGravity", MoveDirectionInGravity);
		yield return ("TmpVector", TmpVector);
		yield return ("TmpVector2", TmpVector2);
		yield return ("TmpRotator", TmpRotator);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
