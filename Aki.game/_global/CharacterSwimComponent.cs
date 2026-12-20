using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.TickScore;
using UnrealEngine;

public class CharacterSwimComponent : EntityComponent, IScoreUpdateObject, IStaticVariableResetter, IMoveDebugToggle
{
	private const string PROFILE_DETECT_WATER_DEPTH = "CharacterSwimComponent_DetectWaterDepth";

	private const string PROFILE_FLOOR = "CharacterSwimComponent_CheckHasArrivedFloorInSwimming";

	private const long MAX_LAST_TICK_OFFSET_SQUARE = 100000000L;

	private const int MAX_SPEED_INTO_WATER = 50;

	private const double ENTER_SWIM_BIGGER_THAN_THIS = 0.75;

	public const double LEAVE_SWIM_LESS_THAN_THIS = 0.7;

	public const double LEAVE_SWIM_LESS_THAN_THIS_AIR = 0.6;

	private const double CLIMB_CHECK_ENTER_WATER_RATE = 0.8;

	private const int ONE_HUNDRED_TO_FIND_SURFACE = 100;

	private const int FIVE_HUNDRED_TO_FIND_SURFACE = 500;

	private const int TIME_CLEAR_ENTER_WATER = 500;

	public const double SWIMMING_BUOYANCY = 1.4;

	private const double SWIMMING_FRICTION = 0.01;

	private const int SWIMMING_FRICTION_MIN_SPEED = 75;

	private const int SWIMMING_FRICTION_RATION = 10000;

	private const int SWIMMING_MAX_DEPTH = 2;

	private const int SWIMMING_ACCELERATOR = 200;

	public const float SWIMMING_DECELERATION = 0.06f;

	private const double COS_EIGHTY = 0.173;

	private const double MIN_DEPTH = double.MinValue;

	private static readonly FVectorDouble waterAreaDetectExtent;

	private const int WATER_BOTTOM_TOLERANCE = 50;

	private const int VEHICLE_ADDITIONAL_HEIGHT = 600;

	private const int VEHICLE_ADDITIONAL_DEPTH = 250;

	public bool IsDebug;

	private static readonly FName TagWaterNoSwim;

	public static bool UseSwimTrigger;

	[StaticVariableRuleIgnore]
	private static readonly int[] DisableTags;

	private readonly HashSet<int> DisableTagSet = new HashSet<int>();

	private readonly List<ITagTask> DisableTagTasks = new List<ITagTask>();

	private int? DisableTagHandle;

	private int LeaveSwimProcessId;

	private Vector? TempPlayerLocation;

	private Vector? TempPlayerGravityUp;

	private float CharacterHalfHeight;

	private Vector? LastTickLocation;

	private ECheckFloorResult HasFloor;

	public float Depth;

	public float RotateSpeed;

	public UCurveFloat? SwimAcceleratorCurve;

	public UCurveFloat? SwimRotationCurve;

	private Vector? TempWaterImpactPoint;

	private Vector? TempSwimImpactPoint;

	private Vector? TempSwimNormalPoint;

	private float SwimTime;

	private bool WaterVolume;

	public float WaterSlope;

	public float MaxSpeed;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private CharacterUnifiedStateComponent? UnifiedStateComp;

	private CharacterAnimationComponent? AnimComp;

	private CharacterSkillComponent? SkillComp;

	private CharacterClimbComponent? ClimbComp;

	private CharacterMoveComponent? MoveComp;

	private Vector? TempVector;

	private Vector? TempVector2;

	private Vector? TempVector3;

	private Vector? TempStartPoint;

	private Vector? TempEndPoint;

	private Nullable SwimConfigInternal;

	public float SprintSwimOffset;

	public float SprintSwimOffsetLerpSpeed;

	private float DeltaTime;

	private Vector? DetectFallIntoWaterPosition;

	private long BuffIndexInternal;

	protected int EnterSwimFromAirBuffIndex;

	private bool IsFastSwim;

	private ESwimState SwimState = ESwimState.Other;

	private float LastEnterWaterTime;

	private UTraceSphereElement? WaterTrace;

	public int InSwimTriggerCount;

	public bool IsRole;

	private float SwimAreaHeightAboveActor;

	private bool InSwimAreaInternal;

	private bool InAirVolumeInternal;

	public float WaterHeightAboveMe;

	private bool ForceCheck;

