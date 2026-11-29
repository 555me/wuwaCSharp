using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.Role.Common;
using AkiClient.Game.Aki.Data.Level.Ski;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

public class CharacterSlideComponent : EntityComponent, IStaticVariableResetter
{
	private const float LEAVE_SLIDE_TIME = 0.25f;

	private const float LEAVE_SLIDE_MIN_HEIGHT = 5f;

	private const string PROFILE_KEY = "slide";

	private const float CHANGE_FORWARD_ANGLE_THRESHOLD = 135f;

	private const float COMBINE_NORMAL_Z_THRESHOLD = 0.707f;

	private const float SLIDE_Z_THRESHOLD = 0.1f;

	private const float LEAVE_SKI_TIME = 3f;

	private const float SKI_GROUND_MAX_ANGLE = 75f;

	private const float SKI_BRAKE_ANGLE_THRESHOLD = 135f;

	private const float SKI_MAX_INPUT_ANGLE = 135f;

	private const float DEFAULT_SKI_MAX_TURN_ANGLE = 50f;

	private const float DEFAULT_SKI_MAX_SPEED = 3500f;

	private const float DEFAULT_SKI_MIN_SPEED = 20f;

	private const float ENTER_SKI_BUFFER_TIME = 300f;

	protected static Nullable SlideConfigInternal;

	private static float[]? _SlideFallingCoefficientArray;

	protected static UCurveFloat? SpeedReduceCurve;

	private static UCurveFloat? _jumpAddMoveCurveInternal;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseAttributeComponent? AttributeComp;

	private CharacterUnifiedStateComponent? UnifiedStateComp;

	private CharacterSkillComponent? SkillComp;

	private BaseTagComponent? TagComp;

	private CharacterInputComponent? InputComp;

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Vector TmpVector4 = Vector.Create();

	private readonly Vector TmpVector5 = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector SlideUp = Vector.Create();

	private float LeaveSlideCountDown;

	public readonly Vector SlideForward = Vector.Create();

	public readonly Vector GroundNormal = Vector.Create();

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	private readonly HashSet<int> DisableTagSet = new HashSet<int>();

	private float LastZ;

	private float CurrentAirFriction;

	public bool SlideSwitchThisFrame;

	public bool StandMode;

	public float LastAngleOffset;

	private int? JumpAddMoveHandler;

	private IAccelerateSkiConfig? SkiAccelConfig;

	private float SkiAccelCountDown;

	private SkiParams? SkiConfig;

	private bool NeedInitSpeed;

	private bool IsInSkiMode;

	private AActor? CacheBlockActor;

	private UPrimitiveComponent? CacheBlockComp;

	private int CacheBlockIndex;

	private readonly Vector CacheBlockDirect = Vector.Create();

	private readonly Vector VelocityBeforeJump = Vector.Create();

	private readonly Vector SkiDirection = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly HashSet<ECharMoveState> SkipSlideMoveStates;

	[StaticVariableRuleIgnore]
	private static readonly int[] DisableTags;

	private bool SkiNeedSetBase;

	private bool ExitSlideThisFrame;

	protected static float[] SlideFallingCoefficientArray => _SlideFallingCoefficientArray;

