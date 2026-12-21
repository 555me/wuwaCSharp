using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class CharacterFloatingComponent : EntityComponent, IStaticVariableResetter
{
	private const string PROFILE_KEY = "Floating";

	private const int TRACE_ERROR_VALUE = 1;

	private const int COMPONENT_DISABLE_KEY = -1;

	private const int FAST_MOVE_MIX = 1;

	private const float NORMAL_MOVE_MIX = 0.5f;

	private const int MAX_FLOOR_DIST = 999999999;

	private const int WATER_TRACE_DEPTH = 550;

	private const int TRACE_ERROR_THRESHOLD = 3;

	[StaticVariableRuleIgnore]
	public static readonly List<int> EmptyArray;

	[StaticVariableRuleIgnore]
	public static readonly ECharMoveState[] BeHitMoveStateList;

	public bool InFloatingState;

	public bool InLockTargetState;

	public float SpeedInternal;

	public bool IsSprintMove;

	public float FloatingMoveMixInternal = 1f;

	public readonly float FloatingSpeedMixInternal = 1f;

	public EFloatingMovementType FloatingMoveType;

	public bool HadFloatingMoveInput;

	public bool HasFloatingMoveInput;

	public bool IsOnWater;

	public float WaterDist;

	private bool InBattleBubble;

	public FFindFloorResult? CurrentFloor;

	public UPrimitiveComponent? CurrentBase;

	public bool HitFloorNonFloor;

	public float HitFloorDist;

	public bool IsNearGround;

	public float NearGroundDist;

	public bool IsOnGround;

	public bool HasGroundTag;

	public bool HasAirTag;

	public bool WasNearGround;

	public float WasNearGroundDist;

	public bool WasOnGround;

	public FloatingMovementConfig? Config;

	public UKuroCustomMovementFloating? FloatingConfigHolder;

	private bool FloatingConfigLoaded;

	private bool UsingDefaultConfig;

	public BaseTagComponent? TagComp;

	public CharacterMoveComponent? MoveComp;

	public CharacterActorComponent? ActorComp;

	public CharacterAnimationComponent? AnimComp;

	public CharacterUnifiedStateComponent? StateComp;

	public CharacterTimeScaleComponent? TimeScaleComp;

	public CreatureDataComponent? CreatureDataComp;

	public CharacterInputComponent? InputComp;

	private StateMachine<CharacterFloatingComponent, EFloatingMovementType>? StateMachine;

	private int ComponentDisableHandle = -1;

	public readonly Vector MoveDelta = Vector.Create();

	public readonly Vector TempVector = Vector.Create();

	public readonly Vector TempVector2 = Vector.Create();

	public readonly Vector TempVector3 = Vector.Create();

	public readonly Vector TempInputDirection = Vector.Create();

	public readonly Rotator TempRotator = Rotator.Create();

	public static bool Debug;

	private ITagTask? FloatingEnableListener;

	private ITagTask? FloatingMoveModeListener;

	private ITagTask? FloatingSprintListener;

	private ITagTask? BattleBubbleListener;

	public override Type[] Dependencies => new Type[1] { typeof(CharacterMoveComponent) };

	public bool IsFloating => InFloatingState;

	public bool IsFloatingMove => Speed > 1f;

	public Vector FloatingLocalDirection
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			Vector tempVector = TempVector;
			FTransformDouble actorTransform = ActorComp.ActorTransform;
			FVectorDouble val = TempInputDirection.ToUeVector(false);
			FVectorDouble val2 = actorTransform.InverseTransformVector(ref val);
			tempVector.FromUeVector(ref val2);
			return TempVector;
		}
	}

	public float FloatingMoveMix => FloatingMoveMixInternal;

	public float FloatingSpeedMix => FloatingSpeedMixInternal;

	public float Speed => SpeedInternal;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterFloatingComponent()
	{
		EmptyArray = new List<int>();
		BeHitMoveStateList = new ECharMoveState[6]
		{
			ECharMoveState.KnockDown,
			ECharMoveState.Parry,
			ECharMoveState.SoftKnock,
			ECharMoveState.HeavyKnock,
			ECharMoveState.KnockUp,
			ECharMoveState.Captured
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		TimeScaleComp = ((EntityComponent)this).Entity.GetComponent<CharacterTimeScaleComponent>();
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		InputComp = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp != null && ((EntityComponent)creatureDataComp).Valid && CreatureModel.Instance.GetPlayerId() == CreatureDataComp.GetPlayerId())
		{
			AddFloatingStateListener();
			InitFloatingStateMachine();
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
			EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
			EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUpEnable, OnRoleInheritTransform);
		}
		ComponentDisableHandle = ((EntityComponent)this).Disable("悬浮组件默认禁用");
		return true;
	}

	protected override void OnActivate()
	{
		if (StateMachine != null)
		{
			RegisterFloatingConfig();
		}
	}

	protected override void OnEnable()
	{
		_ = Debug;
		EnterFloatingState(forceEnter: true);
		ClearCacheInputDirect();
		EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnBeginSkill);
		EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
	}

	protected override void OnDisable(string reason)
	{
		ClearCacheInputDirect();
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnBeginSkill))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnBeginSkill);
		}
		if (EventSystem.Instance.HasWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd))
		{
			EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
		}
	}

	protected override bool OnEnd()
	{
		FloatingConfigHolder = null;
		BattleBubbleListener?.EndTask();
		BattleBubbleListener = null;
		InBattleBubble = false;
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsAutonomousProxy)
		{
			return true;
		}
		StateMachine = null;
		FloatingEnableListener?.EndTask();
		FloatingMoveModeListener?.EndTask();
		FloatingSprintListener?.EndTask();
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoUpEnable, OnRoleInheritTransform);
		return true;
	}

	public void EnableFloating()
	{
		if (InFloatingState)
		{
			Log.Instance.Warn((ELogModule)85, (ELogAuthor)58, "[悬浮模式]重复进入", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InFloatingState = true;
		Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[悬浮模式][总开关]进入悬浮模式", default(ReadOnlySpan<(string, object)>));
		InitConfig(EnterFloatingInternal);
	}

	public void DisableFloating()
	{
		if (InFloatingState)
		{
			InFloatingState = false;
			Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[悬浮模式][总开关]离开悬浮模式", default(ReadOnlySpan<(string, object)>));
			LeaveFloatingInternal();
		}
	}

	public void JumpPressInAir()
	{
		_ = Debug;
		EnterRiseState();
	}

	public void JumpRelease()
	{
		_ = Debug;
		EnterFloatingState();
	}

	public void CtrlPress()
	{
		if (Info.Instance.IsInTouch())
		{
			_ = Debug;
			EnterDropState();
		}
	}

	public void CtrlRelease()
	{
		if (FloatingMoveType == EFloatingMovementType.Drop)
		{
			_ = Debug;
			EnterFloatingState();
		}
		else
		{
			_ = Debug;
			EnterDropState();
		}
	}

	private void EnterDefaultState()
	{
		if (FloatingMoveType != EFloatingMovementType.None)
		{
			UpdateState(EFloatingMovementType.None);
		}
	}

	private void EnterRiseState()
	{
		EnterFloatingInternal();
		if (FloatingMoveType != EFloatingMovementType.Rise && !UpdateState(EFloatingMovementType.Rise))
		{
			_ = Debug;
			EnterFloatingState();
		}
	}

	private void EnterFloatingState(bool forceEnter = false)
	{
		EnterFloatingInternal();
		if ((FloatingMoveType != EFloatingMovementType.Floating || forceEnter) && !UpdateState(EFloatingMovementType.Floating))
		{
			_ = Debug;
			EnterDropState();
		}
	}

	private void EnterDropState()
	{
		EnterFloatingInternal();
		if (FloatingMoveType != EFloatingMovementType.Drop && !UpdateState(EFloatingMovementType.Drop))
		{
			_ = Debug;
			EnterWalkState();
		}
	}

	private void EnterWalkState()
	{
		if (FloatingMoveType != EFloatingMovementType.Walk && !UpdateState(EFloatingMovementType.Walk))
		{
			_ = Debug;
			EnterDropState();
		}
	}

	private bool UpdateState(EFloatingMovementType state)
	{
		return StateMachine.Switch(state);
	}

	private void EnterFloatingInternal()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		CharacterUnifiedStateComponent? stateComp = StateComp;
		if (stateComp == null || stateComp.PositionState != ECharPositionState.Floating)
		{
			MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)6,
				CustomMode = 15,
				Context = "[CharacterFloatingComponent.Enter]"
			});
		}
		if (ComponentDisableHandle != -1)
		{
			int componentDisableHandle = ComponentDisableHandle;
			ComponentDisableHandle = -1;
			((EntityComponent)this).Enable((int?)componentDisableHandle, "[悬浮模式][总开关]开启悬浮组件Tick功能");
		}
	}

	private void LeaveFloatingInternal()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsOnGround || IsNearGround;
		ReleaseGroundTag();
		IsOnWater = false;
		IsOnGround = false;
		IsNearGround = false;
		CurrentBase = null;
		CharacterUnifiedStateComponent? stateComp = StateComp;
		if (stateComp != null && stateComp.PositionState == ECharPositionState.Floating)
		{
			if (flag)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[CharacterFloatingComponent.Leave] Walking"
				});
			}
			else
			{
				MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterFloatingComponent.Leave] Falling"
				});
			}
		}
		MoveComp?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		if (ComponentDisableHandle == -1)
		{
			ComponentDisableHandle = ((EntityComponent)this).Disable("[悬浮模式][总开关]关闭悬浮组件Tick功能");
		}
	}

	private bool QueryInputAction(AkiClient.Game.Aki.Character.Input.Enum.EInputAction inputAction)
	{
		if (InputComp != null)
		{
			return InputController.Instance.IsKeyDown(inputAction);
		}
		return false;
	}

	private void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		if (InFloatingState)
		{
			if (newPositionState == ECharPositionState.Floating)
			{
				_ = Debug;
				EnterFloatingState();
			}
			else if (oldPositionState == ECharPositionState.Floating)
			{
				_ = Debug;
				EnterDefaultState();
			}
			ClearCacheInputDirect();
		}
	}

	private void OnUnifiedMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (InFloatingState && newMoveState != ECharMoveState.Floating && newMoveState != ECharMoveState.Rise && newMoveState != ECharMoveState.Drop && newMoveState != ECharMoveState.FloatingGround)
		{
			_ = Debug;
			EnterDefaultState();
		}
	}

	private void OnStateInherit(Entity? other, bool notInheritMoveAndAnim)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (other == null || !((ObjectBase)other).Valid)
		{
			return;
		}
		CharacterUnifiedStateComponent component = other.GetComponent<CharacterUnifiedStateComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		CharacterFloatingComponent component2 = other.GetComponent<CharacterFloatingComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid || !component2.InFloatingState)
		{
			return;
		}
		if (!InFloatingState)
		{
			if (!component2.IsNearGround)
			{
				MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterFloatingComponent.OnStateInherit] Falling"
				});
			}
		}
		else
		{
			_ = Debug;
			StateComp.SetPositionState(component.PositionState);
		}
	}

	private void OnRoleInheritTransform()
	{
		if (InFloatingState)
		{
			DetectFloor();
			CheckGround();
		}
	}

	private void OnBeginSkill(int skillId, bool isAutonomousProxy)
	{
		_ = Debug;
		EnterDefaultState();
		ClearCacheInputDirect();
	}

	private void OnCharSkillEnd(int entityId, int skillId)
	{
		if (StateComp.PositionState == ECharPositionState.Floating)
		{
			if (FloatingMoveType == EFloatingMovementType.None || FloatingMoveType == EFloatingMovementType.Drop)
			{
				_ = Debug;
				EnterFloatingState();
			}
			ClearCacheInputDirect();
		}
	}

	private void OnBeforeChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (InFloatingState && newEntity != oldEntity && (object)((EntityComponent)this).Entity == oldEntity?.Entity)
		{
			WasNearGround = IsNearGround;
			WasNearGroundDist = NearGroundDist;
			WasOnGround = IsOnGround;
			MoveComp?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
			SpeedInternal = 0f;
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (Config == null || !InFloatingState)
		{
			return;
		}
		if (newEntity.Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			if (StateComp.PositionState != ECharPositionState.Floating)
			{
				return;
			}
			if (FloatingMoveType == EFloatingMovementType.None || FloatingMoveType == EFloatingMovementType.Drop)
			{
				_ = Debug;
				EnterFloatingState();
			}
			ClearCacheInputDirect();
		}
		if (oldEntity?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			_ = Debug;
			EnterDefaultState();
			ClearCacheInputDirect();
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		HasFloatingMoveInput = false;
		if (InFloatingState && Config != null && ActorComp != null)
		{
			CharacterMoveComponent? moveComp = MoveComp;
			if (moveComp != null && ((EntityComponent)moveComp).Active && TagComp != null && AnimComp != null && StateComp != null && TimeScaleComp != null && CreatureDataComp != null && StateMachine != null)
			{
				if ((MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) && MoveComp.CharacterMovement.CustomMovementMode == 5) || StateComp.PositionSubState == ECharPositionSubState.WaterSurface)
				{
					RefreshMoveState();
					TriggerFloatingMoveEvent();
				}
				else if (MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3))
				{
					EnterDefaultState();
					TriggerFloatingMoveEvent();
				}
				else if (StateComp.PositionState == ECharPositionState.Ground)
				{
					EnterFloatingInternal();
					TriggerFloatingMoveEvent();
				}
				else if (StateComp.PositionState == ECharPositionState.Floating)
				{
					RefreshMoveState();
					TriggerFloatingMoveEvent();
					StateMachine.Update(delta * TimeScaleComp.CurrentTimeScale * ((EntityComponent)ActorComp).TimeDilation * 0.001f);
				}
				return;
			}
		}
		TriggerFloatingMoveEvent();
	}

	public void UpdateMove(float deltaSeconds, Vector output)
	{
		output.DeepCopy(ActorComp.InputDirectProxy);
		TempInputDirection.DeepCopy(output);
		output.MultiplyEqual((double)(SpeedInternal * deltaSeconds));
	}

	public void UpdateSpeed(float second)
	{
		if (ActorComp.InputDirectProxy.IsNearlyZero(0.0001))
		{
			if (Speed > 0f)
			{
				SpeedInternal = Math.Max(Speed - Config.SpeedAcceleration * second, 0f);
			}
			else
			{
				SpeedInternal = 0f;
			}
			FloatingMoveMixInternal = MathUtils.Instance.Lerp(FloatingMoveMix, 0f, Config.AnimLerpAlpha);
		}
		else if (IsSprintMove)
		{
			if (Speed < Config.SprintSpeed)
			{
				SpeedInternal = Math.Min(Speed + Config.SpeedAcceleration * second, Config.SprintSpeed);
			}
			else
			{
				SpeedInternal = Math.Max(Speed - Config.SpeedAcceleration * second, Config.SprintSpeed);
			}
			FloatingMoveMixInternal = MathUtils.Instance.Lerp(FloatingMoveMix, 1f, Config.AnimLerpAlpha);
		}
		else
		{
			if (Speed < Config.MoveSpeed)
			{
				SpeedInternal = Math.Min(Speed + Config.SpeedAcceleration * second, Config.MoveSpeed);
			}
			else
			{
				SpeedInternal = Math.Max(Speed - Config.SpeedAcceleration * second, Config.MoveSpeed);
			}
			FloatingMoveMixInternal = MathUtils.Instance.Lerp(FloatingMoveMix, 0.5f, Config.AnimLerpAlpha);
		}
	}

	public void CloseToGround(float deltaSeconds)
	{
		if (!TagComp.HasAnyTag(Config.ForbidCloseToGroundTagList))
		{
			float floorDistance = GetFloorDistance();
			float num = Math.Min(WaterDist, floorDistance);
			if (num > 3f && num < Config.CloseToGroundHeight)
			{
				TempVector2.DeepCopy(MoveComp.GravityDirect);
				TempVector2.MultiplyEqual((double)num);
				TempVector2.AdditionEqual(ActorComp.ActorLocationProxy);
				TempVector.DeepCopy(ActorComp.ActorLocationProxy);
				MathUtils.Instance.VectorInterpTo(TempVector, TempVector2, (double)deltaSeconds, 3.0, TempVector3);
				TempVector3.Subtraction(TempVector, TempVector2);
				MoveDelta.AdditionEqual(TempVector2);
			}
		}
	}

	public void CheckGround()
	{
		float floorDistance = GetFloorDistance();
		IsNearGround = floorDistance < Config.AirCriticalHeight;
		NearGroundDist = (IsNearGround ? floorDistance : (-1f));
		if (IsNearGround)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.近地"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.近地"]);
				goto IL_00d7;
			}
		}
		if (!IsNearGround)
		{
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.近地"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.近地"]);
			}
		}
		goto IL_00d7;
		IL_00d7:
		IsOnWater = WaterDist < 3f;
		IsOnGround = floorDistance < 3f;
		if (IsOnGround)
		{
			if (HasGroundTag)
			{
				BaseTagComponent? tagComp3 = TagComp;
				if (tagComp3 != null && tagComp3.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
				{
					goto IL_018a;
				}
			}
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]);
			HasGroundTag = true;
			CharacterUnifiedStateComponent? stateComp = StateComp;
			if (stateComp == null || stateComp.PositionSubState != ECharPositionSubState.FloatingOnGround)
			{
				StateComp?.SetPositionSubState(ECharPositionSubState.FloatingOnGround);
			}
			goto IL_018a;
		}
		if (!IsOnWater)
		{
			if (HasAirTag)
			{
				BaseTagComponent? tagComp4 = TagComp;
				if (tagComp4 != null && tagComp4.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
				{
					goto IL_02af;
				}
			}
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]);
			HasAirTag = true;
			CharacterUnifiedStateComponent? stateComp2 = StateComp;
			if (stateComp2 == null || stateComp2.PositionSubState != ECharPositionSubState.FloatingOnAir)
			{
				StateComp?.SetPositionSubState(ECharPositionSubState.FloatingOnAir);
			}
		}
		goto IL_02af;
		IL_02af:
		if (HasGroundTag)
		{
			BaseTagComponent? tagComp5 = TagComp;
			if (tagComp5 != null && tagComp5.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]);
				HasGroundTag = false;
				CharacterUnifiedStateComponent? stateComp3 = StateComp;
				if (stateComp3 != null && stateComp3.PositionSubState == ECharPositionSubState.FloatingOnGround)
				{
					StateComp?.SetPositionSubState(ECharPositionSubState.None);
				}
			}
		}
		goto IL_0331;
		IL_0331:
		if (floorDistance >= Config.CloseToGroundHeight)
		{
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.悬浮贴地中"]))
			{
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.悬浮贴地中"]);
			}
		}
		else if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.悬浮贴地中"]))
		{
			TagComp.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.悬浮贴地中"]);
		}
		return;
		IL_018a:
		if (HasAirTag)
		{
			BaseTagComponent? tagComp6 = TagComp;
			if (tagComp6 != null && tagComp6.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]);
				HasAirTag = false;
				CharacterUnifiedStateComponent? stateComp4 = StateComp;
				if (stateComp4 != null && stateComp4.PositionSubState == ECharPositionSubState.FloatingOnAir)
				{
					StateComp?.SetPositionSubState(ECharPositionSubState.None);
				}
			}
		}
		goto IL_0331;
	}

	public void ReleaseGroundTag()
	{
		if (IsNearGround)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.近地"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.近地"]);
			}
		}
		IsNearGround = false;
		if (HasAirTag)
		{
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]);
			}
		}
		HasAirTag = false;
		if (HasGroundTag)
		{
			BaseTagComponent? tagComp3 = TagComp;
			if (tagComp3 != null && tagComp3.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]);
			}
		}
		HasGroundTag = false;
	}

	public bool GetTargetDirectionProjection(Vector outVector)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (CameraModel.Instance.MainModel.HasLockTarget())
		{
			CameraModel.Instance.MainModel.GetLockTargetLocation(TempVector);
			TempVector.SubtractionEqual(ActorComp.ActorLocationProxy);
			TempVector.Normalize(9.99999993922529E-09);
		}
		else
		{
			FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
			FVectorDouble val = cameraRotation.VectorDouble();
			TempVector.DeepCopy(ref val);
		}
		Vector gravityDirect = MoveComp.GravityDirect;
		Vector.VectorPlaneProject(TempVector, gravityDirect, outVector);
		return outVector.Normalize(9.99999993922529E-09);
	}

	public void RotatorFloatingDirection(float deltaSeconds, Vector cameraDirection)
	{
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (!cameraDirection.IsNearlyZero(9.999999747378752E-05))
		{
			Vector actorUpProxy = ActorComp.ActorUpProxy;
			float turnSpeedDeg = Config.TurnSpeedDeg;
			Vector.VectorPlaneProject(ActorComp.ActorForwardProxy, MoveComp.GravityDirect, TempVector);
			if (!TempVector.IsNearlyZero(9.999999747378752E-05))
			{
				TempVector.Normalize(9.99999993922529E-09);
				double value = MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)TempVector, (IVector)(object)cameraDirection, (IVector)(object)actorUpProxy);
				float num = turnSpeedDeg * deltaSeconds * 2f;
				double num2 = MathUtils.Instance.Clamp(Math.Abs(value) / 180.0, 0.0, 1.0);
				double num3 = MathUtils.Instance.LerpCubic(0.0, 1.2000000476837158, 1.0, 0.800000011920929, num2);
				double num4 = MathUtils.Instance.RangeClamp(num3, 0.0, 1.0, 0.10000000149011612, 1.0);
				double num5 = Math.Min(Math.Abs(value), (double)num * num4);
				double num6 = (double)Math.Sign(value) * num5;
				TempVector.RotateAngleAxis(num6, actorUpProxy, TempVector);
				MathUtils.Instance.LookRotationForwardFirst(TempVector, actorUpProxy, (object)TempRotator);
			}
			else
			{
				MathUtils.Instance.LookRotationForwardFirst(cameraDirection, actorUpProxy, (object)TempRotator);
			}
			ActorComp.SetActorRotation(TempRotator.ToUeRotator(), "RailSlide.TangentRotator", sweep: false);
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
		}
	}

	public bool DetectFloor()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		DetectWaterDist();
		ActorComp.RefreshCurrentFloor();
		CurrentFloor = MoveComp.CharacterMovement.CurrentFloor;
		RefreshMovementBase();
		if ((UnrealScriptStructProxy)(object)CurrentFloor == (UnrealScriptStructProxy)null)
		{
			return DetectHeightNonFloor();
		}
		AActor val = CurrentFloor.HitResult.Actor.Get();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return DetectHeightNonFloor();
		}
		if (!CurrentFloor.bWalkableFloor || CurrentFloor.FloorDist >= 3f)
		{
			return DetectHeightNonFloor();
		}
		return true;
	}

	private void DetectWaterDist()
	{
		if (InBattleBubble)
		{
			WaterDist = 1E+09f;
			return;
		}
		float heightDetect = Math.Max(550f, Config.CloseToGroundHeight);
		float heightAboveWater = MoveComp.GetHeightAboveWater(heightDetect);
		WaterDist = heightAboveWater;
	}

	private bool DetectHeightNonFloor()
	{
		float heightDetect = Math.Max(Config.AirCriticalHeight, Config.CloseToGroundHeight);
		float heightAboveGround = MoveComp.GetHeightAboveGround(heightDetect);
		HitFloorNonFloor = heightAboveGround < Config.AirCriticalHeight;
		HitFloorDist = heightAboveGround;
		return HitFloorNonFloor;
	}

	public float GetFloorDistance()
	{
		FFindFloorResult? currentFloor = CurrentFloor;
		if (currentFloor != null && currentFloor.bWalkableFloor)
		{
			return CurrentFloor.FloorDist;
		}
		if (!HitFloorNonFloor)
		{
			return 1E+09f;
		}
		return HitFloorDist;
	}

	public UKuroHitResult? DetectCeiling()
	{
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = 1f;
		TempVector.DeepCopy(ActorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempVector, ActorComp.ScaledHalfHeight);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TempVector);
		TempVector2.DeepCopy(TempVector);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TempVector2, 1.0);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TempVector2);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "Floating", "Floating"))
		{
			return null;
		}
		return ((UTraceBaseElement)actorTrace).HitResult;
	}

	private void RefreshMovementBase()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FFindFloorResult? currentFloor = CurrentFloor;
		UPrimitiveComponent val = ((currentFloor != null) ? currentFloor.HitResult.Component.Get() : null);
		if (CurrentBase != val)
		{
			CurrentBase = val;
			UKuroStaticLibrary.SetBaseAndSaveBaseLocation(((ACharacter)ActorComp.Actor).CharacterMovement, CurrentBase);
		}
	}

	private void RefreshMoveState()
	{
		if (MoveComp.CanResponseInput())
		{
			if (QueryInputAction(AkiClient.Game.Aki.Character.Input.Enum.EInputAction.跳跃))
			{
				EnterRiseState();
				HasFloatingMoveInput = true;
			}
			else if (FloatingMoveType == EFloatingMovementType.None && MoveComp.HasMoveInput)
			{
				EnterFloatingState();
			}
		}
	}

	private void TriggerFloatingMoveEvent()
	{
		if (HadFloatingMoveInput != HasFloatingMoveInput)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnFloatingMoveInputChanged, HadFloatingMoveInput, HasFloatingMoveInput);
			HadFloatingMoveInput = HasFloatingMoveInput;
		}
	}

	public void ExitHitState()
	{
		if (QueryInputAction(AkiClient.Game.Aki.Character.Input.Enum.EInputAction.跳跃))
		{
			_ = Debug;
			EnterRiseState();
		}
		else if (Info.Instance.IsInTouch() && QueryInputAction(AkiClient.Game.Aki.Character.Input.Enum.EInputAction.下降))
		{
			_ = Debug;
			EnterDropState();
		}
		else if (Array.IndexOf(BeHitMoveStateList, StateComp.MoveState) >= 0)
		{
			_ = Debug;
			EnterFloatingState();
		}
	}

	public void ExternalEnterFloatingState()
	{
		_ = Debug;
		EnterFloatingState(forceEnter: true);
	}

	public void ClearCacheInputDirect()
	{
		TempInputDirection.Reset();
	}

	private void OnBattleBubbleTagChanged(int tagId, bool tagExists)
	{
		InBattleBubble = tagExists;
	}

	private void AddFloatingStateListener()
	{
		FloatingEnableListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮"], (int _, bool tagExists) =>
		{
			if (tagExists)
			{
				EnableFloating();
			}
			else
			{
				DisableFloating();
			}
		});
		FloatingMoveModeListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.锁敌移动"], (int _, bool tagExists) =>
		{
			InLockTargetState = tagExists;
		});
		FloatingSprintListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.快速移动"], (int _, bool tagExists) =>
		{
			IsSprintMove = tagExists;
		});
		int value = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.处于区域内部"];
		BattleBubbleListener = TagComp?.ListenForTagAddOrRemove(value, OnBattleBubbleTagChanged);
	}

	private void RegisterFloatingConfig()
	{
		CharacterConfigComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterConfigComponent>();
		if (component == null)
		{
			Log.Instance.Warn((ELogModule)85, (ELogAuthor)58, "[悬浮模式]缺少 CharacterConfigComponent，跳过配置注册", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string customMovementDataTablePath = CharacterConfigComponent.GetCustomMovementDataTablePath(MoveComp, (EKuroCustomMovementMode)15);
		if (!string.IsNullOrEmpty(customMovementDataTablePath))
		{
			if (FloatingConfigHolder == null)
			{
				FloatingConfigHolder = UE.NewObject<UKuroCustomMovementFloating>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			}
			FloatingConfigLoaded = false;
			component.RegisterConfig(FloatingConfigHolder.FloatingConfigHelper, (UObject?)(object)FloatingConfigHolder, customMovementDataTablePath, null, OnFloatingConfigLoaded);
		}
	}

	private void OnFloatingConfigLoaded(bool success)
	{
		if (FloatingConfigHolder == null)
		{
			return;
		}
		FloatingConfigLoaded = true;
		if (!success)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "[悬浮模式]配置表注册失败，使用默认参数", default(ReadOnlySpan<(string, object)>));
		}
		else if (InFloatingState && UsingDefaultConfig)
		{
			Log.Instance.Info((ELogModule)85, (ELogAuthor)58, "[悬浮模式]配置表加载完成，悬浮中补刷新配置", default(ReadOnlySpan<(string, object)>));
			ApplyFloatingConfig();
			EFloatingMovementType? eFloatingMovementType = StateMachine?.CurrentState;
			if (eFloatingMovementType.HasValue)
			{
				StateMachine.Switch(eFloatingMovementType.Value);
			}
		}
	}

	private void InitConfig(Action callback)
	{
		UsingDefaultConfig = false;
		if (!FloatingConfigLoaded && FloatingConfigHolder != null)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterConfigComponent>()?.LoadPendingConfigTableSync(FloatingConfigHolder.FloatingConfigHelper);
		}
		ApplyFloatingConfig();
		callback();
	}

	private void ApplyFloatingConfig()
	{
		if (Config == null)
		{
			Config = new FloatingMovementConfig();
		}
		UKuroCustomMovementFloating? floatingConfigHolder = FloatingConfigHolder;
		BP_FloatingMovementConfig_C bP_FloatingMovementConfig_C = ((floatingConfigHolder != null) ? floatingConfigHolder.FloatingMovementConfig : null) as BP_FloatingMovementConfig_C;
		UsingDefaultConfig = bP_FloatingMovementConfig_C == null || !((UnrealObject)bP_FloatingMovementConfig_C).IsValid();
		if (!UsingDefaultConfig)
		{
			Config.Init(bP_FloatingMovementConfig_C);
		}
		else if (FloatingConfigLoaded)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "[悬浮模式]DataBag 未提供悬浮配置 DA，使用默认参数", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Warn((ELogModule)85, (ELogAuthor)58, "[悬浮模式]配置表尚未加载完成，暂用默认参数", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void InitFloatingStateMachine()
	{
		StateMachine = new StateMachine<CharacterFloatingComponent, EFloatingMovementType>(this, (Action<EFloatingMovementType, EFloatingMovementType>)null);
		StateMachine.AddState<DefaultState>(EFloatingMovementType.None, (IEntityArgs)null);
		StateMachine.AddState<FloatingState>(EFloatingMovementType.Floating, (IEntityArgs)null);
		StateMachine.AddState<RiseState>(EFloatingMovementType.Rise, (IEntityArgs)null);
		StateMachine.AddState<DropState>(EFloatingMovementType.Drop, (IEntityArgs)null);
		StateMachine.AddState<WalkState>(EFloatingMovementType.Walk, (IEntityArgs)null);
		StateMachine.Start(EFloatingMovementType.None);
	}

	public string GetStateName(EFloatingMovementType state)
	{
		return state switch
		{
			EFloatingMovementType.None => "None", 
			EFloatingMovementType.Floating => "Floating", 
			EFloatingMovementType.Rise => "Rise", 
			EFloatingMovementType.Drop => "Drop", 
			EFloatingMovementType.Walk => "Walk", 
			_ => "请补充悬浮状态名称", 
		};
	}

	public static void CreateStaticDefaultValue()
	{
		Debug = false;
	}

	public static void ResetStaticDefaultValue()
	{
		Debug = false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterFloatingComponent characterFloatingComponent = (CharacterFloatingComponent)(object)componentTemplate;
		InFloatingState = characterFloatingComponent.InFloatingState;
		InLockTargetState = characterFloatingComponent.InLockTargetState;
		SpeedInternal = characterFloatingComponent.SpeedInternal;
		IsSprintMove = characterFloatingComponent.IsSprintMove;
		FloatingMoveMixInternal = characterFloatingComponent.FloatingMoveMixInternal;
		FloatingMoveType = characterFloatingComponent.FloatingMoveType;
		HadFloatingMoveInput = characterFloatingComponent.HadFloatingMoveInput;
		HasFloatingMoveInput = characterFloatingComponent.HasFloatingMoveInput;
		IsOnWater = characterFloatingComponent.IsOnWater;
		WaterDist = characterFloatingComponent.WaterDist;
		InBattleBubble = characterFloatingComponent.InBattleBubble;
		if ((UnrealScriptStructProxy)(object)characterFloatingComponent.CurrentFloor == (UnrealScriptStructProxy)null)
		{
			CurrentFloor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentFloor), "CurrentFloor"))
		{
			return false;
		}
		if (characterFloatingComponent.CurrentBase == null)
		{
			CurrentBase = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentBase), "CurrentBase"))
		{
			return false;
		}
		HitFloorNonFloor = characterFloatingComponent.HitFloorNonFloor;
		HitFloorDist = characterFloatingComponent.HitFloorDist;
		IsNearGround = characterFloatingComponent.IsNearGround;
		NearGroundDist = characterFloatingComponent.NearGroundDist;
		IsOnGround = characterFloatingComponent.IsOnGround;
		HasGroundTag = characterFloatingComponent.HasGroundTag;
		HasAirTag = characterFloatingComponent.HasAirTag;
		WasNearGround = characterFloatingComponent.WasNearGround;
		WasNearGroundDist = characterFloatingComponent.WasNearGroundDist;
		WasOnGround = characterFloatingComponent.WasOnGround;
		if (characterFloatingComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (characterFloatingComponent.FloatingConfigHolder == null)
		{
			FloatingConfigHolder = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingConfigHolder), "FloatingConfigHolder"))
		{
			return false;
		}
		FloatingConfigLoaded = characterFloatingComponent.FloatingConfigLoaded;
		UsingDefaultConfig = characterFloatingComponent.UsingDefaultConfig;
		if (characterFloatingComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterFloatingComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterFloatingComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterFloatingComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterFloatingComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (characterFloatingComponent.TimeScaleComp == null)
		{
			TimeScaleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComp), "TimeScaleComp"))
		{
			return false;
		}
		if (characterFloatingComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (characterFloatingComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (characterFloatingComponent.StateMachine == null)
		{
			StateMachine = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateMachine), "StateMachine"))
		{
			return false;
		}
		ComponentDisableHandle = characterFloatingComponent.ComponentDisableHandle;
		if (characterFloatingComponent.MoveDelta != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveDelta), "MoveDelta"))
		{
			return false;
		}
		if (characterFloatingComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterFloatingComponent.TempVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterFloatingComponent.TempVector3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector3), "TempVector3"))
		{
			return false;
		}
		if (characterFloatingComponent.TempInputDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempInputDirection), "TempInputDirection"))
		{
			return false;
		}
		if (characterFloatingComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		if (characterFloatingComponent.FloatingEnableListener == null)
		{
			FloatingEnableListener = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingEnableListener), "FloatingEnableListener"))
		{
			return false;
		}
		if (characterFloatingComponent.FloatingMoveModeListener == null)
		{
			FloatingMoveModeListener = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingMoveModeListener), "FloatingMoveModeListener"))
		{
			return false;
		}
		if (characterFloatingComponent.FloatingSprintListener == null)
		{
			FloatingSprintListener = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingSprintListener), "FloatingSprintListener"))
		{
			return false;
		}
		if (characterFloatingComponent.BattleBubbleListener == null)
		{
			BattleBubbleListener = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BattleBubbleListener), "BattleBubbleListener"))
		{
			return false;
		}
		return true;
	}
}