	private EInteractionWaterType WaterTypeInternal;

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent),
		typeof(BaseTagComponent)
	};

	protected long BuffIndex
	{
		get
		{
			return BuffIndexInternal;
		}
		set
		{
			if (BuffIndexInternal != value)
			{
				BuffIndexInternal = value;
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharSwimStrengthChanged, BuffIndexInternal);
			}
		}
	}

	protected int WaterType
	{
		get
		{
			return (int)WaterTypeInternal;
		}
		set
		{
			if (WaterTypeInternal != (EInteractionWaterType)value)
			{
				WaterTypeInternal = (EInteractionWaterType)value;
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnInteractionWaterTypeChange, (EInteractionWaterType)value);
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterSwimComponent()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		waterAreaDetectExtent = new FVectorDouble(500.0, 500.0, 10000.0);
		TagWaterNoSwim = new FName("Water_No_Swim");
		UseSwimTrigger = false;
		DisableTags = new int[2]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常潜水"],
			GameplayTagDefine.EGameplayTagId["怪物.水下"]
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private void TeleportComplete(TeleportContext? teleportContext)
	{
		SetForceCheck();
	}

	private void SetForceCheck()
	{
		ForceCheck = true;
	}

	private void ReceiveMoveStateChange(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.空中入水"]);
		if (EnterSwimFromAirBuffIndex != 0)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>()?.RemoveBuffByHandle(EnterSwimFromAirBuffIndex, -1, "空中入水结束");
			EnterSwimFromAirBuffIndex = 0;
		}
		switch (newMoveState)
		{
		case ECharMoveState.FastSwim:
			MaxSpeed = MoveComp.MovementData.FaceDirection.Standing.FastSwimSpeed;
			IsFastSwim = true;
			RefreshSwimBuff();
			break;
		case ECharMoveState.NormalSwim:
			MaxSpeed = MoveComp.MovementData.FaceDirection.Standing.NormalSwimSpeed;
			IsFastSwim = false;
			RefreshSwimBuff();
			break;
		default:
			LeaveSwim();
			break;
		}
	}

	private void ReceivePositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		if (oldPositionState == ECharPositionState.Water)
		{
			LeaveSwim();
		}
		else if (newPositionState == ECharPositionState.Water)
		{
			RefreshSwimBuff();
		}
	}

	private void SwimStrengthTagChanged(int count, int tagId, int exactTagId, int oldCount)
	{
		RefreshSwimBuff();
	}

	private void OnDisableTagChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			DisableTagSet.Add(tagId);
		}
		else
		{
			DisableTagSet.Remove(tagId);
		}
		RefreshDisableByTag();
	}

	private void OnMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		if (DisableTagSet.Count != 0 && LeaveSwimProcessId == 0)
		{
			LeaveSwimProcessId = TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)OnDeferredLeaveSwimToFalling);
		}
	}

	private void OnDeferredLeaveSwimToFalling(float deltaTime)
	{
		LeaveSwimProcessId = 0;
		if (DisableTagSet.Count != 0)
		{
			LeaveSwimToFalling();
		}
	}

	private void RefreshDisableByTag()
	{
		if (DisableTagSet.Count > 0)
		{
			if (!DisableTagHandle.HasValue)
			{
				DisableTagHandle = ((EntityComponent)this).Disable("[CharacterSwimComponent]持有禁用Tag");
				ResetWaterLocation();
			}
			LeaveSwimToFalling();
		}
		else if (DisableTagHandle.HasValue)
		{
			((EntityComponent)this).Enable(DisableTagHandle, "[CharacterSwimComponent]禁用Tag已移除");
			DisableTagHandle = null;
		}
	}

	private void LeaveSwimToFalling(string context = "[CharacterSwimComponent.LeaveSwimToFalling]")
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComp?.CharacterMovement;
		Nullable val2 = ((val != null) ? new Nullable(val.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val2.HasValue && !(val2.GetValueOrDefault() != val3) && val.CustomMovementMode == 1)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				CustomMode = 0,
				Context = context
			});
			LeaveSwim();
		}
	}

	private void ReceiveSwimEvent(float deltaTime)
	{
		double num = (double)((0f - MathUtils.Instance.Clamp(MoveComp.Speed / 75f, 0f, 1f) + 1f) * 10000f + 1f) * 0.01;
		float angleOffsetFromCurrentToInputAbs = GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(ActorComp);
		float num2 = SwimAcceleratorCurve.GetFloatValue(angleOffsetFromCurrentToInputAbs) * 200f;
		RotateSpeed = SwimRotationCurve.GetFloatValue(angleOffsetFromCurrentToInputAbs);
		double num3 = ((SwimState == ESwimState.Other) ? 0.0 : 1.4);
		MoveComp.CharacterMovement.KuroSwimming(deltaTime, true, Depth, (float)num3, (float)num, MaxSpeed, WaterSlope, num2, 0.06f);
	}

	private void StateInheritHandle(Entity oldEntity, bool notInheritMoveAndAnim)
	{
		LastTickLocation.DeepCopy(ActorComp.ActorLocationProxy);
	}

	private bool IsDivingEnabled()
	{
		CharacterDivingComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterDivingComponent>();
		if (component == null)
		{
			return false;
		}
		return ((EntityComponent)component).Active;
	}

	private void EnterSwimmingState()
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (!ActorComp.IsBoss)
		{
			SkillComp.StopAllSkills("CharacterSwimComponent.EnterSwimmingState");
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发入水,打断0组技能", default(ReadOnlySpan<(string, object)>));
			}
		}
		if (!MoveComp.FallingIntoWater && !IsDivingEnabled())
		{
			Vector? tempVector = TempVector;
			FVector lastUpdateVelocity = MoveComp.CharacterMovement.LastUpdateVelocity;
			FVectorDouble val = FVectorDouble.op_Implicit(ref lastUpdateVelocity);
			tempVector.DeepCopy(ref val);
			double num = GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVector);
			num = MathUtils.Instance.Clamp(num, -50.0, 50.0);
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, TempVector, num);
			MoveComp.CharacterMovement.LastUpdateVelocity = TempVector.ToUeVectorOld();
			MoveComp.SetForceSpeed((IVector)(object)TempVector);
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发入水,入水速度过大，限制到", new ReadOnlySpan<(string, object)>(("入水速度", (object)TempVector)));
			}
		}
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 1,
			Context = "[CharacterSwimComponent.EnterSwimmingState]"
		});
	}

	protected override bool OnStart()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		Depth = 0f;
		MaxSpeed = 0f;
		WaterSlope = 0f;
		RotateSpeed = 0f;
		IsFastSwim = false;
		InSwimTriggerCount = 0;
		ForceCheck = false;
		CreateTempVector();
		LastEnterWaterTime = 0f;
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		IsRole = (int)component.GetEntityType() == 0;
		SwimState = ESwimState.Swim;
		if (!LoadActorInfo())
		{
			return false;
		}
		if (!LoadConfig())
		{
			return false;
		}
		if (!LoadCurve())
		{
			return false;
		}
		InitTraceElements();
		DisableTagSet.Clear();
		int[] disableTags = DisableTags;
		foreach (int num in disableTags)
		{
			if (TagComp.HasTag(num))
			{
				DisableTagSet.Add(num);
			}
			ITagTask tagTask = TagComp.ListenForTagAddOrRemove(num, OnDisableTagChanged);
			if (tagTask != null)
			{
				DisableTagTasks.Add(tagTask);
			}
		}
		RefreshDisableByTag();
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		if (IsRole)
		{
			EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, ReceiveMoveStateChange);
			EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, ReceivePositionStateChanged);
			EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveSwim, ReceiveSwimEvent);
			EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, StateInheritHandle);
			EventSystem.Instance.Add(EEventName.WorldDone, (Action)SetForceCheck);
			EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, TeleportComplete);
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)SetForceCheck);
			TagComp?.AddTagChangedListener(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.游泳.游泳体力消耗"], SwimStrengthTagChanged);
		}
		((AActor)ActorComp.Actor).Tags.Add(CharacterNameDefines.Instance.ENABLE_MOVE_TRIGGER_TAG);
		MoveComp?.RegisterDebugToggle(this);
		return true;
	}

	private void InitTraceElements()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		WaterTrace = new UTraceSphereElement();
		((UTraceBaseElement)WaterTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		WaterTrace.Radius = 1f;
		((UTraceBaseElement)WaterTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterTrace).bIsSingle = false;
		((UTraceBaseElement)WaterTrace).SetDrawDebugTrace((EDrawDebugTrace)(IsDebug ? 2 : 0));
		((UTraceBaseElement)WaterTrace).DrawTime = 0.1f;
		((UTraceBaseElement)WaterTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)WaterTrace, CharacterSwimUtils.DebugColor3);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)WaterTrace, CharacterSwimUtils.DebugColor4);
	}

	private void RefreshSwimAreaHeight()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		InAirVolumeInternal = false;
		if (MoveComp != null && !MoveComp.IsStandardGravity)
		{
			InSwimAreaInternal = true;
			SwimAreaHeightAboveActor = 500f;
			WaterHeightAboveMe = 0f;
			return;
		}
		if (UseSwimTrigger)
		{
			InSwimAreaInternal = InSwimTriggerCount > 0;
			SwimAreaHeightAboveActor = 500f;
			WaterHeightAboveMe = 0f;
			return;
		}
		bool flag = WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(ActorComp.ActorLocation, out var surfaceDeltaZ, out var _, out var inAirVolume);
		InAirVolumeInternal = inAirVolume;
		if (inAirVolume)
		{
			InSwimAreaInternal = false;
			SwimAreaHeightAboveActor = 0f;
			WaterHeightAboveMe = 0f;
			if (IsDebug)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("Location", ActorComp.ActorLocation);
				instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]位于水体积空泡内,强制判定不在水域", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		float num = 0f;
		bool flag2;
		FVectorDouble actorLocation;
		if (ActorComp.IsRoleAndCtrlByMe)
		{
			CharacterUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
			if (unifiedStateComp != null && unifiedStateComp.PositionState == ECharPositionState.Air)
			{
				ActorComp.ActorVelocityProxy.Multiply((double)DeltaTime, TempVector);
				double addZ = Math.Min(0.0, GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector));
				TempVector.Set(500.0, 500.0, 5000.0);
				GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempVector, addZ);
				TsBaseCharacter actor = ActorComp.Actor;
				actorLocation = ActorComp.ActorLocation;
				FVectorDouble val = TempVector.ToUeVector(false);
				flag2 = UNavigationSystemV1.D_NavigationGetWaterSurface((UObject)(object)actor, ref actorLocation, ref val, ref num, (AActor)(object)ActorComp.Actor, TSubclassOf<UNavigationQueryFilter>.op_Implicit((UClass)null), ((ACharacter)ActorComp.Actor).CapsuleComponent.CapsuleHalfHeight + 50f);
				goto IL_028d;
			}
		}
		TsBaseCharacter actor2 = ActorComp.Actor;
		actorLocation = ActorComp.ActorLocation;
		flag2 = UNavigationSystemV1.D_NavigationGetWaterSurface((UObject)(object)actor2, ref actorLocation, ref waterAreaDetectExtent, ref num, (AActor)(object)ActorComp.Actor, TSubclassOf<UNavigationQueryFilter>.op_Implicit((UClass)null), ((ACharacter)ActorComp.Actor).CapsuleComponent.CapsuleHalfHeight + 50f);
		goto IL_028d;
		IL_028d:
		if (flag)
		{
			double num2 = ActorComp.ActorLocation.Z + surfaceDeltaZ;
			if (!flag2 || num2 > (double)num)
			{
				num = (float)num2;
				flag2 = true;
			}
		}
		InSwimAreaInternal = flag2;
		if (flag2)
		{
			WaterHeightAboveMe = (float)((double)num - ActorComp.FloorLocation.Z);
			SwimAreaHeightAboveActor = (float)((double)num - ActorComp.ActorLocationProxy.Z + 100.0);
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.强制游泳检测"]))
		{
			SwimAreaHeightAboveActor = 500f;
			InSwimAreaInternal = true;
		}
		else
		{
			SwimAreaHeightAboveActor = 0f;
		}
	}

	private bool InSwimArea()
	{
		return InSwimAreaInternal;
	}

	private void RemoveTraceElements()
	{
		if (WaterTrace != null)
		{
			((UTraceBaseElement)WaterTrace).Dispose();
			WaterTrace = null;
		}
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		ResetWaterLocation();
		if (!ActorComp.IsAutonomousProxy)
		{
			return;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.取消游泳检测"]) || TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不会入水"]))
		{
			if (((ObjectBase)((EntityComponent)this).Entity).Id == SceneTeamModel.Instance?.GetCurrentEntity?.Id)
			{
				TempPlayerLocation.DeepCopy(ActorComp.ActorLocationProxy);
				if (AnimComp != null)
				{
					GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempPlayerLocation, AnimComp.IkMeshOffset);
				}
				TempPlayerGravityUp.DeepCopy(GravityUtils.Instance.GetGravityUpForActor(ActorComp));
				CheckTagInWater(forceCheck: true);
				LastTickLocation.DeepCopy(ActorComp.ActorLocationProxy);
			}
			return;
		}
		RefreshSwimAreaHeight();
		if (InAirVolumeInternal)
		{
			LeaveSwimToFalling("[CharacterSwimComponent.OnTick] 空泡内强制出水");
		}
		if (IsRole)
		{
			if ((!(MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6)) || MoveComp.CharacterMovement.CustomMovementMode != 1) && !InSwimArea() && !ForceCheck)
			{
				if (MoveComp.FallingIntoWater && Time.Instance.Now > (double)LastEnterWaterTime)
				{
					MoveComp.FallingIntoWater = false;
					TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.空中入水"]);
					if (EnterSwimFromAirBuffIndex != 0)
					{
						((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>()?.RemoveBuffByHandle(EnterSwimFromAirBuffIndex, -1, "空中入水结束");
						EnterSwimFromAirBuffIndex = 0;
					}
				}
				LastTickLocation.DeepCopy(ActorComp.ActorLocationProxy);
				return;
			}
			DeltaTime = deltaTime * 0.001f;
			TempPlayerLocation.DeepCopy(ActorComp.ActorLocationProxy);
			if (AnimComp != null)
			{
				GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempPlayerLocation, AnimComp.IkMeshOffset);
			}
			TempPlayerGravityUp.DeepCopy(GravityUtils.Instance.GetGravityUpForActor(ActorComp));
			if (Vector.DistSquared(LastTickLocation, TempPlayerLocation) > 100000000.0)
			{
				if (IsDebug)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("LastTickLocation", LastTickLocation);
					buffer[1] = ("PlayerLocation", TempPlayerLocation);
					instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]与上一帧位置差巨大,重新设置这一帧位置", (ReadOnlySpan<(string, object)>)buffer);
				}
				LastTickLocation.DeepCopy(ActorComp.ActorLocationProxy);
			}
			if (CheckTagInOtherStateThenEnterWater(GetCurrentExpectedEnterState()))
			{
				Depth = 1f;
				LastTickLocation.DeepCopy(ActorComp.ActorLocationProxy);
				return;
			}
			CheckTagInWater();
			CheckCustomMovementIsSwim(DeltaTime);
			HasFloor = CheckHasArrivedFloorInSwimming();
			CheckSwimState();
			LastTickLocation.DeepCopy(ActorComp.ActorLocationProxy);
			ForceCheck = false;
			return;
		}
		if (!InSwimArea())
		{
			if (MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) && MoveComp.CharacterMovement.CustomMovementMode == 1)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					CustomMode = 0,
					Context = "[CharacterSwimComponent.OnTick]"
				});
			}
		}
		else
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp == null || !actorComp.ActorLocationProxy.Equals(ActorComp.LastActorLocation, 9.999999747378752E-05))
			{
				TickScoreController.Instance.SwimTickScore.AddScore(this);
			}
		}
		Vector.VectorCopy((IVector)(object)ActorComp.ActorLocationProxy, (IVector)(object)LastTickLocation);
	}

	public void ScoreUpdate()
	{
		if (((EntityComponent)this).Active && ActorComp != null)
		{
			Vector.VectorCopy((IVector)(object)ActorComp.ActorLocationProxy, (IVector)(object)TempPlayerLocation);
			SimpleCheckInWater();
		}
	}

	protected override bool OnEnd()
	{
		MoveComp?.UnregisterDebugToggle(this);
		ClearTempVector();
		RemoveTraceElements();
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		if (LeaveSwimProcessId != 0)
		{
			TickProcessSystem.Instance.UnregisterTickProcess(LeaveSwimProcessId);
			LeaveSwimProcessId = 0;
		}
		foreach (ITagTask disableTagTask in DisableTagTasks)
		{
			disableTagTask.EndTask();
		}
		DisableTagTasks.Clear();
		DisableTagSet.Clear();
		if (DisableTagHandle.HasValue)
		{
			((EntityComponent)this).Enable(DisableTagHandle, "[CharacterSwimComponent]组件结束");
			DisableTagHandle = null;
		}
		if (IsRole)
		{
			EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, ReceiveMoveStateChange);
			EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, ReceivePositionStateChanged);
			EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveSwim, ReceiveSwimEvent);
			EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, StateInheritHandle);
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)SetForceCheck);
			EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, TeleportComplete);
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)SetForceCheck);
		}
		return true;
	}

	protected override void OnEnable()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && LastTickLocation != null)
		{
			Vector? lastTickLocation = LastTickLocation;
			FVectorDouble actorLocation = ActorComp.ActorLocation;
			lastTickLocation.DeepCopy(ref actorLocation);
		}
	}

	private void CreateTempVector()
	{
		TempStartPoint = Vector.Create(0.0, 0.0, 0.0);
		TempEndPoint = Vector.Create(0.0, 0.0, 0.0);
		TempVector = Vector.Create(0.0, 0.0, 0.0);
		TempVector2 = Vector.Create(0.0, 0.0, 0.0);
		TempVector3 = Vector.Create(0.0, 0.0, 0.0);
		DetectFallIntoWaterPosition = Vector.Create(0.0, 0.0, 0.0);
		LastTickLocation = Vector.Create(0.0, 0.0, 0.0);
		TempPlayerLocation = Vector.Create(0.0, 0.0, 0.0);
		TempPlayerGravityUp = Vector.Create(0.0, 0.0, 1.0);
		TempWaterImpactPoint = Vector.Create(0.0, 0.0, double.MinValue);
		TempSwimImpactPoint = Vector.Create(0.0, 0.0, double.MinValue);
		TempSwimNormalPoint = Vector.Create(0.0, 0.0, 0.0);
	}

	private void ClearTempVector()
	{
		TempVector = null;
		TempVector2 = null;
		TempVector3 = null;
		TempStartPoint = null;
		TempEndPoint = null;
		DetectFallIntoWaterPosition = null;
		LastTickLocation = null;
		TempPlayerLocation = null;
		TempPlayerGravityUp = null;
		TempWaterImpactPoint = null;
		TempSwimImpactPoint = null;
		TempSwimNormalPoint = null;
	}

	private bool LoadActorInfo()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		Vector.VectorCopy((IVector)(object)ActorComp.ActorLocationProxy, (IVector)(object)TempPlayerLocation);
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		TagComp = component;
		UnifiedStateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		ClimbComp = ((EntityComponent)this).Entity.GetComponent<CharacterClimbComponent>();
		CharacterMoveComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		MoveComp = component2;
		CharacterHalfHeight = ActorComp.HalfHeight;
		Vector.VectorCopy((IVector)(object)ActorComp.ActorLocationProxy, (IVector)(object)LastTickLocation);
		return true;
	}

	private bool LoadConfig()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsRole)
		{
			return true;
		}
		SwimConfig instance = SwimConfig.Instance;
		RoleInfo value = ActorComp.CreatureData.GetRoleConfig().Value;
		SwimConfigInternal = instance.GetSwimConfigByRoleBodyId(value.RoleBody);
		if (SwimConfigInternal.HasValue)
		{
			SprintSwimOffset = 0f;
			Swim value2 = SwimConfigInternal.Value;
			SprintSwimOffsetLerpSpeed = value2.SprintZOffsetSpeed;
			return true;
		}
		return false;
	}

	private bool LoadCurve()
	{
		if (!IsRole)
		{
			return true;
		}
		SwimAcceleratorCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/Role/Common/Data/Curves/CT_SwimAcceleratorStrength.CT_SwimAcceleratorStrength");
		SwimRotationCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/Role/Common/Data/Curves/CT_SwimRotateSpeed.CT_SwimRotateSpeed");
		if (SwimAcceleratorCurve != null && SwimRotationCurve != null)
		{
			return true;
		}
		Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "游泳配置曲线加载失败，曲线为/Game/Aki/Character/Role/Common/Data/Curves/CT_SwimAcceleratorStrength.CT_SwimAcceleratorStrength或者/Game/Aki/Character/Role/Common/Data/Curves/CT_SwimRotateSpeed.CT_SwimRotateSpeed", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private ECheckFloorResult CheckHasArrivedFloorInSwimming()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!MoveComp.HasSwimmingBlock)
		{
			return ECheckFloorResult.None;
		}
		FFindFloorResult val = new FFindFloorResult();
		MoveComp.CharacterMovement.D_K2_FindFloor(TempPlayerLocation.ToUeVector(false), ref val);
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			bool? flag;
			if (characterMovement == null)
			{
				flag = null;
			}
			else
			{
				FHitResult hitResult = val.HitResult;
				flag = characterMovement.IsWalkable(ref hitResult);
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				return ECheckFloorResult.Floor;
			}
		}
		return ECheckFloorResult.NotFloor;
	}

	private void CheckTagInWater(bool forceCheck = false)
	{
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]) || forceCheck)
		{
			int num = (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑"]) ? 600 : 0);
			int num2 = (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.攀瀑"]) ? 250 : 0);
			Vector tempVector = TempVector;
			TempPlayerGravityUp.Multiply((double)(CharacterHalfHeight * 2f + (float)num), tempVector);
			Vector tempStartPoint = TempStartPoint;
			TempPlayerLocation.Addition(tempVector, tempStartPoint);
			TempPlayerGravityUp.Multiply((double)(CharacterHalfHeight + (float)num2), tempVector);
			Vector tempEndPoint = TempEndPoint;
			TempPlayerLocation.Subtraction(tempVector, tempEndPoint);
			Depth = DetectWaterDepth(tempStartPoint, tempEndPoint);
			WaterVolume = ((UTraceBaseElement)WaterTrace).HitResult.bBlockingHit;
			FixNormal(TempSwimNormalPoint);
		}
	}

	private bool UpdateWaterTraceResult(UKuroHitResult hitResult)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool flag2 = false;
		TempSwimImpactPoint.Reset();
		TempSwimNormalPoint.Reset();
		TempWaterImpactPoint.Reset();
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempSwimImpactPoint, double.MinValue);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempWaterImpactPoint, double.MinValue);
		double num = double.MinValue;
		double num2 = double.MinValue;
		int hitCount = hitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			TWeakObjectPtr<AActor> val = hitResult.Actors.Get(i);
			if (!val.IsValid(false, false))
			{
				continue;
			}
			if (UKuroCollisionLibrary.ActorHasTag(TWeakObjectPtr<AActor>.op_Implicit(val), ref TagWaterNoSwim, hitResult.ItemArray.Get(i)))
			{
				flag2 = true;
				TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)TempVector);
				double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector);
				if (znInGravityForActor > num2)
				{
					num2 = znInGravityForActor;
					TempWaterImpactPoint.DeepCopy(TempVector);
				}
				continue;
			}
			flag = true;
			TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)TempVector);
			double znInGravityForActor2 = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector);
			if (znInGravityForActor2 > num)
			{
				num = znInGravityForActor2;
				TraceElementCommon.Instance.GetImpactNormal(hitResult, i, (IVector)(object)TempSwimNormalPoint);
				TempSwimImpactPoint.DeepCopy(TempVector);
				SwimTime = hitResult.TimeArray.Get(i);
			}
		}
		if (!flag2 & flag)
		{
			TempWaterImpactPoint.DeepCopy(TempSwimImpactPoint);
		}
		return flag;
	}

	private EEnterWaterState GetCurrentExpectedEnterState()
	{
		if (MoveComp.FallingIntoWater)
		{
			return EEnterWaterState.Air;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
		{
			return EEnterWaterState.Air;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			return EEnterWaterState.Climb;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
		{
			return EEnterWaterState.Ground;
		}
		return EEnterWaterState.None;
	}

	private bool SimpleVisibleTrace(Vector start, Vector end, float scale = -1f)
	{
		if (scale < 0f)
		{
			scale = ActorComp.ScaledRadius;
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = scale;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)end);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		return TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "CharacterSwimComponent_CheckHasArrivedFloorInSwimming", "CharacterSwimComponent_CheckHasArrivedFloorInSwimming");
	}

	private bool SimpleWaterTrace(Vector start, Vector end)
	{
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)end);
		bool flag = TraceElementCommon.Instance.SphereTrace(WaterTrace, "CharacterSwimComponent_DetectWaterDepth");
		if (flag)
		{
			flag = UpdateWaterTraceResult(((UTraceBaseElement)WaterTrace).HitResult);
		}
		if (((UTraceBaseElement)WaterTrace).HitResult.bBlockingHit)
		{
			CheckHitWaterType();
		}
		if (flag)
		{
			return ((UTraceBaseElement)WaterTrace).HitResult.bBlockingHit;
		}
		return false;
	}

	private void CheckHitWaterType()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		TArray<TWeakObjectPtr<UPhysicalMaterial>> physMaterials = ((UTraceBaseElement)WaterTrace).HitResult.PhysMaterials;
		int hitCount = ((UTraceBaseElement)WaterTrace).HitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			UPrimitiveComponent val = ((UTraceBaseElement)WaterTrace).HitResult.Components.Get(i).Get();
			UPhysicalMaterial val2 = null;
			val2 = ((!(val is ULandscapeHeightfieldCollisionComponent)) ? UKuroCollisionLibrary.GetBodyInstance(((UTraceBaseElement)WaterTrace).HitResult, i).PhysMaterialOverride : TWeakObjectPtr<UPhysicalMaterial>.op_Implicit(physMaterials.Get(i)));
			if (val2 == null)
			{
				val2 = UKuroRenderingRuntimeBPPluginBPLibrary.GetComponentPhysicalMaterial(val);
			}
			if (val2 == null)
			{
				continue;
			}
			string name = ((UnrealUObject)val2).GetName();
			if (!(name == "CloudSeaLand"))
			{
				if (name == "GoldWater")
				{
					WaterType = 2;
				}
				else
				{
					WaterType = 0;
				}
			}
			else
			{
				WaterType = 1;
			}
			break;
		}
	}

	private bool SimpleCheckInWater()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Vector tempStartPoint = TempStartPoint;
		Vector tempEndPoint = TempEndPoint;
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]) && TagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.不会淹死"]))
		{
			tempStartPoint.DeepCopy(TempPlayerLocation);
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempStartPoint, 0.25 * (double)CharacterHalfHeight * 2.0);
			tempEndPoint.DeepCopy(TempPlayerLocation);
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempEndPoint, SwimAreaHeightAboveActor);
			if (!SimpleWaterTrace(tempStartPoint, tempEndPoint))
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					CustomMode = 0,
					Context = "[CharacterSwimComponent.SimpleCheckInWater]"
				});
				Depth = 0f;
			}
			else
			{
				Depth = 2f;
			}
		}
		else
		{
			tempStartPoint.DeepCopy(LastTickLocation);
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempStartPoint, CharacterHalfHeight * 2f);
			tempEndPoint.DeepCopy(TempPlayerLocation);
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempEndPoint, 0f - CharacterHalfHeight);
			Depth = DetectWaterDepth(tempStartPoint, tempEndPoint);
			if ((double)Depth > 0.75)
			{
				EnterSwimmingState();
				return true;
			}
		}
		return false;
	}

	private void SetDetectFallIntoWaterPosition(Vector hitLocation, float rootMotionBaseOffset)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		Vector tempVector = TempVector3;
		tempVector.DeepCopy(hitLocation);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempVector, rootMotionBaseOffset);
		DetectFallIntoWaterPosition.DeepCopy(tempVector);
		ActorComp.SetActorLocation(DetectFallIntoWaterPosition.ToUeVector(false), "游泳.游泳入水播放位置设置");
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			CustomMode = 0,
			Context = "[CharacterSwimComponent.SetDetectFallIntoWaterPosition]"
		});
		Vector tempVector2 = TempVector;
		tempVector2.Reset();
		MoveComp.SetForceSpeed((IVector)(object)tempVector2);
		if (IsDebug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("坐标：", DetectFallIntoWaterPosition);
			buffer[1] = ("强制速度：", tempVector2);
			instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]游泳触发入水机制,游泳入水设置位置", (ReadOnlySpan<(string, object)>)buffer);
			DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor1);
		}
	}

	public void DetectEnterWaterFromAir()
	{
		if (IsDivingEnabled() || GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy) > 0.0 || MoveComp.FallingIntoWater)
		{
			return;
		}
		Vector tempVector = TempVector;
		Vector tempVector2 = TempVector2;
		tempVector2.DeepCopy(ActorComp.ActorVelocityProxy);
		tempVector2.Multiply((double)DeltaTime, tempVector2);
		tempVector2.Addition(TempPlayerLocation, tempVector);
		if (SimpleVisibleTrace(TempPlayerLocation, tempVector))
		{
			return;
		}
		bool flag = SimpleWaterTrace(TempPlayerLocation, tempVector);
		float characterHalfHeight = CharacterHalfHeight;
		if (!flag)
		{
			Vector tempVector3 = TempVector2;
			tempVector3.DeepCopy(tempVector);
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempVector3, 0f - characterHalfHeight);
			if (SimpleVisibleTrace(tempVector, tempVector3))
			{
				return;
			}
			flag = SimpleWaterTrace(tempVector, tempVector3);
		}
		if (!flag)
		{
			return;
		}
		FixNormal(TempSwimNormalPoint);
		if (!IsNormalAccepted(TempSwimNormalPoint))
		{
			return;
		}
		Vector tempStartPoint = TempStartPoint;
		tempStartPoint.DeepCopy(TempSwimImpactPoint);
		Vector tempEndPoint = TempEndPoint;
		tempEndPoint.DeepCopy(tempStartPoint);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempEndPoint, (double)(0f - CharacterHalfHeight) * 0.75 * 2.0);
		if (!SimpleVisibleTrace(tempStartPoint, tempEndPoint))
		{
			SkillComp.StopAllSkills("CharacterSwimComponent.DetectEnterWaterFromAir");
			SetDetectFallIntoWaterPosition(tempStartPoint, characterHalfHeight);
			TagComp.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.空中入水"]);
			CharacterBuffComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
			if (component != null)
			{
				EnterSwimFromAirBuffIndex = component.AddBuffLocal(3098L, new AddBuffParam
				{
					InstigatorId = ActorComp.CreatureData.GetCreatureDataId(),
					Duration = 1f,
					Reason = "空中入水"
				});
			}
			MoveComp.FallingIntoWater = true;
			LastEnterWaterTime = (float)Time.Instance.Now + 500f;
		}
	}

	private void FixNormal(Vector inVector)
	{
		double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, inVector);
		if (znInGravityForActor < 0.0)
		{
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, inVector, (0.0 - znInGravityForActor) * 2.0);
		}
	}

	private bool CheckIntoWater(Vector start, Vector end, float enterWaterZ)
	{
		start.Subtraction(end, TempVector);
		if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector) < 0.0)
		{
			return false;
		}
		if (DetectWaterDepth(start, end) == 0f)
		{
			return false;
		}
		if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempSwimImpactPoint) < (double)enterWaterZ)
		{
			return false;
		}
		FixNormal(TempSwimNormalPoint);
		return IsNormalAccepted(TempSwimNormalPoint);
	}

	private bool CheckTagFromAir()
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (!MoveComp.FallingIntoWater)
		{
			DetectEnterWaterFromAir();
		}
		Vector tempStartPoint = TempStartPoint;
		Vector tempEndPoint = TempEndPoint;
		tempStartPoint.DeepCopy(TempPlayerLocation);
		GravityUtils.Instance.SetZnInGravityForActor(ActorComp, tempStartPoint, GravityUtils.Instance.GetZnInGravityForActor(ActorComp, LastTickLocation) + (double)CharacterHalfHeight);
		tempEndPoint.DeepCopy(TempPlayerLocation);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempEndPoint, 0f - CharacterHalfHeight);
		if (CheckIntoWater(tempStartPoint, tempEndPoint, (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempPlayerLocation)))
		{
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempEndPoint, (double)(0f - CharacterHalfHeight) * 0.75 * 2.0);
			if (SimpleVisibleTrace(tempStartPoint, tempEndPoint, 1f))
			{
				return false;
			}
			EnterSwimmingState();
			if (!IsDivingEnabled())
			{
				TempPlayerLocation.Subtraction(TempSwimImpactPoint, TempVector);
				if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector) < (double)(0f - CharacterHalfHeight))
				{
					ActorComp.SetActorLocation(TempSwimImpactPoint.ToUeVector(false), "游泳.入水位置修正");
				}
			}
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发空中入水", default(ReadOnlySpan<(string, object)>));
				DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor2);
			}
			return true;
		}
		return false;
	}

	private bool CheckTagFromGround()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		Vector tempStartPoint = TempStartPoint;
		Vector tempEndPoint = TempEndPoint;
		tempStartPoint.DeepCopy(TempPlayerLocation);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempStartPoint, CharacterHalfHeight);
		tempEndPoint.DeepCopy(TempPlayerLocation);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, tempEndPoint, 0f - CharacterHalfHeight);
		if (CheckIntoWater(tempStartPoint, tempEndPoint, (float)(GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempPlayerLocation) + 0.25 * (double)CharacterHalfHeight * 2.0)))
		{
			EnterSwimmingState();
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发地面入水", default(ReadOnlySpan<(string, object)>));
				DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor2);
			}
			return true;
		}
		return false;
	}

	private bool CheckTagFromClimb()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (ClimbComp.GetTsClimbState().攀爬状态 == EClimbState.退出攀爬)
		{
			return false;
		}
		Vector tempVector = TempVector;
		tempVector.DeepCopy(TempPlayerGravityUp);
		tempVector.Multiply((double)CharacterHalfHeight, tempVector);
		LastTickLocation.Addition(tempVector, TempStartPoint);
		TempPlayerLocation.Subtraction(tempVector, TempEndPoint);
		if (CheckIntoWater(TempStartPoint, TempEndPoint, (float)(GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempPlayerLocation) + 0.8 * (double)CharacterHalfHeight)))
		{
			if (SimpleVisibleTrace(TempStartPoint, TempEndPoint, 1f))
			{
				return false;
			}
			EnterSwimmingState();
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发攀爬入水", default(ReadOnlySpan<(string, object)>));
				DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor2);
			}
			return true;
		}
		return false;
	}

	public bool CheckUpWaterSurface()
	{
		Vector tempStartPoint = TempStartPoint;
		TempPlayerGravityUp.Multiply((double)SwimAreaHeightAboveActor, tempStartPoint);
		tempStartPoint.Addition(TempPlayerLocation, tempStartPoint);
		Vector tempEndPoint = TempEndPoint;
		TempPlayerGravityUp.Multiply((double)CharacterHalfHeight, tempEndPoint);
		tempEndPoint.Addition(TempPlayerLocation, tempEndPoint);
		bool flag = CheckIntoWater(tempStartPoint, tempEndPoint, (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, tempEndPoint));
		if (flag && SimpleVisibleTrace(tempEndPoint, TempSwimImpactPoint))
		{
			UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
			TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)TempVector);
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector);
			TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)WaterTrace).HitResult, 0, (IVector)(object)TempVector);
			double znInGravityForActor2 = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector);
			if (znInGravityForActor < znInGravityForActor2)
			{
				ResetWaterLocation();
				return false;
			}
		}
		return flag;
	}

	private bool CheckTagFromUp()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CheckUpWaterSurface();
		if (flag)
		{
			EnterSwimmingState();
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发保底的向上探测入水", default(ReadOnlySpan<(string, object)>));
				DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor2);
			}
		}
		return flag;
	}

	private bool CheckTagInOtherStateThenEnterWater(EEnterWaterState enterState)
	{
		if (MoveComp.FallingIntoWater && Time.Instance.Now > (double)LastEnterWaterTime)
		{
			MoveComp.FallingIntoWater = false;
			TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.空中入水"]);
			if (EnterSwimFromAirBuffIndex != 0)
			{
				((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>()?.RemoveBuffByHandle(EnterSwimFromAirBuffIndex, -1, "空中入水结束");
				EnterSwimFromAirBuffIndex = 0;
			}
		}
		bool flag = false;
		switch (enterState)
		{
		case EEnterWaterState.None:
			flag = false;
			break;
		case EEnterWaterState.Air:
			flag = CheckTagFromAir();
			break;
		case EEnterWaterState.Climb:
			flag = CheckTagFromClimb();
			break;
		case EEnterWaterState.Ground:
			flag = CheckTagFromGround();
			break;
		}
		if (enterState != EEnterWaterState.None && !flag)
		{
			flag = CheckTagFromUp();
		}
		return flag;
	}

	private void CheckCustomMovementIsSwim(float deltaTime)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) && MoveComp.CharacterMovement.CustomMovementMode == 1)
		{
			float sprintSwimOffset;
			if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]))
			{
				sprintSwimOffset = 0f;
			}
			else
			{
				Swim value = SwimConfigInternal.Value;
				sprintSwimOffset = value.SprintZOffsetRate * ActorComp.Radius;
			}
			SprintSwimOffset = sprintSwimOffset;
			MoveComp.FallingIntoWater = false;
		}
	}

	private bool IsNormalAccepted(Vector normal)
	{
		return MathUtils.Instance.DotProduct((IVector)(object)normal, (IVector)(object)MoveComp.GravityUp) > 0.173;
	}

	private void LeaveSwim()
	{
		BuffIndex = 0L;
		SprintSwimOffset = 0f;
	}

	private void CheckSwimState()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]))
		{
			return;
		}
		if (WaterVolume && !IsNormalAccepted(TempSwimNormalPoint))
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				CustomMode = 0,
				Context = "[CharacterSwimComponent.CheckSwimState] 1"
			});
			if (IsDebug)
			{
				Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发水面角度不够游泳支持触发出水", new ReadOnlySpan<(string, object)>(("水面法线:", (object)TempSwimNormalPoint)));
				DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor3);
			}
		}
		else if (!WaterVolume && !MoveComp.FallingIntoWater)
		{
			if (!CheckUpWaterSurface())
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					CustomMode = 0,
					Context = "[CharacterSwimComponent.CheckSwimState] 2"
				});
				LeaveSwim();
				if (IsDebug)
				{
					Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]游泳向上探测出水未有水面触发出水", default(ReadOnlySpan<(string, object)>));
					DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor3);
				}
			}
			else
			{
				Depth = 2f;
			}
		}
		else
		{
			if (!((double)Depth <= 0.7))
			{
				return;
			}
			if (HasFloor == ECheckFloorResult.Floor)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					CustomMode = 0,
					Context = "[CharacterSwimComponent.CheckSwimState] 3"
				});
				if (IsDebug)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("当前深度:", Depth);
					buffer[1] = ("出水深度:", 0.7);
					instance.Info((ELogModule)85, (ELogAuthor)58, "[游泳组件]触发碰撞并且游泳深度不够触发出水", (ReadOnlySpan<(string, object)>)buffer);
					DrawDebugCapsuleComponent(CharacterSwimUtils.DebugColor3);
				}
			}
			else if (HasFloor == ECheckFloorResult.NotFloor)
			{
				ActorComp?.SetActorLocation(ActorComp.LastActorLocation.ToUeVector(false), "SwimOff", sweep: false);
			}
		}
	}

	public bool CheckCanEnterClimbFromSwim()
	{
		if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]))
		{
			return true;
		}
		return (double)Depth <= 0.8;
	}

	private float DetectWaterDepth(Vector start, Vector end)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!SimpleWaterTrace(start, end))
		{
			return 0f;
		}
		if (IsDebug)
		{
			FVectorDouble val = TempSwimImpactPoint.ToUeVector(false);
			DrawDebugSphere(FVectorDouble.op_Implicit(ref val), CharacterSwimUtils.DebugColor2);
		}
		start.Subtraction(end, TempVector3);
		return (float)(GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TempVector3) * (double)(1f - SwimTime) / (double)(2f * CharacterHalfHeight));
	}

	private void RefreshSwimBuff()
	{
		CharacterUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
		if (unifiedStateComp == null || unifiedStateComp.PositionState != ECharPositionState.Water)
		{
			BuffIndex = 0L;
			return;
		}
		if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.游泳.游泳体力消耗"]))
		{
			BuffIndex = 0L;
			return;
		}
		bool hasMoveInput = MoveComp.HasMoveInput;
		BuffIndex = SwimConfig.Instance.GetSwimBuffId(hasMoveInput, IsFastSwim).Value;
	}

	private void ResetWaterLocation()
	{
		if (TempSwimImpactPoint != null)
		{
			TempSwimImpactPoint.Reset();
		}
		if (TempSwimNormalPoint != null)
		{
			TempSwimNormalPoint.Reset();
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempSwimNormalPoint, double.MinValue);
		}
		if (TempWaterImpactPoint != null)
		{
			TempWaterImpactPoint.Reset();
			GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempWaterImpactPoint, double.MinValue);
		}
	}

	public FVectorDouble GetWaterLocation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return TempWaterImpactPoint.ToUeVector(false);
	}

	public FVectorDouble GetSwimLocation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return TempSwimImpactPoint.ToUeVector(false);
	}

	public bool GetWaterVolume()
	{
		return WaterVolume;
	}

	public void SetEnterWaterState(bool isEnter)
	{
		SwimState = (isEnter ? ESwimState.Other : ESwimState.Swim);
	}

	public (float Depth, float WaterHeight, Vector SurfaceNormal, Vector Velocity, Vector Location)? GetAboveFootWaterSurfaceInfo()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp?.SkeletalMesh == null)
		{
			return null;
		}
		if (!InSwimArea() || Depth <= 0f || TempSwimNormalPoint == null)
		{
			return null;
		}
		if (Depth == 2f)
		{
			return null;
		}
		float item = Depth * CharacterHalfHeight * 2f;
		FixNormal(TempSwimNormalPoint);
		Vector item2 = Vector.Create((IVector)(object)TempSwimNormalPoint);
		Vector val = Vector.Create();
		FVectorDouble val2 = ((USceneComponent)ActorComp.SkeletalMesh).D_K2_GetComponentLocation();
		val.FromUeVector(ref val2);
		Vector item3 = Vector.Create((IVector)(object)ActorComp.ActorVelocityProxy);
		return (Depth, item, item2, item3, val);
	}

	private void DrawDebugCapsuleComponent(FLinearColor color)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugCapsule((UObject)(object)ActorComp.Actor, ((AActor)ActorComp.Actor).D_K2_GetActorLocation(), ((ACharacter)ActorComp.Actor).CapsuleComponent.CapsuleHalfHeight, ((ACharacter)ActorComp.Actor).CapsuleComponent.CapsuleRadius, ((AActor)ActorComp.Actor).K2_GetActorRotation(), (Nullable)color, 5f, 2f);
	}

	private void DrawDebugSphere(FVector location, FLinearColor color)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)ActorComp.Actor, FVectorDouble.op_Implicit(ref location), ((ACharacter)ActorComp.Actor).CapsuleComponent.CapsuleHalfHeight, 12, (Nullable)color, 0f, 1f);
	}

	public void SetDebug(bool debug)
	{
		IsDebug = debug;
		((UTraceBaseElement)WaterTrace).SetDrawDebugTrace((EDrawDebugTrace)(IsDebug ? 2 : 0));
	}

	public void SetMoveDebug(bool debugLog, bool debugDraw)
	{
		SetDebug(debugLog | debugDraw);
	}

	public void LogSwimTriggerCount()
	{
		_ = IsDebug;
	}

	public static void CreateStaticDefaultValue()
	{
		UseSwimTrigger = false;
	}

	public static void ResetStaticDefaultValue()
	{
		UseSwimTrigger = false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSwimComponent characterSwimComponent = (CharacterSwimComponent)(object)componentTemplate;
		IsDebug = characterSwimComponent.IsDebug;
		if (characterSwimComponent.DisableTagSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(DisableTagSet), "DisableTagSet"))
		{
			return false;
		}
		if (characterSwimComponent.DisableTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableTagTasks), "DisableTagTasks"))
		{
			return false;
		}
		DisableTagHandle = characterSwimComponent.DisableTagHandle;
		LeaveSwimProcessId = characterSwimComponent.LeaveSwimProcessId;
		if (characterSwimComponent.TempPlayerLocation == null)
		{
			TempPlayerLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempPlayerLocation), "TempPlayerLocation"))
		{
			return false;
		}
		if (characterSwimComponent.TempPlayerGravityUp == null)
		{
			TempPlayerGravityUp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempPlayerGravityUp), "TempPlayerGravityUp"))
		{
			return false;
		}
		CharacterHalfHeight = characterSwimComponent.CharacterHalfHeight;
		if (characterSwimComponent.LastTickLocation == null)
		{
			LastTickLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastTickLocation), "LastTickLocation"))
		{
			return false;
		}
		HasFloor = characterSwimComponent.HasFloor;
		Depth = characterSwimComponent.Depth;
		RotateSpeed = characterSwimComponent.RotateSpeed;
		if (characterSwimComponent.SwimAcceleratorCurve == null)
		{
			SwimAcceleratorCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SwimAcceleratorCurve), "SwimAcceleratorCurve"))
		{
			return false;
		}
		if (characterSwimComponent.SwimRotationCurve == null)
		{
			SwimRotationCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SwimRotationCurve), "SwimRotationCurve"))
		{
			return false;
		}
		if (characterSwimComponent.TempWaterImpactPoint == null)
		{
			TempWaterImpactPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempWaterImpactPoint), "TempWaterImpactPoint"))
		{
			return false;
		}
		if (characterSwimComponent.TempSwimImpactPoint == null)
		{
			TempSwimImpactPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempSwimImpactPoint), "TempSwimImpactPoint"))
		{
			return false;
		}
		if (characterSwimComponent.TempSwimNormalPoint == null)
		{
			TempSwimNormalPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempSwimNormalPoint), "TempSwimNormalPoint"))
		{
			return false;
		}
		SwimTime = characterSwimComponent.SwimTime;
		WaterVolume = characterSwimComponent.WaterVolume;
		WaterSlope = characterSwimComponent.WaterSlope;
		MaxSpeed = characterSwimComponent.MaxSpeed;
		if (characterSwimComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterSwimComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterSwimComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		if (characterSwimComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterSwimComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterSwimComponent.ClimbComp == null)
		{
			ClimbComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbComp), "ClimbComp"))
		{
			return false;
		}
		if (characterSwimComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterSwimComponent.TempVector == null)
		{
			TempVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterSwimComponent.TempVector2 == null)
		{
			TempVector2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterSwimComponent.TempVector3 == null)
		{
			TempVector3 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector3), "TempVector3"))
		{
			return false;
		}
		if (characterSwimComponent.TempStartPoint == null)
		{
			TempStartPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempStartPoint), "TempStartPoint"))
		{
			return false;
		}
		if (characterSwimComponent.TempEndPoint == null)
		{
			TempEndPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempEndPoint), "TempEndPoint"))
		{
			return false;
		}
		SwimConfigInternal = characterSwimComponent.SwimConfigInternal;
		SprintSwimOffset = characterSwimComponent.SprintSwimOffset;
		SprintSwimOffsetLerpSpeed = characterSwimComponent.SprintSwimOffsetLerpSpeed;
		DeltaTime = characterSwimComponent.DeltaTime;
		if (characterSwimComponent.DetectFallIntoWaterPosition == null)
		{
			DetectFallIntoWaterPosition = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DetectFallIntoWaterPosition), "DetectFallIntoWaterPosition"))
		{
			return false;
		}
		BuffIndexInternal = characterSwimComponent.BuffIndexInternal;
		EnterSwimFromAirBuffIndex = characterSwimComponent.EnterSwimFromAirBuffIndex;
		IsFastSwim = characterSwimComponent.IsFastSwim;
		SwimState = characterSwimComponent.SwimState;
		LastEnterWaterTime = characterSwimComponent.LastEnterWaterTime;
		if (characterSwimComponent.WaterTrace == null)
		{
			WaterTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterTrace), "WaterTrace"))
		{
			return false;
		}
		InSwimTriggerCount = characterSwimComponent.InSwimTriggerCount;
		IsRole = characterSwimComponent.IsRole;
		SwimAreaHeightAboveActor = characterSwimComponent.SwimAreaHeightAboveActor;
		InSwimAreaInternal = characterSwimComponent.InSwimAreaInternal;
		InAirVolumeInternal = characterSwimComponent.InAirVolumeInternal;
		WaterHeightAboveMe = characterSwimComponent.WaterHeightAboveMe;
		ForceCheck = characterSwimComponent.ForceCheck;
		WaterTypeInternal = characterSwimComponent.WaterTypeInternal;
		return true;
	}
}