	public static Slide SlideConfig
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			if (!SlideConfigInternal.HasValue)
			{
				SetSlideConfig(0);
			}
			return SlideConfigInternal.Value;
		}
	}

	protected static UCurveFloat JumpAddMoveCurve
	{
		get
		{
			if (_jumpAddMoveCurveInternal == null)
			{
				_jumpAddMoveCurveInternal = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/BaseCharacter/Curves/CharacterMovementCurves/SpeedAirSlideSprint.SpeedAirSlideSprint");
			}
			return _jumpAddMoveCurveInternal;
		}
	}

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent),
		typeof(CharacterUnifiedStateComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterSlideComponent()
	{
		SkipSlideMoveStates = new HashSet<ECharMoveState>
		{
			ECharMoveState.Glide,
			ECharMoveState.Soar,
			ECharMoveState.Diving,
			ECharMoveState.MechHover,
			ECharMoveState.MechHoverMoving,
			ECharMoveState.MechHoverMoveStop,
			ECharMoveState.MechJetFlight
		};
		DisableTags = new int[3]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"],
			GameplayTagDefine.EGameplayTagId["Damage.Frozen"]
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void SetSlideConfig(int slideId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		Slide val;
		if (!SlideConfigInternal.HasValue)
		{
			obj = null;
		}
		else
		{
			val = SlideConfigInternal.GetValueOrDefault();
			obj = val.Id;
		}
		if ((string?)obj == slideId.ToString())
		{
			return;
		}
		SlideConfigInternal = ConfigSlideById.GetConfig(slideId.ToString(), true);
		List<float[]> list = new List<float[]>();
		val = SlideConfigInternal.Value;
		foreach (DicIntFloat item2 in val.FallingLateralFrictionsIter())
		{
			DicIntFloat current = item2;
			int key = current.Key;
			float value = current.Value;
			float num = (float)Math.Cos((float)key * ((float)Math.PI / 180f));
			float[] item = new float[5]
			{
				num * num * num,
				num * num,
				num,
				1f,
				value
			};
			list.Add(item);
		}
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			for (int i = 0; i < num2; i++)
			{
				float num3 = list[i][num2] / list[num2][num2];
				for (int j = 0; j < list[num2].Length; j++)
				{
					list[i][j] -= list[num2][j] * num3;
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			for (int l = k + 1; l < list.Count; l++)
			{
				float num4 = list[l][k] / list[k][k];
				for (int m = 0; m < list[k].Length; m++)
				{
					list[l][m] -= list[k][m] * num4;
				}
			}
			SlideFallingCoefficientArray[k] = list[k][4] / list[k][k];
		}
		val = SlideConfigInternal.Value;
		if (!string.IsNullOrEmpty(val.SpeedReduceCurve))
		{
			ResourceSystem instance = ResourceSystem.Instance;
			val = SlideConfigInternal.Value;
			instance.LoadAsync<UCurveFloat>(val.SpeedReduceCurve, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
			{
				SpeedReduceCurve = curve;
			}), 100, "js_undefined");
		}
		else
		{
			SpeedReduceCurve = null;
		}
	}

	protected static float GetSlideFallingFriction(float cos)
	{
		if (!SlideConfigInternal.HasValue)
		{
			SetSlideConfig(0);
		}
		float num = 0f;
		float[] slideFallingCoefficientArray = SlideFallingCoefficientArray;
		foreach (float num2 in slideFallingCoefficientArray)
		{
			num = num * cos + num2;
		}
		return num;
	}

	private void OnMoveStateChanged(ECharMoveState oldState, ECharMoveState newState)
	{
		if (newState != ECharMoveState.Slide)
		{
			MoveComp.CharacterMovement.FallingLateralFriction = 0f;
		}
		if (newState != ECharMoveState.NormalSki)
		{
			return;
		}
		SkiDirection.DeepCopy(ActorComp.ActorForwardProxy);
		MoveComp.ResetTurnRate();
		if (!VelocityBeforeJump.Equality(Vector.ZeroVectorProxy))
		{
			TmpVector.DeepCopy(VelocityBeforeJump);
			CacheBlockDirect.Multiply(TmpVector.DotProduct(CacheBlockDirect), TmpVector2);
			TmpVector.Subtraction(TmpVector2, TmpVector2);
			double num = Math.Min(TmpVector2.Size(), 3500.0);
			TmpVector.DeepCopy(ActorComp.ActorForwardProxy);
			CacheBlockDirect.Multiply(TmpVector.DotProduct(CacheBlockDirect), TmpVector3);
			TmpVector.Subtraction(TmpVector3, TmpVector3);
			if (!TmpVector3.Normalize(9.99999993922529E-09))
			{
				TmpVector3.DeepCopy(ActorComp.ActorForwardProxy);
			}
			TmpVector3.MultiplyEqual(num);
			MoveComp.SetForceSpeed((IVector)(object)TmpVector3);
			VelocityBeforeJump.Reset();
		}
	}

	private void OnMoveSki(float delta)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (NeedInitSpeed)
		{
			ActorComp.ActorForwardProxy.Multiply((double)SkiConfig.InitSpeed, TmpVector);
			MoveComp.SetForceSpeed((IVector)(object)TmpVector);
			NeedInitSpeed = false;
		}
		CalcSkiDirection(delta, SkiDirection);
		CalcSkiSpeedParams(TmpVector);
		int num = UKuroMovementBPLibrary.KuroSki(delta, MoveComp.CharacterMovement, GroundNormal.ToUeVectorOld(), SkiDirection.ToUeVectorOld(), TmpVector.ToUeVectorOld(), SkiConfig.IgnoreStepHeight, (UCurveFloat)null);
		if (num != 0)
		{
			if (DetectFloor() != null)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[CharacterSlideComponent.OnMoveSki] Walking"
				});
				UnifiedStateComp.SetMoveState(ECharMoveState.Run);
			}
			else
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterSlideComponent.OnMoveSki] Falling"
				});
			}
			ExitSlideThisFrame = true;
			Log.Instance.Info((ELogModule)85, (ELogAuthor)51, "滑雪中断", new ReadOnlySpan<(string, object)>(("Type", (object)num)));
		}
		if (!CheckSkiException(delta))
		{
			LeaveSlideCountDown -= delta;
			if (LeaveSlideCountDown < 0f)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Angle", Math.Acos(Vector.DotProduct(GroundNormal, ActorComp.MoveComp.GravityUp)));
				buffer[1] = ("MoveDelta", Vector.Dist(ActorComp.LastActorLocation, TmpVector));
				instance.Warn((ELogModule)85, (ELogAuthor)51, "检测到异常，退出滑雪模式", (ReadOnlySpan<(string, object)>)buffer);
				ExitSkiMode();
			}
		}
	}

	private void CalcSkiSpeedParams(Vector outVec)
	{
		float baseAccForSpeedUp = SkiConfig.BaseAccForSpeedUp;
		float baseTargetSpeed = SkiConfig.BaseTargetSpeed;
		Vector gravityUp = ActorComp.MoveComp.GravityUp;
		float num = (float)(Math.Acos(MathUtils.Instance.Clamp(Vector.DotProduct(SlideForward, gravityUp), -1.0, 1.0)) * 57.295780181884766) / 90f;
		float num2 = SkiConfig.SlopExtraAccel * num;
		float num3 = SkiConfig.SlopExtraTargetSpeed * num;
		int num4 = Math.Sign(Vector.DotProduct(ActorComp.ActorForwardProxy, SlideForward));
		baseAccForSpeedUp += (float)num4 * num2;
		baseTargetSpeed += (float)num4 * num3;
		if (SkiAccelConfig != null)
		{
			baseAccForSpeedUp += (float)SkiAccelConfig.Acceleration;
			baseTargetSpeed += (float)SkiAccelConfig.LimitSpeed;
		}
		baseTargetSpeed = Math.Min(baseTargetSpeed, 3500f);
		outVec.Set((double)baseAccForSpeedUp, (double)SkiConfig.BaseAccForSpeedDown, (double)baseTargetSpeed);
	}

	private void CalcSkiDirection(float deltaTime, Vector outDirection)
	{
		Vector tmpVector = TmpVector;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		Vector tmpVector4 = TmpVector4;
		float turnSpeed = SkiConfig.TurnSpeed;
		float num = -50f;
		float num2 = 50f;
		CharacterSplineMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSplineMoveComponent>();
		tmpVector.DeepCopy(ActorComp.ActorForwardProxy);
		if (component != null && ((EntityComponent)component).Active)
		{
			num = component.MinTurnAngle;
			num2 = component.MaxTurnAngle;
			tmpVector.DeepCopy(component.SplineDirection);
		}
		double num3 = Vector.DotProduct(tmpVector, SlideForward);
		SlideForward.Multiply(num3, TmpVector5);
		tmpVector.SubtractionEqual(TmpVector5);
		tmpVector.Normalize(9.99999993922529E-09);
		SlideForward.CrossProduct(tmpVector, tmpVector3);
		if (!tmpVector3.Normalize(9.99999993922529E-09))
		{
			tmpVector3.DeepCopy(ActorComp.ActorRightProxy);
		}
		tmpVector2.DeepCopy(ActorComp.InputDirectProxy);
		if (!tmpVector2.Normalize(9.99999993922529E-09))
		{
			tmpVector2.Reset();
		}
		else
		{
			tmpVector3.Multiply(tmpVector3.DotProduct(tmpVector2), tmpVector2);
		}
		if (tmpVector2.ContainsNaN())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)51, "滑雪输入中有NaN", new ReadOnlySpan<(string, object)>(("Input", (object)tmpVector2)));
		}
		tmpVector4.DeepCopy(ActorComp.ActorVelocityProxy);
		if (!tmpVector4.Normalize(9.99999993922529E-09))
		{
			tmpVector4.DeepCopy(ActorComp.ActorForwardProxy);
		}
		num3 = Vector.DotProduct(tmpVector4, SlideForward);
		SlideForward.Multiply(num3, TmpVector5);
		tmpVector4.SubtractionEqual(TmpVector5);
		tmpVector4.Normalize(9.99999993922529E-09);
		float num4 = (float)(Math.Acos(MathUtils.Instance.Clamp(tmpVector4.DotProduct(tmpVector), -1.0, 1.0)) * 57.295780181884766);
		float num5 = AngleNormalize((float)Math.Sign(tmpVector4.DotProduct(tmpVector3)) * num4);
		double num6 = tmpVector2.DotProduct(tmpVector3) * (double)turnSpeed * (double)deltaTime;
		double num7 = MathUtils.Instance.Clamp((double)num5 + num6, (double)num, (double)num2);
		TmpVector5.DeepCopy(SlideForward);
		TmpVector5.MultiplyEqual((double)(float)Math.Sin(num7 * 0.01745329238474369 * 0.5));
		TmpQuat.Set(TmpVector5.X, TmpVector5.Y, TmpVector5.Z, Math.Cos(num7 * 0.01745329238474369 * 0.5));
		TmpQuat.RotateVector(tmpVector, outDirection);
		num3 = Vector.DotProduct(outDirection, SlideForward);
		SlideForward.Multiply(num3, TmpVector5);
		outDirection.SubtractionEqual(TmpVector5);
		outDirection.Normalize(9.99999993922529E-09);
	}

	private float AngleNormalize(float angle)
	{
		float num;
		for (num = angle; num > 180f; num -= 360f)
		{
		}
		for (; num < -180f; num += 360f)
		{
		}
		return num;
	}

	private void OnMoveSlide(float delta)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		Slide slideConfig = SlideConfig;
		TmpVector3.DeepCopy(ActorComp.InputDirectProxy);
		Vector tmpVector = TmpVector3;
		bool flag = false;
		if (tmpVector.Normalize(9.99999993922529E-09))
		{
			flag = slideConfig.Ski;
			TmpVector.DeepCopy(SlideForward);
			MoveComp.GravityDirect.CrossProduct(TmpVector, TmpVector2);
			TmpVector2.CrossProduct(TmpVector, SlideUp);
			if (SlideUp.Normalize(9.99999993922529E-09))
			{
				bool flag2 = true;
				if (slideConfig.Ski)
				{
					TmpVector.DeepCopy(SlideForward);
					GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector);
					TmpVector.Normalize(9.99999993922529E-09);
					flag2 = GravityUtils.Instance.GetAngleOffsetInGravityAbsForActor(ActorComp, TmpVector, tmpVector) < 135f;
					if (flag2)
					{
						TmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
						GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector);
						if (!TmpVector.Normalize(9.99999993922529E-09))
						{
							SlideUp.UnaryNegation(TmpVector);
						}
						float angleOffsetInGravityForActor = GravityUtils.Instance.GetAngleOffsetInGravityForActor(ActorComp, TmpVector, ActorComp.InputDirectProxy);
						if (Math.Abs(angleOffsetInGravityForActor) > 135f)
						{
							MoveComp.GravityDirect.CrossProduct(TmpVector, TmpVector2);
							float num = (float)Math.Sign(angleOffsetInGravityForActor) * 135f * ((float)Math.PI / 180f);
							TmpVector.MultiplyEqual((double)(float)Math.Cos(num));
							TmpVector2.MultiplyEqual((double)(float)Math.Sin(num));
							TmpVector.Addition(TmpVector2, tmpVector);
						}
					}
				}
				double num2 = tmpVector.DotProduct(SlideUp);
				double num3;
				if (num2 > 0.0)
				{
					num3 = num2 * (double)slideConfig.SlideAccelUp;
					double num4 = ActorComp.ActorVelocityProxy.DotProduct(SlideUp);
					if (slideConfig.Ski)
					{
						double num5 = num3;
						MathUtils instance = MathUtils.Instance;
						FloatRange value = slideConfig.SkiHorizontalInputSpeedThreshold.Value;
						double num6 = 0f - value.Max;
						value = slideConfig.SkiHorizontalInputSpeedThreshold.Value;
						num3 = num5 * instance.RangeClamp(num4, num6, (double)(0f - value.Min), 1.0, 0.0);
					}
					else if (num3 * (double)slideConfig.SlideAccel * (double)delta > num4)
					{
						num3 = 0.0;
					}
				}
				else
				{
					num3 = num2 * (double)slideConfig.SlideAccelDown;
				}
				SlideUp.Multiply(num3, TmpVector);
				if (flag2)
				{
					TmpVector2.MultiplyEqual(TmpVector2.DotProduct(tmpVector) / TmpVector2.SizeSquared());
					TmpVector.AdditionEqual(TmpVector2);
				}
				TmpVector.MultiplyEqual((double)slideConfig.SlideAccel);
			}
			else
			{
				tmpVector.Multiply((double)slideConfig.SlideAccel, TmpVector);
			}
		}
		else
		{
			TmpVector.Reset();
		}
		if (TmpVector.ContainsNaN())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "Slide speed has NaN", new ReadOnlySpan<(string, object)>(("velocity", (object)TmpVector)));
		}
		float num7;
		float num8;
		float num9;
		float num10;
		if (SkiAccelConfig != null)
		{
			num7 = 0f;
			num8 = 0f;
			num9 = SkiAccelConfig.LimitSpeed;
			num10 = num9;
		}
		else
		{
			num7 = CurrentAirFriction;
			num8 = slideConfig.SlideFriction;
			if (flag)
			{
				num9 = slideConfig.SkiMaxSpHor;
				num10 = slideConfig.SkiMaxSpVer;
			}
			else
			{
				num9 = slideConfig.MaxSlideHorizontalSeed;
				num10 = -1f;
			}
		}
		if (!MoveComp.CharacterMovement.KuroSlide(delta, num7, num8, (LeaveSlideCountDown == 0.25f) ? TmpVector.ToUeVectorOld() : Vector.ZeroVector, num9, GroundNormal.ToUeVectorOld(), num10, SpeedReduceCurve))
		{
			if (MoveComp.CharacterMovement.Kuro_GetBlockActorWhenMove() != null)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[CharacterSlideComponent.OnMoveSlide] Walking"
				});
				ExitSlideThisFrame = true;
				return;
			}
			LeaveSlideCountDown -= delta;
			if (LeaveSlideCountDown < 0f && CheckExitSlide())
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterSlideComponent.OnMoveSlide] Falling"
				});
				ExitSlideThisFrame = true;
			}
		}
		else
		{
			LeaveSlideCountDown = 0.25f;
		}
	}

	private void OnInherit(Entity oldEntity, bool notInheritMoveAndAnim)
	{
		if (!notInheritMoveAndAnim)
		{
			CharacterSlideComponent component = oldEntity.GetComponent<CharacterSlideComponent>();
			if (UnifiedStateComp.MoveState == ECharMoveState.Slide || UnifiedStateComp.MoveState == ECharMoveState.NormalSki || component.UnifiedStateComp.MoveState == ECharMoveState.Slide || component.UnifiedStateComp.MoveState == ECharMoveState.NormalSki)
			{
				LeaveSlideCountDown = component.LeaveSlideCountDown;
				SlideForward.DeepCopy(component.SlideForward);
				LastZ = component.LastZ;
				CurrentAirFriction = component.CurrentAirFriction;
				SlideSwitchThisFrame = component.SlideSwitchThisFrame;
				StandMode = component.StandMode;
				LastAngleOffset = component.LastAngleOffset;
				SkiConfig = component.SkiConfig;
				SkiAccelConfig = component.SkiAccelConfig;
				SkiAccelCountDown = component.SkiAccelCountDown;
			}
		}
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		AttributeComp = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		InputComp = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		UnifiedStateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		TmpVector.Reset();
		SlideUp.Reset();
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && ((EntityComponent)tagComp).Valid)
		{
			int[] disableTags = DisableTags;
			foreach (int tagId in disableTags)
			{
				TagListeners.Add(TagComp.ListenForTagAnyCountChanged(tagId, (int newCount, int _, int _, int _) =>
				{
					OnDisableTagChanged(tagId, newCount);
				}));
				if (TagComp.HasTag(tagId))
				{
					DisableTagSet.Add(tagId);
				}
			}
		}
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(OnMoveStateChanged));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveSlide, (Delegate)new Action<float>(OnMoveSlide));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveSki, (Delegate)new Action<float>(OnMoveSki));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, (Delegate)new Action<Entity, bool>(OnInherit));
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(OnMoveStateChanged));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveSlide, (Delegate)new Action<float>(OnMoveSlide));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveSki, (Delegate)new Action<float>(OnMoveSki));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, (Delegate)new Action<Entity, bool>(OnInherit));
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
		TagListeners.Clear();
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsMoveAutonomousProxy || SkipSlideMoveStates.Contains(UnifiedStateComp.MoveState) || MoveComp.IsJump || UnifiedStateComp.PositionState == ECharPositionState.Ride)
		{
			return;
		}
		if (SkillComp?.CurrentSkill != null)
		{
			CharacterUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
			if (unifiedStateComp != null && unifiedStateComp.MoveState == ECharMoveState.Slide)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterSlideComponent.OnTick]"
				});
			}
		}
		else if (!InputComp.IsInAutomaticFlightMode())
		{
			if (IsInSkiMode)
			{
				TickSkiMode(delta);
			}
			else
			{
				TickSlideMode(delta);
			}
		}
	}

	private void FindStandMode(bool enterSlideFrame, Slide slideConfig)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		SlideSwitchThisFrame = false;
		FloatRange value;
		if (SkiConfig != null)
		{
			if (enterSlideFrame)
			{
				SlideSwitchThisFrame = false;
			}
			else
			{
				SlideSwitchThisFrame = !StandMode;
			}
			StandMode = true;
		}
		else if (enterSlideFrame)
		{
			SlideSwitchThisFrame = false;
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, SlideForward);
			value = slideConfig.SlideModeSwitchRange.Value;
			float min = value.Min;
			value = slideConfig.SlideModeSwitchRange.Value;
			StandMode = znInGravityForActor > (double)(float)Math.Cos((min + value.Max) / 2f * ((float)Math.PI / 180f));
		}
		else if (StandMode)
		{
			double znInGravityForActor2 = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, SlideForward);
			value = slideConfig.SlideModeSwitchRange.Value;
			if (znInGravityForActor2 < (double)(float)Math.Cos(value.Max * ((float)Math.PI / 180f)))
			{
				StandMode = false;
				SlideSwitchThisFrame = true;
			}
		}
		else
		{
			double znInGravityForActor3 = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, SlideForward);
			value = slideConfig.SlideModeSwitchRange.Value;
			if (znInGravityForActor3 > (double)(float)Math.Cos(value.Min * ((float)Math.PI / 180f)))
			{
				StandMode = true;
				SlideSwitchThisFrame = true;
			}
		}
	}

	private void SetInputRotator(bool enterSlideFrame)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		if (SkiConfig != null)
		{
			Vector tmpVector = TmpVector;
			FVector velocity = ((UMovementComponent)MoveComp.CharacterMovement).Velocity;
			tmpVector.FromUeVector(ref velocity);
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
			ActorComp.SetOverrideTurnSpeed(SkiConfig.TurnSpeed);
			return;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.关卡运动.屏蔽滑坡转体"]) || StandMode)
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)SlideForward), clearGravityDirect: true);
			LastAngleOffset = 0f;
		}
		else
		{
			if (enterSlideFrame || ActorComp.InputDirectProxy.IsNearlyZero(9.999999747378752E-05))
			{
				TmpVector.DeepCopy(ActorComp.ActorForwardProxy);
			}
			else
			{
				TmpVector.DeepCopy(ActorComp.InputDirectProxy);
			}
			GravityUtils.Instance.GetBaseQuatInGravityForActor(ActorComp, TmpQuat2);
			TmpQuat2.Inverse(TmpQuat);
			TmpQuat.RotateVector(SlideForward, TmpVector2);
			TmpQuat.RotateVector(TmpVector, TmpVector3);
			double angleByVector2D = MathUtils.Instance.GetAngleByVector2D((IVector)(object)TmpVector2);
			double angleByVector2D2 = MathUtils.Instance.GetAngleByVector2D((IVector)(object)TmpVector3);
			double num = MathUtils.Instance.WrapAngle(angleByVector2D2 - angleByVector2D);
			if (enterSlideFrame)
			{
				LastAngleOffset = (float)Math.Round(num / 180.0) * 180f;
			}
			else if (Math.Abs(MathUtils.Instance.WrapAngle((double)LastAngleOffset - num)) > 135.0)
			{
				LastAngleOffset = (float)Math.Round(num / 180.0) * 180f;
			}
			TmpRotator.Set(0f, (float)(angleByVector2D + (double)LastAngleOffset), 0f);
			TmpQuat2.Multiply(TmpRotator.Quaternion((Quat)null), TmpQuat);
			ActorComp.SetInputRotator((IRotator)(object)TmpQuat.Rotator((Rotator)null));
		}
		CharacterActorComponent? actorComp = ActorComp;
		Slide slideConfig = SlideConfig;
		actorComp.SetOverrideTurnSpeed(slideConfig.TurnSpeed);
	}

	private void OnDisableTagChanged(int tagId, int newCount)
	{
		if (newCount == 0)
		{
			DisableTagSet.Remove(tagId);
		}
		else
		{
			DisableTagSet.Add(tagId);
		}
	}

	private bool CheckExitSlide()
	{
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = ActorComp.ScaledRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)ActorComp.ActorLocationProxy);
		TmpVector.DeepCopy(ActorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0f - (ActorComp.ScaledHalfHeight - ActorComp.Radius + 5f));
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "slide", "slide"))
		{
			return true;
		}
		return false;
	}

	private UKuroHitResult? DetectFloor()
	{
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = ActorComp.ScaledRadius;
		TmpVector.DeepCopy(ActorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0f - (ActorComp.ScaledHalfHeight - ActorComp.ScaledRadius));
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		TmpVector2.DeepCopy(ActorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector2, 0f - ActorComp.ScaledHalfHeight);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector2);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "slide", "slide"))
		{
			return null;
		}
		return ((UTraceBaseElement)actorTrace).HitResult;
	}

	private bool TraceDetect()
	{
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = ActorComp.ScaledRadius;
		TmpVector.DeepCopy(ActorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0f - (ActorComp.ScaledHalfHeight - ActorComp.ScaledRadius));
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		ActorComp.MoveComp.GravityUp.CrossProduct(SlideForward, TmpVector3);
		TmpVector3.CrossProduct(SlideForward, TmpVector3);
		TmpVector3.Normalize(9.99999993922529E-09);
		TmpVector3.MultiplyEqual(100.0);
		TmpVector.Addition(TmpVector3, TmpVector2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector2);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "slide", "slide"))
		{
			TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)TmpVector3);
			TmpVector3.AdditionEqual(SlideForward);
			if (!TmpVector3.Normalize(9.99999993922529E-09))
			{
				return false;
			}
			return GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector3) < 0.7070000171661377;
		}
		return true;
	}

	private bool TraceDetect2()
	{
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = ActorComp.ScaledRadius;
		TmpVector.DeepCopy(ActorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0f - (ActorComp.ScaledHalfHeight - ActorComp.ScaledRadius));
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		ActorComp.MoveComp.GravityUp.CrossProduct(SlideForward, TmpVector3);
		TmpVector3.CrossProduct(SlideForward, TmpVector3);
		TmpVector3.Normalize(9.99999993922529E-09);
		TmpVector3.MultiplyEqual(100.0);
		TmpVector.Addition(TmpVector3, TmpVector2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector2);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "slide", "slide"))
		{
			return true;
		}
		TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)TmpVector3);
		TmpVector3.AdditionEqual(SlideForward);
		if (!TmpVector3.Normalize(9.99999993922529E-09))
		{
			return false;
		}
		return true;
	}

	public void OnJump()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			VelocityBeforeJump.DeepCopy(ActorComp.ActorVelocityProxy);
			TmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
			CacheBlockDirect.Multiply(TmpVector.DotProduct(CacheBlockDirect), TmpVector2);
			TmpVector.Subtraction(TmpVector2, TmpVector3);
			JumpAddMoveHandler = MoveComp?.SetAddMoveWorld(TmpVector3.ToUeVector(false), 2f, null, JumpAddMoveHandler, null, EVelocityCurveType.LinearityDown);
			MoveComp.SetTurnRate(SkiConfig.JumpTurnRate);
			TagComp.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑雪"], OnExitSkiWhenJump);
		}
	}

	public void SetSkiAccel(IAccelerateSkiConfig config)
	{
		CharacterUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
		if (unifiedStateComp == null || unifiedStateComp.PositionState != ECharPositionState.Ground)
		{
			CharacterUnifiedStateComponent? unifiedStateComp2 = UnifiedStateComp;
			if (unifiedStateComp2 == null || unifiedStateComp2.MoveState != ECharMoveState.NormalSki)
			{
				return;
			}
		}
		SkiAccelCountDown = config.Duration;
		SkiAccelConfig = config;
		int? instantSpeed = SkiAccelConfig.InstantSpeed;
		if (instantSpeed.HasValue && instantSpeed.GetValueOrDefault() != 0)
		{
			double num = Math.Min(ActorComp.ActorVelocityProxy.Size() + (double)SkiAccelConfig.InstantSpeed.Value, 3500.0);
			TmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
			if (!TmpVector.Normalize(9.99999993922529E-09))
			{
				TmpVector.DeepCopy(ActorComp.ActorForwardProxy);
			}
			TmpVector.MultiplyEqual(num);
			MoveComp.SetForceSpeed((IVector)(object)TmpVector);
		}
		TagComp.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.滑雪加速"]);
	}

	public void TickSlideMode(float delta)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		if (ExitSlideThisFrame)
		{
			ExitSlideThisFrame = false;
			return;
		}
		if (DisableTagSet.Count <= 0)
		{
			CharacterAnimationComponent animComp = AnimComp;
			if (animComp == null || !((EntityComponent)animComp).Valid || !animComp.HasKuroRootMotion)
			{
				bool flag = false;
				FVector val = MoveComp.CharacterMovement.Kuro_GetBlockDirectWhenMove();
				TmpVector.FromUeVector(ref val);
				AActor val2 = MoveComp.CharacterMovement.Kuro_GetBlockActorWhenMove();
				int num = MoveComp.CharacterMovement.Kuro_GetKuroBlockHitIndexWhenMove();
				Slide slideConfig = SlideConfig;
				GroundNormal.Reset();
				Vector tmpVector = TmpVector3;
				FVector velocity = ((UMovementComponent)MoveComp.CharacterMovement).Velocity;
				tmpVector.FromUeVector(ref velocity);
				if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector) > 0.10000000149011612 && (SkiConfig != null || GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector3) < -0.0001) && val2 != null && !UKuroCollisionLibrary.ActorHasTag(val2, ref CharacterNameDefines.Instance.NO_SLIDE, num))
				{
					SlideForward.FromUeVector(ref val);
					GroundNormal.DeepCopy(SlideForward);
					if (UnifiedStateComp.MoveState != ECharMoveState.Slide && !TraceDetect())
					{
						return;
					}
					if (UnifiedStateComp.MoveState != ECharMoveState.Slide)
					{
						ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
						{
							Mode = (EMovementMode)6,
							CustomMode = 4,
							Context = "[CharacterSlideComponent.TickSlideMode]"
						});
						UnifiedStateComp.SetMoveState(ECharMoveState.Slide);
						flag = true;
						LastZ = 0f;
						LeaveSlideCountDown = 0.25f;
					}
				}
				else if (UnifiedStateComp.MoveState != ECharMoveState.Slide)
				{
					return;
				}
				double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, SlideForward);
				if (Math.Abs((double)LastZ - znInGravityForActor) > 0.0001)
				{
					LastZ = (float)znInGravityForActor;
					CurrentAirFriction = GetSlideFallingFriction(LastZ);
				}
				SetInputRotator(flag);
				FindStandMode(flag, slideConfig);
				return;
			}
		}
		if (UnifiedStateComp.MoveState == ECharMoveState.Slide)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[CharacterSlideComponent.TickSlideMode]"
			});
		}
	}

	public void TickSkiMode(float delta)
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		if (SkiAccelCountDown > 0f)
		{
			float customTimeDilation = ActorComp.Owner.CustomTimeDilation;
			SkiAccelCountDown -= delta * 0.001f * customTimeDilation;
			if (SkiAccelCountDown < 0f)
			{
				SkiAccelCountDown = 0f;
				SkiAccelConfig = null;
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.滑雪加速"]);
			}
		}
		if (ExitSlideThisFrame)
		{
			ExitSlideThisFrame = false;
			return;
		}
		CharacterWalkOnWaterComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterWalkOnWaterComponent>();
		if ((component != null && component.IsActive && component.WalkOnWaterStage != EWalkOnWaterStage.WalkOnWaterSurface) || (UnifiedStateComp.PositionState != ECharPositionState.Ground && UnifiedStateComp.PositionState != ECharPositionState.Floating && UnifiedStateComp.PositionState != ECharPositionState.Ski))
		{
			return;
		}
		if (DisableTagSet.Count <= 0)
		{
			CharacterAnimationComponent animComp = AnimComp;
			if (animComp == null || !((EntityComponent)animComp).Valid || !animComp.HasKuroRootMotion)
			{
				GroundNormal.Reset();
				Vector tmpVector = TmpVector3;
				FVector velocity = ((UMovementComponent)MoveComp.CharacterMovement).Velocity;
				tmpVector.FromUeVector(ref velocity);
				bool flag = false;
				UKuroHitResult val = DetectFloor();
				if (val == null)
				{
					CacheBlockComp = null;
					CacheBlockActor = null;
					CacheBlockIndex = 0;
					CacheBlockDirect.Reset();
				}
				else
				{
					CacheBlockComp = TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val.Components.Get(0));
					UPrimitiveComponent? cacheBlockComp = CacheBlockComp;
					CacheBlockActor = ((cacheBlockComp != null) ? ((UActorComponent)cacheBlockComp).GetOwner() : null);
					CacheBlockIndex = val.ItemArray.Get(0);
					TraceElementCommon.Instance.GetImpactNormal(val, 0, (IVector)(object)CacheBlockDirect);
				}
				if (CheckSkiCondition())
				{
					SlideForward.DeepCopy(CacheBlockDirect);
					GroundNormal.DeepCopy(SlideForward);
					if (SkiNeedSetBase)
					{
						UKuroStaticLibrary.SetBaseAndSaveBaseLocation(((ACharacter)ActorComp.Actor).CharacterMovement, CacheBlockComp);
					}
					if (UnifiedStateComp.MoveState != ECharMoveState.NormalSki)
					{
						if (!TraceDetect2())
						{
							return;
						}
						UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
						CharacterAnimationComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
						TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)TmpVector);
						component2?.SetLocationAndRotatorWithModelBuffer(TmpVector.ToUeVector(false), ActorComp.ActorRotation, 300f, "CharacterSlideComp.EnterSki");
						MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
						{
							Mode = (EMovementMode)6,
							CustomMode = 8,
							Context = "[CharacterSlideComponent.TickSkiMode]"
						});
						UnifiedStateComp.SetMoveState(ECharMoveState.NormalSki);
						flag = true;
						LastZ = 0f;
					}
				}
				else if (UnifiedStateComp.MoveState != ECharMoveState.NormalSki)
				{
					return;
				}
				Slide slideConfig = SlideConfig;
				SetInputRotator(flag);
				FindStandMode(flag, slideConfig);
				return;
			}
		}
		if (UnifiedStateComp.MoveState == ECharMoveState.NormalSki)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				Context = "[CharacterSlideComponent.TickSkiMode]"
			});
			UnifiedStateComp.SetMoveState(ECharMoveState.Run);
		}
	}

	public void EnterSkiMode(IOpenSkiConfig config, bool needSetBase = false)
	{
		if (SkiConfig == null && InitSkiParams(config))
		{
			ApplySkiSpecialSettings();
			TagComp.AddTag(GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑雪"]);
			TagComp.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
			IsInSkiMode = true;
			NeedInitSpeed = true;
			SkiNeedSetBase = needSetBase;
			LeaveSlideCountDown = 3f;
			VelocityBeforeJump.Reset();
			EnterSkiModeRequest();
		}
	}

	public void ExitSkiMode(bool sync = true)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (SkiConfig == null)
		{
			return;
		}
		RemoveSkiSpecialSettings();
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑雪"]);
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
		SkiConfig = null;
		NeedInitSpeed = false;
		SkiNeedSetBase = false;
		IsInSkiMode = false;
		VelocityBeforeJump.Reset();
		if (UnifiedStateComp.PositionState == ECharPositionState.Ski)
		{
			if (DetectFloor() != null)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[CharacterSlideComponent.ExitSkiMode] Walking"
				});
				UnifiedStateComp.SetMoveState(ECharMoveState.Run);
			}
			else
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterSlideComponent.ExitSkiMode] Falling"
				});
			}
		}
		if (sync)
		{
			ExitSkiModeRequest();
		}
	}

	private bool CheckSkiCondition()
	{
		if (CacheBlockComp == null)
		{
			return false;
		}
		if (CacheBlockActor != null && UKuroCollisionLibrary.ActorHasTag(CacheBlockActor, ref CharacterNameDefines.Instance.NO_SLIDE, CacheBlockIndex))
		{
			return false;
		}
		if (CacheBlockDirect.ContainsNaN() || GravityUtils.Instance.GetZnInGravityForActor(ActorComp, CacheBlockDirect) == 0.0)
		{
			return false;
		}
		if ((float)Math.Acos(Vector.DotProduct(CacheBlockDirect, ActorComp.MoveComp.GravityUp)) * 57.29578f >= 75f)
		{
			return false;
		}
		return true;
	}

	private bool CheckSkiException(float delta)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if ((float)Math.Acos(Vector.DotProduct(GroundNormal, ActorComp.MoveComp.GravityUp)) * 57.29578f >= 75f)
		{
			return false;
		}
		Vector tmpVector = TmpVector;
		FVectorDouble val = ((AActor)ActorComp.Actor).D_K2_GetActorLocation();
		tmpVector.FromUeVector(ref val);
		if (Vector.Dist(ActorComp.LastActorLocation, TmpVector) < (double)(delta * 20f))
		{
			return false;
		}
		LeaveSlideCountDown = 3f;
		return true;
	}

	private void OnExitSkiWhenJump(int tagId, bool tagExist)
	{
		if (!tagExist)
		{
			if (JumpAddMoveHandler.HasValue)
			{
				MoveComp.StopAddMove(JumpAddMoveHandler.Value);
			}
			MoveComp.ResetTurnRate();
			TagComp.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.关卡运动.关卡运动类型.滑雪"], OnExitSkiWhenJump);
		}
	}

	private void EnterSkiModeRequest()
	{
		LevelPlaySwitchSportModeRequest val = LevelPlaySwitchSportModeRequest.Create();
		val.OldSportMode = (ELevelPlaySportMode)0;
		val.NewSportMode = (ELevelPlaySportMode)1;
		Net.Instance.Call((ERequestMessageId)26408, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			LevelPlaySwitchSportModeResponse val2 = (LevelPlaySwitchSportModeResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				Log.Instance.Warn((ELogModule)85, (ELogAuthor)51, "请求切换滑雪模式失败", default(ReadOnlySpan<(string, object)>));
				ExitSkiMode(sync: false);
			}
		}), 0);
	}

	private void ExitSkiModeRequest()
	{
		LevelPlaySwitchSportModeRequest val = LevelPlaySwitchSportModeRequest.Create();
		val.OldSportMode = (ELevelPlaySportMode)1;
		val.NewSportMode = (ELevelPlaySportMode)0;
		Net.Instance.Call((ERequestMessageId)26408, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	private void ApplySkiSpecialSettings()
	{
		if (SkiConfig == null)
		{
			return;
		}
		ApplySpecialJumpSettings();
		foreach (int tag in SkiConfig.TagList)
		{
			TagComp?.AddTag(tag);
		}
	}

	private void RemoveSkiSpecialSettings()
	{
		RemoveSpecialJumpSettings();
		foreach (int tag in SkiConfig.TagList)
		{
			TagComp?.RemoveTag(tag);
		}
	}

	private void ApplySpecialJumpSettings()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		TagComp.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.超级跳跃"]);
		MoveComp.SetFallingHorizontalMaxSpeed(SkiConfig.JumpMaxHorizontalSpeed);
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			((ABP_BaseRole_C)(object)val).设置跳跃速率(SkiConfig.JumpTimeScale);
		}
		AttributeComp.SetBaseValue((EAttributeType)134, 10000f * SkiConfig.JumpHeightRate);
	}

	private void RemoveSpecialJumpSettings()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.超级跳跃"]);
		MoveComp.ClearFallingHorizontalMaxSpeed();
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			((ABP_BaseRole_C)(object)val).设置跳跃速率(1f);
		}
		AttributeComp.SetBaseValue((EAttributeType)134, 10000f);
	}

	private bool InitSkiParams(IOpenSkiConfig config)
	{
		string skiConfig = config.SkiConfig;
		BP_SkiConfig_C bP_SkiConfig_C = ResourceSystem.Instance.Load<BP_SkiConfig_C>(skiConfig, "js_undefined");
		if (bP_SkiConfig_C == null || !((UnrealObject)bP_SkiConfig_C).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DaPath", skiConfig);
			buffer[1] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)85, (ELogAuthor)51, "获取滑雪参数DA失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		SkiConfig = new SkiParams(bP_SkiConfig_C);
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		SlideConfigInternal = null;
		SpeedReduceCurve = null;
		_jumpAddMoveCurveInternal = null;
		_SlideFallingCoefficientArray = new float[4];
	}

	public static void ResetStaticDefaultValue()
	{
		SlideConfigInternal = null;
		SpeedReduceCurve = null;
		_jumpAddMoveCurveInternal = null;
		_SlideFallingCoefficientArray = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSlideComponent characterSlideComponent = (CharacterSlideComponent)(object)componentTemplate;
		if (characterSlideComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterSlideComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterSlideComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterSlideComponent.AttributeComp == null)
		{
			AttributeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComp), "AttributeComp"))
		{
			return false;
		}
		if (characterSlideComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		if (characterSlideComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterSlideComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterSlideComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (characterSlideComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (characterSlideComponent.TmpVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (characterSlideComponent.TmpVector3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector3), "TmpVector3"))
		{
			return false;
		}
		if (characterSlideComponent.TmpVector4 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector4), "TmpVector4"))
		{
			return false;
		}
		if (characterSlideComponent.TmpVector5 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector5), "TmpVector5"))
		{
			return false;
		}
		if (characterSlideComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (characterSlideComponent.TmpQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (characterSlideComponent.TmpQuat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat2), "TmpQuat2"))
		{
			return false;
		}
		if (characterSlideComponent.SlideUp != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlideUp), "SlideUp"))
		{
			return false;
		}
		LeaveSlideCountDown = characterSlideComponent.LeaveSlideCountDown;
		if (characterSlideComponent.SlideForward != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlideForward), "SlideForward"))
		{
			return false;
		}
		if (characterSlideComponent.GroundNormal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GroundNormal), "GroundNormal"))
		{
			return false;
		}
		if (characterSlideComponent.TagListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagListeners), "TagListeners"))
		{
			return false;
		}
		if (characterSlideComponent.DisableTagSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(DisableTagSet), "DisableTagSet"))
		{
			return false;
		}
		LastZ = characterSlideComponent.LastZ;
		CurrentAirFriction = characterSlideComponent.CurrentAirFriction;
		SlideSwitchThisFrame = characterSlideComponent.SlideSwitchThisFrame;
		StandMode = characterSlideComponent.StandMode;
		LastAngleOffset = characterSlideComponent.LastAngleOffset;
		JumpAddMoveHandler = characterSlideComponent.JumpAddMoveHandler;
		if (characterSlideComponent.SkiAccelConfig == null)
		{
			SkiAccelConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkiAccelConfig), "SkiAccelConfig"))
		{
			return false;
		}
		SkiAccelCountDown = characterSlideComponent.SkiAccelCountDown;
		if (characterSlideComponent.SkiConfig == null)
		{
			SkiConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkiConfig), "SkiConfig"))
		{
			return false;
		}
		NeedInitSpeed = characterSlideComponent.NeedInitSpeed;
		IsInSkiMode = characterSlideComponent.IsInSkiMode;
		if (characterSlideComponent.CacheBlockActor == null)
		{
			CacheBlockActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheBlockActor), "CacheBlockActor"))
		{
			return false;
		}
		if (characterSlideComponent.CacheBlockComp == null)
		{
			CacheBlockComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheBlockComp), "CacheBlockComp"))
		{
			return false;
		}
		CacheBlockIndex = characterSlideComponent.CacheBlockIndex;
		if (characterSlideComponent.CacheBlockDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheBlockDirect), "CacheBlockDirect"))
		{
			return false;
		}
		if (characterSlideComponent.VelocityBeforeJump != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VelocityBeforeJump), "VelocityBeforeJump"))
		{
			return false;
		}
		if (characterSlideComponent.SkiDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkiDirection), "SkiDirection"))
		{
			return false;
		}
		SkiNeedSetBase = characterSlideComponent.SkiNeedSetBase;
		ExitSlideThisFrame = characterSlideComponent.ExitSlideThisFrame;
		return true;
	}
}
