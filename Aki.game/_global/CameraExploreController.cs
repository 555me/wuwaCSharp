using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraExploreController : CameraControllerBase, ICanGetConfigMapValue
{
	public enum ECameraState
	{
		Default,
		ReadyAdjust,
		Adjust
	}

	public class DefaultState : StateBase<CameraExploreController, ECameraState>
	{
		public DefaultState(CameraExploreController owner, ECameraState state, StateMachine<CameraExploreController, ECameraState>? stateMachine = null)
			: base(owner, state, stateMachine)
		{
		}

		protected override void OnUpdate(float delta)
		{
			if (base.Owner.CheckAdjust())
			{
				base.StateMachine.Switch(ECameraState.ReadyAdjust);
			}
		}
	}

	public class ReadyAdjustState : StateBase<CameraExploreController, ECameraState>
	{
		private double ElapseTime;

		public ReadyAdjustState(CameraExploreController owner, ECameraState state, StateMachine<CameraExploreController, ECameraState>? stateMachine = null)
			: base(owner, state, stateMachine)
		{
		}

		protected override void OnEnter(ECameraState? state)
		{
			ElapseTime = 0.0;
		}

		protected override void OnUpdate(float delta)
		{
			ElapseTime += delta;
			if (!base.Owner.CheckAdjust())
			{
				base.StateMachine.Switch(ECameraState.Default);
			}
			else if (ElapseTime >= base.Owner.PrepTime)
			{
				base.StateMachine.Switch(ECameraState.Adjust);
			}
		}
	}

	public class AdjustState(CameraExploreController owner, ECameraState state, StateMachine<CameraExploreController, ECameraState>? stateMachine = null) : StateBase<CameraExploreController, ECameraState>(owner, state, stateMachine)
	{
		private double MoveDistance;

		private readonly Vector LastCharacterPosition = Vector.Create();

		private readonly Vector LookAtVector = Vector.Create();

		private double CharacterStartDistance;

		private bool Positive;

		private double AdjustBeginRotatorPitch;

		private double AdjustDesiredRotatorPitch;

		public Vector CurrentCameraArmOffset = Vector.Create();

		private readonly Vector StartCameraArmOffset = Vector.Create();

		private double AdjustBeginRotatorYaw;

		private double AdjustDesiredRotatorYaw;

		private double AdjustBeginArmLength;

		private double AdjustDesiredArmLength;

		private readonly Rotator TmpRotator = Rotator.Create();

		private double Sign => Positive ? 1 : (-1);

		protected override void OnEnter(ECameraState? state)
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			StartCameraArmOffset.DeepCopy(CurrentCameraArmOffset);
			MoveDistance = 0.0;
			Vector lastCharacterPosition = LastCharacterPosition;
			FVectorDouble val = ((AActor)base.Owner.Camera.Character).D_K2_GetActorLocation();
			lastCharacterPosition.FromUeVector(ref val);
			FRotator val2 = ((AActor)base.Owner.Camera.Character).K2_GetActorRotation();
			LookAtVector.DeepCopy(base.Owner.LookAtLocation1);
			LookAtVector.SubtractionEqual(base.Owner.LookAtLocation2);
			Positive = Vector.DotProduct(LookAtVector, Vector.Create((IVector)(object)val2.Vector())) > 0.0;
			LookAtVector.Normalize(9.999999747378752E-05);
			Vector val3 = Vector.Create();
			val3.DeepCopy(LastCharacterPosition);
			val3.SubtractionEqual(base.Owner.LookAtLocation1);
			CharacterStartDistance = Vector.DotProduct(LookAtVector, val3);
			if (base.Owner.HasLookAtPoint)
			{
				CalculateDesiredRotation();
			}
			CalculateDesiredArmLength();
		}

		public override bool CanReEnter()
		{
			return true;
		}

		protected override void OnReEnter()
		{
			((StateBase<CameraExploreController, ECameraState>)(object)this).OnEnter((ECameraState?)null);
		}

		protected override void OnUpdate(float delta)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			if (!base.Owner.CheckAdjust())
			{
				base.StateMachine.Switch(ECameraState.Default);
				return;
			}
			Vector val = Vector.Create((IVector)(object)((AActor)base.Owner.Camera.Character).D_K2_GetActorLocation());
			UpdateMoveDistance(val);
			Interpolate();
			LastCharacterPosition.DeepCopy(val);
		}

		private void UpdateMoveDistance(Vector charPosition)
		{
			if (!charPosition.Equals(LastCharacterPosition, 0.0001))
			{
				if (!base.Owner.HasLookAtPoint)
				{
					Vector val = Vector.Create();
					val.DeepCopy(charPosition);
					val.SubtractionEqual(base.Owner.LookAtLocation1);
					double num = Vector.DotProduct(LookAtVector, val);
					MoveDistance = (num - CharacterStartDistance) * Sign;
				}
				else
				{
					MoveDistance += Vector.Dist(charPosition, LastCharacterPosition);
				}
			}
		}

		private void CalculateDesiredRotation()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			Vector val = Vector.Create((IVector)(object)base.Owner.Camera.PlayerLocation);
			FRotator val2 = ((AActor)base.Owner.Camera.CameraActor).K2_GetActorRotation();
			Vector val3 = Vector.Create((IVector)(object)val2.Vector());
			Vector val4 = (Positive ? base.Owner.LookAtLocation1 : base.Owner.LookAtLocation2);
			Vector val5 = Vector.Create();
			val4.SubtractionEqual(val);
			double num = val5.CosineAngle2D(val3, 9.999999747378752E-05);
			double num2 = val5.SineAngle2D(val3, 9.999999747378752E-05);
			AdjustBeginRotatorYaw = base.Owner.Camera.CameraRotationInGravity.Yaw;
			val5.Rotation((IRotator)(object)TmpRotator);
			AdjustDesiredRotatorYaw = CameraUtility.GetYawInGravity(TmpRotator);
			if (num2 < 0.0)
			{
				if (num > Math.Cos(base.Owner.CheckAdjustYawAngleMin * 0.01745329238474369))
				{
					AdjustDesiredRotatorYaw += base.Owner.CheckAdjustYawAngleMin;
				}
				else if (num < Math.Cos(base.Owner.CheckAdjustYawAngleMax * 0.01745329238474369))
				{
					AdjustDesiredRotatorYaw += base.Owner.CheckAdjustYawAngleMax;
				}
				else
				{
					AdjustDesiredRotatorYaw = AdjustBeginRotatorYaw;
				}
			}
			else if (num > Math.Cos(base.Owner.CheckAdjustYawAngleMin * 0.01745329238474369))
			{
				AdjustDesiredRotatorYaw -= base.Owner.CheckAdjustYawAngleMin;
			}
			else if (num < Math.Cos(base.Owner.CheckAdjustYawAngleMax * 0.01745329238474369))
			{
				AdjustDesiredRotatorYaw -= base.Owner.CheckAdjustYawAngleMax;
			}
			else
			{
				AdjustDesiredRotatorYaw = AdjustBeginRotatorYaw;
			}
			if (AdjustBeginRotatorYaw - AdjustDesiredRotatorYaw > 180.0)
			{
				AdjustDesiredRotatorYaw += 360.0;
			}
			else if (AdjustBeginRotatorYaw - AdjustDesiredRotatorYaw > 180.0)
			{
				AdjustDesiredRotatorYaw -= 360.0;
			}
			if (base.Owner.Camera.IsInNormalGravityMode())
			{
				AdjustBeginRotatorPitch = ((AActor)base.Owner.Camera.CameraActor).K2_GetActorRotation().Pitch;
				AdjustDesiredRotatorPitch = MathUtils.Instance.RangeClamp(val5.Z, base.Owner.DefaultPitchInRangeMin, base.Owner.DefaultPitchInRangeMax, base.Owner.DefaultPitchOutRangeMin, base.Owner.DefaultPitchOutRangeMax);
			}
			else
			{
				AdjustBeginRotatorPitch = base.Owner.Camera.CameraRotationInGravity.Pitch;
				AdjustDesiredRotatorPitch = MathUtils.Instance.RangeClamp((double)CameraUtility.GetZnInGravity(val5), base.Owner.DefaultPitchInRangeMin, base.Owner.DefaultPitchInRangeMax, base.Owner.DefaultPitchOutRangeMin, base.Owner.DefaultPitchOutRangeMax);
			}
		}

		private void CalculateDesiredArmLength()
		{
			AdjustBeginArmLength = base.Owner.Camera.DesiredCamera.ArmLength;
			if (AdjustBeginArmLength < base.Owner.ArmLengthMin)
			{
				AdjustDesiredArmLength = base.Owner.ArmLengthMin;
			}
			else if (AdjustBeginArmLength > base.Owner.ArmLengthMax)
			{
				AdjustDesiredArmLength = base.Owner.ArmLengthMax;
			}
			else
			{
				AdjustDesiredArmLength = AdjustBeginArmLength;
			}
		}

		private void Interpolate()
		{
			double num = ((base.Owner.FadeDistance > 0.0) ? (MoveDistance / base.Owner.FadeDistance) : 1.0);
			num = MathUtils.Instance.Clamp(num, 0.0, 1.0);
			if (base.Owner.HasLookAtPoint)
			{
				double num2 = MathUtils.Instance.LerpSin(AdjustBeginRotatorYaw, AdjustDesiredRotatorYaw, num);
				double num3 = MathUtils.Instance.LerpSin(AdjustBeginRotatorPitch, AdjustDesiredRotatorPitch, num);
				if (base.Owner.Camera.IsInNormalGravityMode())
				{
					base.Owner.Camera.DesiredCamera.ArmRotation.Set((float)num3, (float)num2, 0f);
				}
				else
				{
					TmpRotator.Set((float)num3, (float)num2, 0f);
					CameraUtility.SetRotatorInGravity(base.Owner.Camera.DesiredCamera.ArmRotation, TmpRotator);
				}
				base.Owner.Camera.IsModifiedArmRotationPitch = true;
				base.Owner.Camera.IsModifiedArmRotationYaw = true;
			}
			base.Owner.Camera.DesiredCamera.ArmLength = (float)MathUtils.Instance.RangeClamp(num, 0.0, 1.0, AdjustBeginArmLength, AdjustDesiredArmLength);
			base.Owner.Camera.IsModifiedArmLength = true;
		}
	}

	public double CheckAdjustYawAngleMin;

	public double CheckAdjustYawAngleMax;

	public double DefaultPitchInRangeMin;

	public double DefaultPitchInRangeMax;

	public double DefaultPitchOutRangeMin;

	public double DefaultPitchOutRangeMax;

	public double CheckCameraDirectionCos;

	public double CheckMoveDirectionCos;

	public readonly Vector LookAtLocation1 = Vector.Create();

	public readonly Vector LookAtLocation2 = Vector.Create();

	public readonly Vector LookAtDirection = Vector.Create();

	private readonly StateMachine<CameraExploreController, ECameraState> StateMachine;

	public double PrepTime;

	public double FadeDistance;

	public double ArmLengthMin;

	public double ArmLengthMax;

	private bool IsInTriggerRange;

	public bool HasLookAtPoint;

	private readonly Dictionary<int, (Nullable, Nullable, double, double, double, double)> InTriggerRangeSet = new Dictionary<int, (Nullable, Nullable, double, double, double, double)>();

	private int CurrentTriggerRangeId;

	public CameraExploreController(FightCameraLogicComponent camera)
		: base(camera)
	{
		StateMachine = new StateMachine<CameraExploreController, ECameraState>(this, (Action<ECameraState, ECameraState>)null);
		StateMachine.AddState<DefaultState>(ECameraState.Default, (IEntityArgs)null);
		StateMachine.AddState<ReadyAdjustState>(ECameraState.ReadyAdjust, (IEntityArgs)null);
		StateMachine.AddState<AdjustState>(ECameraState.Adjust, (IEntityArgs)null);
		StateMachine.Start(ECameraState.Default);
	}

	public override string Name()
	{
		return "ExploreController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraExplore.修正角度Min, "CheckAdjustYawAngleMin");
		SetConfigMap(EFightCameraExplore.修正角度Max, "CheckAdjustYawAngleMax");
		SetConfigMap(EFightCameraExplore.InRangeMin, "DefaultPitchInRangeMin");
		SetConfigMap(EFightCameraExplore.InRangeMax, "DefaultPitchInRangeMax");
		SetConfigMap(EFightCameraExplore.OutRangeMin, "DefaultPitchOutRangeMin");
		SetConfigMap(EFightCameraExplore.OutRangeMax, "DefaultPitchOutRangeMax");
		SetConfigMap(EFightCameraExplore.摄像机合法角度_移动方向_, "CheckCameraDirectionCos");
		SetConfigMap(EFightCameraExplore.移动方向合法角度_看向点方向_, "CheckMoveDirectionCos");
		RegisterPairConfigKey(EFightCameraExplore.修正角度Min, EFightCameraExplore.修正角度Max);
		RegisterPairConfigKey(EFightCameraExplore.InRangeMin, EFightCameraExplore.InRangeMax);
		RegisterPairConfigKey(EFightCameraExplore.OutRangeMin, EFightCameraExplore.OutRangeMax);
	}

	public void EnterCameraExplore(int id, Nullable lookAt1, Nullable lookAt2, float prepTime, float fadeDistance, float armLengthMin, float armLengthMax)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		CurrentTriggerRangeId = id;
		HasLookAtPoint = lookAt1.HasValue && lookAt2.HasValue;
		if (HasLookAtPoint)
		{
			Vector lookAtLocation = LookAtLocation1;
			FVectorDouble value = lookAt1.Value;
			lookAtLocation.FromUeVector(ref value);
			Vector lookAtLocation2 = LookAtLocation2;
			value = lookAt2.Value;
			lookAtLocation2.FromUeVector(ref value);
			LookAtDirection.DeepCopy(LookAtLocation1);
			LookAtDirection.SubtractionEqual(LookAtLocation2);
		}
		PrepTime = prepTime;
		FadeDistance = fadeDistance;
		ArmLengthMin = armLengthMin;
		ArmLengthMax = armLengthMax;
		InTriggerRangeSet[id] = (lookAt1, lookAt2, prepTime, fadeDistance, armLengthMin, armLengthMax);
		LookAtDirection.Normalize(9.999999747378752E-05);
		IsInTriggerRange = true;
		ECameraState? currentState = StateMachine.CurrentState;
		if (currentState.HasValue)
		{
			switch (currentState.GetValueOrDefault())
			{
			case ECameraState.Default:
				StateMachine.Switch(ECameraState.Default);
				break;
			case ECameraState.ReadyAdjust:
				StateMachine.Switch(ECameraState.Default);
				break;
			case ECameraState.Adjust:
				StateMachine.Switch(ECameraState.Adjust);
				break;
			}
		}
	}

	public void ExitCameraExplore(int id)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		InTriggerRangeSet.Remove(id);
		if (CurrentTriggerRangeId != id)
		{
			return;
		}
		if (InTriggerRangeSet.Count > 0)
		{
			using (Dictionary<int, (Nullable, Nullable, double, double, double, double)>.Enumerator enumerator = InTriggerRangeSet.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<int, (Nullable, Nullable, double, double, double, double)> current = enumerator.Current;
					int key = current.Key;
					(Nullable, Nullable, double, double, double, double) value = current.Value;
					Nullable item = value.Item1;
					Nullable item2 = value.Item2;
					double item3 = value.Item3;
					double item4 = value.Item4;
					double item5 = value.Item5;
					double item6 = value.Item6;
					CurrentTriggerRangeId = key;
					HasLookAtPoint = item.HasValue && item2.HasValue;
					if (HasLookAtPoint)
					{
						Vector lookAtLocation = LookAtLocation1;
						FVectorDouble value2 = item.Value;
						lookAtLocation.FromUeVector(ref value2);
						Vector lookAtLocation2 = LookAtLocation2;
						value2 = item2.Value;
						lookAtLocation2.FromUeVector(ref value2);
						LookAtDirection.DeepCopy(LookAtLocation1);
						LookAtDirection.SubtractionEqual(LookAtLocation2);
					}
					PrepTime = item3;
					FadeDistance = item4;
					ArmLengthMin = item5;
					ArmLengthMax = item6;
					LookAtDirection.Normalize(9.999999747378752E-05);
					ECameraState? currentState = StateMachine.CurrentState;
					if (currentState.HasValue)
					{
						switch (currentState.GetValueOrDefault())
						{
						case ECameraState.Default:
							StateMachine.Switch(ECameraState.Default);
							break;
						case ECameraState.ReadyAdjust:
							StateMachine.Switch(ECameraState.Default);
							break;
						case ECameraState.Adjust:
							StateMachine.Switch(ECameraState.Adjust);
							break;
						}
					}
				}
				return;
			}
		}
		IsInTriggerRange = false;
	}

	protected override void UpdateInternal(float deltaTime)
	{
		if (Camera.IsModifiedArmRotationPitch || Camera.IsModifiedArmRotationYaw || Camera.IsModifiedArmLength)
		{
			StateMachine.Switch(ECameraState.Default);
		}
		StateMachine.Update(deltaTime);
	}

	public bool CheckAdjust()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInTriggerRange)
		{
			return false;
		}
		FRotator val = ((AActor)Camera.Character).K2_GetActorRotation();
		Vector val2 = Vector.Create((IVector)(object)val.Vector());
		Vector val3 = Vector.Create();
		Camera.CameraRotation.Vector(val3);
		if (val2.DotProduct(val3) < CheckCameraDirectionCos)
		{
			return false;
		}
		if (HasLookAtPoint)
		{
			Vector lookAtDirection = LookAtDirection;
			double num = val2.DotProduct(lookAtDirection);
			if (num < CheckMoveDirectionCos && num > 0.0 - CheckMoveDirectionCos)
			{
				return false;
			}
		}
		ECharMoveState moveState = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterUnifiedStateComponent>().MoveState;
		if ((uint)(moveState - 2) <= 5u)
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
		case "CheckAdjustYawAngleMin":
			value = CheckAdjustYawAngleMin;
			return true;
		case "CheckAdjustYawAngleMax":
			value = CheckAdjustYawAngleMax;
			return true;
		case "DefaultPitchInRangeMin":
			value = DefaultPitchInRangeMin;
			return true;
		case "DefaultPitchInRangeMax":
			value = DefaultPitchInRangeMax;
			return true;
		case "DefaultPitchOutRangeMin":
			value = DefaultPitchOutRangeMin;
			return true;
		case "DefaultPitchOutRangeMax":
			value = DefaultPitchOutRangeMax;
			return true;
		case "CheckCameraDirectionCos":
			value = CheckCameraDirectionCos;
			return true;
		case "CheckMoveDirectionCos":
			value = CheckMoveDirectionCos;
			return true;
		case "LookAtLocation1":
			value = LookAtLocation1;
			return true;
		case "LookAtLocation2":
			value = LookAtLocation2;
			return true;
		case "LookAtDirection":
			value = LookAtDirection;
			return true;
		case "StateMachine":
			value = StateMachine;
			return true;
		case "PrepTime":
			value = PrepTime;
			return true;
		case "FadeDistance":
			value = FadeDistance;
			return true;
		case "ArmLengthMin":
			value = ArmLengthMin;
			return true;
		case "ArmLengthMax":
			value = ArmLengthMax;
			return true;
		case "IsInTriggerRange":
			value = IsInTriggerRange;
			return true;
		case "HasLookAtPoint":
			value = HasLookAtPoint;
			return true;
		case "InTriggerRangeSet":
			value = InTriggerRangeSet;
			return true;
		case "CurrentTriggerRangeId":
			value = CurrentTriggerRangeId;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		switch (key)
		{
		case "CheckAdjustYawAngleMin":
		{
			double defaultPitchInRangeMin;
			if (value is double num45)
			{
				defaultPitchInRangeMin = num45;
			}
			else if (value is float num46)
			{
				defaultPitchInRangeMin = num46;
			}
			else if (value is int num47)
			{
				defaultPitchInRangeMin = num47;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num48)) ? ((double)value) : ((double)num48));
			}
			CheckAdjustYawAngleMin = defaultPitchInRangeMin;
			break;
		}
		case "CheckAdjustYawAngleMax":
		{
			double defaultPitchInRangeMin;
			if (value is double num9)
			{
				defaultPitchInRangeMin = num9;
			}
			else if (value is float num10)
			{
				defaultPitchInRangeMin = num10;
			}
			else if (value is int num11)
			{
				defaultPitchInRangeMin = num11;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num12)) ? ((double)value) : ((double)num12));
			}
			CheckAdjustYawAngleMax = defaultPitchInRangeMin;
			break;
		}
		case "DefaultPitchInRangeMin":
		{
			double defaultPitchInRangeMin;
			if (value is double num5)
			{
				defaultPitchInRangeMin = num5;
			}
			else if (value is float num6)
			{
				defaultPitchInRangeMin = num6;
			}
			else if (value is int num7)
			{
				defaultPitchInRangeMin = num7;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num8)) ? ((double)value) : ((double)num8));
			}
			DefaultPitchInRangeMin = defaultPitchInRangeMin;
			break;
		}
		case "DefaultPitchInRangeMax":
		{
			double defaultPitchInRangeMin;
			if (value is double num49)
			{
				defaultPitchInRangeMin = num49;
			}
			else if (value is float num50)
			{
				defaultPitchInRangeMin = num50;
			}
			else if (value is int num51)
			{
				defaultPitchInRangeMin = num51;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num52)) ? ((double)value) : ((double)num52));
			}
			DefaultPitchInRangeMax = defaultPitchInRangeMin;
			break;
		}
		case "DefaultPitchOutRangeMin":
		{
			double defaultPitchInRangeMin;
			if (value is double num29)
			{
				defaultPitchInRangeMin = num29;
			}
			else if (value is float num30)
			{
				defaultPitchInRangeMin = num30;
			}
			else if (value is int num31)
			{
				defaultPitchInRangeMin = num31;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num32)) ? ((double)value) : ((double)num32));
			}
			DefaultPitchOutRangeMin = defaultPitchInRangeMin;
			break;
		}
		case "DefaultPitchOutRangeMax":
		{
			double defaultPitchInRangeMin;
			if (value is double num37)
			{
				defaultPitchInRangeMin = num37;
			}
			else if (value is float num38)
			{
				defaultPitchInRangeMin = num38;
			}
			else if (value is int num39)
			{
				defaultPitchInRangeMin = num39;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num40)) ? ((double)value) : ((double)num40));
			}
			DefaultPitchOutRangeMax = defaultPitchInRangeMin;
			break;
		}
		case "CheckCameraDirectionCos":
		{
			double defaultPitchInRangeMin;
			if (value is double num21)
			{
				defaultPitchInRangeMin = num21;
			}
			else if (value is float num22)
			{
				defaultPitchInRangeMin = num22;
			}
			else if (value is int num23)
			{
				defaultPitchInRangeMin = num23;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num24)) ? ((double)value) : ((double)num24));
			}
			CheckCameraDirectionCos = defaultPitchInRangeMin;
			break;
		}
		case "CheckMoveDirectionCos":
		{
			double defaultPitchInRangeMin;
			if (value is double num25)
			{
				defaultPitchInRangeMin = num25;
			}
			else if (value is float num26)
			{
				defaultPitchInRangeMin = num26;
			}
			else if (value is int num27)
			{
				defaultPitchInRangeMin = num27;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num28)) ? ((double)value) : ((double)num28));
			}
			CheckMoveDirectionCos = defaultPitchInRangeMin;
			break;
		}
		case "PrepTime":
		{
			double defaultPitchInRangeMin;
			if (value is double num17)
			{
				defaultPitchInRangeMin = num17;
			}
			else if (value is float num18)
			{
				defaultPitchInRangeMin = num18;
			}
			else if (value is int num19)
			{
				defaultPitchInRangeMin = num19;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num20)) ? ((double)value) : ((double)num20));
			}
			PrepTime = defaultPitchInRangeMin;
			break;
		}
		case "FadeDistance":
		{
			double defaultPitchInRangeMin;
			if (value is double num13)
			{
				defaultPitchInRangeMin = num13;
			}
			else if (value is float num14)
			{
				defaultPitchInRangeMin = num14;
			}
			else if (value is int num15)
			{
				defaultPitchInRangeMin = num15;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num16)) ? ((double)value) : ((double)num16));
			}
			FadeDistance = defaultPitchInRangeMin;
			break;
		}
		case "ArmLengthMin":
		{
			double defaultPitchInRangeMin;
			if (value is double num33)
			{
				defaultPitchInRangeMin = num33;
			}
			else if (value is float num34)
			{
				defaultPitchInRangeMin = num34;
			}
			else if (value is int num35)
			{
				defaultPitchInRangeMin = num35;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num36)) ? ((double)value) : ((double)num36));
			}
			ArmLengthMin = defaultPitchInRangeMin;
			break;
		}
		case "ArmLengthMax":
		{
			double defaultPitchInRangeMin;
			if (value is double num41)
			{
				defaultPitchInRangeMin = num41;
			}
			else if (value is float num42)
			{
				defaultPitchInRangeMin = num42;
			}
			else if (value is int num43)
			{
				defaultPitchInRangeMin = num43;
			}
			else
			{
				defaultPitchInRangeMin = ((!(value is long num44)) ? ((double)value) : ((double)num44));
			}
			ArmLengthMax = defaultPitchInRangeMin;
			break;
		}
		case "IsInTriggerRange":
			IsInTriggerRange = (bool)value;
			break;
		case "HasLookAtPoint":
			HasLookAtPoint = (bool)value;
			break;
		case "CurrentTriggerRangeId":
		{
			int currentTriggerRangeId;
			if (value is double num)
			{
				currentTriggerRangeId = (int)num;
			}
			else if (value is float num2)
			{
				currentTriggerRangeId = (int)num2;
			}
			else if (value is int num3)
			{
				currentTriggerRangeId = num3;
			}
			else
			{
				currentTriggerRangeId = (int)((!(value is long num4)) ? ((int)value) : num4);
			}
			CurrentTriggerRangeId = currentTriggerRangeId;
			break;
		}
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("CheckAdjustYawAngleMin", CheckAdjustYawAngleMin);
		yield return ("CheckAdjustYawAngleMax", CheckAdjustYawAngleMax);
		yield return ("DefaultPitchInRangeMin", DefaultPitchInRangeMin);
		yield return ("DefaultPitchInRangeMax", DefaultPitchInRangeMax);
		yield return ("DefaultPitchOutRangeMin", DefaultPitchOutRangeMin);
		yield return ("DefaultPitchOutRangeMax", DefaultPitchOutRangeMax);
		yield return ("CheckCameraDirectionCos", CheckCameraDirectionCos);
		yield return ("CheckMoveDirectionCos", CheckMoveDirectionCos);
		yield return ("LookAtLocation1", LookAtLocation1);
		yield return ("LookAtLocation2", LookAtLocation2);
		yield return ("LookAtDirection", LookAtDirection);
		yield return ("StateMachine", StateMachine);
		yield return ("PrepTime", PrepTime);
		yield return ("FadeDistance", FadeDistance);
		yield return ("ArmLengthMin", ArmLengthMin);
		yield return ("ArmLengthMax", ArmLengthMax);
		yield return ("IsInTriggerRange", IsInTriggerRange);
		yield return ("HasLookAtPoint", HasLookAtPoint);
		yield return ("InTriggerRangeSet", InTriggerRangeSet);
		yield return ("CurrentTriggerRangeId", CurrentTriggerRangeId);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
