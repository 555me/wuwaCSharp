using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class CharacterUnifiedStateComponent : BaseUnifiedStateComponent
{
	[StaticVariableRuleIgnore]
	public static readonly int[] outGameRoleTags;

	[StaticVariableRuleIgnore]
	private static HashSet<ECharMoveState> notInheritMoveStateSet;

	private CharacterAbilityComponent? AbilityComponent;

	private CharacterGameplayCueComponent? CueComponent;

	private RoleGaitComponent? RoleGaitComponent;

	private CharacterFloatingComponent? FloatingComponent;

	private CharacterMoveComponent? MoveComponent;

	private bool LockWalkRunState;

	protected EAimViewState CurrentAimType = EAimViewState.EAimViewState_MAX;

	protected ECharPositionSubState PositionSubStateInternal;

	protected int InFightCueHandle;

	private readonly HashSet<int> AggroSet = new HashSet<int>();

	[StaticVariableRuleIgnore]
	private static readonly Stat RefreshFightStateStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat FightBuffStat;

	protected static int[] PositionTagList;

	protected static int[] MoveTagList;

	protected static int[] SubStateTagList;

	protected static int[] DirectionTagList;

	protected static int[] PositionSubStateTagList;

	protected static Dictionary<ECharMoveState, int> MoveEnumToTag;

	protected static Dictionary<int, ECharMoveState> MoveEnumToTagInverse;

	protected static Dictionary<ECharPositionState, int> PositionEnumToTag;

	protected static Dictionary<int, ECharPositionState> PositionEnumToTagInverse;

	protected static Dictionary<ECharDirectionState, int> DirectionEnumToTag;

	protected static Dictionary<int, ECharDirectionState> DirectionEnumToTagInverse;

	protected static Dictionary<ECharPositionSubState, int> PositionSubStateEnumToTag;

	private bool IsWalkModeInternal;

	private static bool NeedLoad;

	protected new CharacterActorComponent? ActorComponent => base.ActorComponent as CharacterActorComponent;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterAbilityComponent)
	};

	protected override ECharPositionState CachedPositionState { get; set; }

	public override ECharPositionState PositionState => CachedPositionState;

	protected override ECharMoveState CachedMoveState { get; set; } = ECharMoveState.Stand;

	public override ECharMoveState MoveState => CachedMoveState;

	protected override ECharDirectionState CachedDirectionState { get; set; } = ECharDirectionState.FaceDirection;

	public override ECharDirectionState DirectionState => CachedDirectionState;

	public ECharPositionSubState PositionSubState => PositionSubStateInternal;

	public bool WalkModeLocked => !RoleGaitComponent.EnableRoleGaitState(ERoleGaitEnableType.Run);

	public bool IsWalkBaseMode => IsWalkModeInternal;

	public bool IsWalkMode
	{
		get
		{
			if (!WalkModeLocked)
			{
				return IsWalkModeInternal;
			}
			return true;
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	static CharacterUnifiedStateComponent()
	{
		outGameRoleTags = new int[2]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不被取对象"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不被子弹命中"]
		};
		notInheritMoveStateSet = new HashSet<ECharMoveState>
		{
			ECharMoveState.Flying,
			ECharMoveState.Roll,
			ECharMoveState.WalkOnAir,
			ECharMoveState.Glide,
			ECharMoveState.MechHover,
			ECharMoveState.MechHoverMoving,
			ECharMoveState.MechHoverMoveStop,
			ECharMoveState.MechJetFlight
		};
		RefreshFightStateStat = Stat.Create("OnAggroChanged.RefreshFightState", "", "");
		FightBuffStat = Stat.Create("OnAggroChanged.FightBuff", "", "");
		NeedLoad = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnInit()
	{
		Load();
		return true;
	}

	protected override bool OnStart()
	{
		base.ActorComponent = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CueComponent = ((EntityComponent)this).Entity.GetComponent<CharacterGameplayCueComponent>();
		AbilityComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterAbilityComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		MoveComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		RoleGaitComponent = ((EntityComponent)this).Entity.GetComponent<RoleGaitComponent>();
		FloatingComponent = ((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>();
		IsInGameInternal = false;
		InitCharState();
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, StateInheritHandle);
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
		EventSystem.Instance.AddWithTarget<ECharDirectionState, ECharDirectionState>(((EntityComponent)this).Entity, EEventName.CharOnDirectionStateChanged, OnDirectionStateChange);
		EventSystem.Instance.AddWithTarget<bool, AiController>(((EntityComponent)this).Entity, EEventName.AiHateAddOrRemove, OnAggroChanged);
		EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.AiInFight, OnInFight);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		return true;
	}

	protected override bool OnEnd()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, StateInheritHandle);
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
		EventSystem.Instance.RemoveWithTarget<ECharDirectionState, ECharDirectionState>(((EntityComponent)this).Entity, EEventName.CharOnDirectionStateChanged, OnDirectionStateChange);
		EventSystem.Instance.RemoveWithTarget<bool, AiController>(((EntityComponent)this).Entity, EEventName.AiHateAddOrRemove, OnAggroChanged);
		EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.AiInFight, OnInFight);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null && (int)component.GetEntityType() == 0)
		{
			FormationDataController.Instance.MarkAggroDirty();
		}
		return true;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		PreprocessChangeRole(inGame: true);
	}

	protected override void OnDisable(string reason)
	{
		base.OnDisable(reason);
		PreprocessChangeRole(inGame: false);
	}

	private void StateInheritHandle(Entity oldEntity, bool notInheritMoveAndAnim)
	{
		FormationDataController.Instance.MarkAggroDirty();
		CharacterUnifiedStateComponent characterUnifiedStateComponent = oldEntity.CheckGetComponent<CharacterUnifiedStateComponent>();
		IsWalkModeInternal = characterUnifiedStateComponent.IsWalkModeInternal;
		if (notInheritMoveAndAnim)
		{
			if (!notInheritMoveStateSet.Contains(characterUnifiedStateComponent.MoveState) && CharacterUnifiedStateTypes.LegalMoveStates[PositionState].Contains(characterUnifiedStateComponent.MoveState))
			{
				SetMoveState(characterUnifiedStateComponent.MoveState);
			}
		}
		else if (RoleGaitComponent != null)
		{
			switch (characterUnifiedStateComponent.MoveState)
			{
			case ECharMoveState.Walk:
			{
				SetPositionState(characterUnifiedStateComponent.PositionState);
				if (RoleGaitComponent.EnableRoleGaitState(ERoleGaitEnableType.Walk))
				{
					SetMoveState(characterUnifiedStateComponent.MoveState);
					break;
				}
				ECharMoveState? eCharMoveState = RoleGaitComponent.FindEnableCharMoveState();
				if (eCharMoveState.HasValue)
				{
					SetMoveState(eCharMoveState.Value);
				}
				break;
			}
			case ECharMoveState.Run:
			{
				SetPositionState(characterUnifiedStateComponent.PositionState);
				if (RoleGaitComponent.EnableRoleGaitState(ERoleGaitEnableType.Run))
				{
					SetMoveState(characterUnifiedStateComponent.MoveState);
					break;
				}
				ECharMoveState? eCharMoveState2 = RoleGaitComponent.FindEnableCharMoveState();
				if (eCharMoveState2.HasValue)
				{
					SetMoveState(eCharMoveState2.Value);
				}
				break;
			}
			case ECharMoveState.Sprint:
			{
				SetPositionState(characterUnifiedStateComponent.PositionState);
				if (RoleGaitComponent.EnableRoleGaitState(ERoleGaitEnableType.Sprint))
				{
					SetMoveState(characterUnifiedStateComponent.MoveState);
					break;
				}
				ECharMoveState? eCharMoveState3 = RoleGaitComponent.FindEnableCharMoveState();
				if (eCharMoveState3.HasValue)
				{
					SetMoveState(eCharMoveState3.Value);
				}
				break;
			}
			default:
				if (characterUnifiedStateComponent.PositionState != ECharPositionState.Ride && characterUnifiedStateComponent.PositionState != ECharPositionState.Floating)
				{
					SetPositionState(characterUnifiedStateComponent.PositionState);
					SetMoveState(characterUnifiedStateComponent.MoveState);
				}
				break;
			case ECharMoveState.Captured:
			case ECharMoveState.Flying:
			case ECharMoveState.Roll:
			case ECharMoveState.MechHover:
			case ECharMoveState.MechJetFlight:
			case ECharMoveState.MechHoverMoving:
			case ECharMoveState.MechHoverMoveStop:
				break;
			}
		}
		ECharDirectionState directionState = characterUnifiedStateComponent.DirectionState;
		if (directionState != ECharDirectionState.AimDirection)
		{
			SetDirectionState(directionState);
		}
		else
		{
			SetDirectionState(ECharDirectionState.FaceDirection);
		}
		if (characterUnifiedStateComponent.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]))
		{
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持.长按"]);
		}
	}

	private void OnCharacterMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		switch ((int)newMovementMode)
		{
		case 0:
			SetPositionState(ECharPositionState.Ground);
			SetMoveState(ECharMoveState.Other);
			break;
		case 1:
		case 2:
			SetPositionState(ECharPositionState.Ground);
			break;
		case 3:
			SetPositionState(ECharPositionState.Air);
			if (MoveState != ECharMoveState.KnockUp && MoveState != ECharMoveState.Captured)
			{
				SetMoveState(ECharMoveState.Other);
			}
			break;
		case 5:
			SetPositionState(ECharPositionState.Air);
			if (MoveState != ECharMoveState.Captured)
			{
				SetMoveState(ECharMoveState.Flying);
			}
			break;
		case 7:
			SetPositionState(ECharPositionState.Air);
			SetMoveState(ECharMoveState.WalkOnAir);
			break;
		case 6:
			switch (newCustomMode)
			{
			case 0:
				SetPositionState(ECharPositionState.Climb);
				if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]))
				{
					SwitchFastClimb(fastClimb: true);
				}
				break;
			case 1:
				SetPositionState(ECharPositionState.Water);
				SetMoveState(ECharMoveState.Other);
				break;
			case 18:
				SetPositionState(ECharPositionState.Water);
				SetMoveState(ECharMoveState.Diving);
				break;
			case 2:
				SetPositionState(ECharPositionState.Air);
				SetMoveState(ECharMoveState.Glide);
				break;
			case 4:
				SetPositionState(ECharPositionState.Air);
				break;
			case 5:
				SetPositionState(ECharPositionState.Ground);
				break;
			case 6:
				SetPositionState(ECharPositionState.Air);
				break;
			case 7:
				SetPositionState(ECharPositionState.Air);
				SetMoveState(ECharMoveState.Soar);
				break;
			case 8:
				SetPositionState(ECharPositionState.Ski);
				break;
			case 9:
				SetPositionState(ECharPositionState.Air);
				SetMoveState(ECharMoveState.Roll);
				break;
			case 10:
				SetPositionState(ECharPositionState.Air);
				SetMoveState(ECharMoveState.Kite);
				break;
			case 11:
				SetPositionState(ECharPositionState.Ride);
				break;
			case 12:
				SetPositionState(ECharPositionState.RailSlide);
				break;
			case 13:
				SetPositionState(ECharPositionState.Climb);
				break;
			case 15:
				SetPositionState(ECharPositionState.Floating);
				SetMoveState(ECharMoveState.Floating);
				break;
			case 19:
				SetPositionState(ECharPositionState.FlowerAllTerrain);
				SetMoveState(ECharMoveState.FlowerFlying);
				break;
			case 16:
				SetPositionState(ECharPositionState.MechAllTerrain);
				SetMoveState(ECharMoveState.MechHover);
				break;
			case 17:
				SetPositionState(ECharPositionState.MechAllTerrain);
				SetMoveState(ECharMoveState.MechJetFlight);
				break;
			case 20:
				SetPositionState(ECharPositionState.BudClimbing);
				SetMoveState(ECharMoveState.BudClimbing);
				break;
			default:
				SetPositionState(ECharPositionState.Air);
				break;
			}
			break;
		case 4:
			break;
		}
	}

	public override void SetPositionState(ECharPositionState newPositionState)
	{
		ECharPositionState positionState = PositionState;
		if (!ActorComponent.IsMoveAutonomousProxy)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("old", positionState.ToString());
			buffer[1] = ("new", newPositionState.ToString());
			instance.Warn(CombatLog.EDebugModule.UnifiedState, entity, "非主控端尝试修改位置状态", buffer);
		}
		else if (SetPositionStateInternal(newPositionState))
		{
			OnPositionStateChange(positionState, newPositionState);
		}
	}

	public void SetPositionStateHandle(ECharPositionState newPositionState)
	{
		if (!ActorComponent.IsMoveAutonomousProxy)
		{
			SetPositionStateInternal(newPositionState);
		}
	}

	private bool SetPositionStateInternal(ECharPositionState newPositionState)
	{
		ECharPositionState positionState = PositionState;
		if (positionState == newPositionState)
		{
			return false;
		}
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态"]);
		TagComponent.AddTag(PositionEnumToTag[newPositionState]);
		SetPositionSubState(ECharPositionSubState.None, forceAddTag: true);
		CachedPositionState = newPositionState;
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("old", positionState.ToString());
		buffer[1] = ("new", newPositionState.ToString());
		instance.Info(CombatLog.EDebugModule.UnifiedState, entity, "设置位置状态", buffer);
		if (((EntityComponent)this).Entity != null)
		{
			UKuroJsModelFunctionLibrary.SetCharacterUnifiedStateComponentPositionState(((ObjectBase)((EntityComponent)this).Entity).Id, (byte)newPositionState);
		}
		return true;
	}

	protected override void OnLand()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.落地"]);
		AbilityComponent.SendGameplayEventToActor(gameplayTagById.Value);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnLand);
		if (MoveState == ECharMoveState.KnockUp)
		{
			SetMoveState(ECharMoveState.StandUp);
		}
		else if (!TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击"]))
		{
			SetMoveState(ECharMoveState.Other);
		}
	}

	protected override void OnPositionStateChange(ECharPositionState oldState, ECharPositionState newState)
	{
		if (newState == ECharPositionState.Ground)
		{
			OnLand();
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, oldState, newState);
	}

	public override void SetMoveState(ECharMoveState newMoveState)
	{
		RoleAudioController.Instance.OnMoveStateChange(newMoveState, ((EntityComponent)this).Entity);
		if (!ActorComponent.IsMoveAutonomousProxy)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("old", MoveState.ToString());
			buffer[1] = ("new", newMoveState.ToString());
			instance.Warn(CombatLog.EDebugModule.UnifiedState, entity, "非主控端尝试修改移动状态", buffer);
		}
		else
		{
			SetMoveStateInternal(newMoveState);
		}
	}

	public void SetMoveStateHandle(ECharMoveState newMoveState)
	{
		if (!ActorComponent.IsMoveAutonomousProxy)
		{
			SetMoveStateInternal(newMoveState);
		}
	}

	private bool SetMoveStateInternal(ECharMoveState newMoveState)
	{
		ECharMoveState moveState = MoveState;
		if (moveState == newMoveState)
		{
			return false;
		}
		if (ActorComponent.IsRoleAndCtrlByMe && !CharacterUnifiedStateTypes.LegalMoveStates[PositionState].Contains(newMoveState))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComponent = ActorComponent;
			object item;
			if (actorComponent == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComponent.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[1] = ("PositionState", PositionState);
			buffer[2] = ("MoveState", newMoveState);
			instance.Error((ELogModule)85, (ELogAuthor)6, "Error Move State", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		CombatLog instance2 = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("position", PositionState.ToString());
		buffer2[1] = ("state", newMoveState.ToString());
		instance2.Info(CombatLog.EDebugModule.UnifiedState, entity, "修改移动状态", buffer2);
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态"]);
		TagComponent.AddTag(MoveEnumToTag[newMoveState]);
		CachedMoveState = newMoveState;
		if (((EntityComponent)this).Entity != null)
		{
			UKuroJsModelFunctionLibrary.SetCharacterUnifiedStateComponentMoveState(((ObjectBase)((EntityComponent)this).Entity).Id, (byte)newMoveState);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, moveState, newMoveState);
		return true;
	}

	private void OnDirectionStateChange(ECharDirectionState oldDirectionState, ECharDirectionState newDirectionState)
	{
		if (oldDirectionState == ECharDirectionState.AimDirection)
		{
			TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.瞄准键进入"]);
			TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.长按攻击进入"]);
		}
	}

	public void EnterAimStatus(EAimViewState aimViewState)
	{
		CurrentAimType = aimViewState;
		ActorComponent.UseControllerRotation = true;
		SetDirectionState(ECharDirectionState.AimDirection);
		((EntityComponent)this).Entity.GetComponent<CharacterLevelShootComponent>()?.OnEnterAimShoot();
	}

	public void ExitAimStatus()
	{
		ActorComponent.UseControllerRotation = false;
		if (DirectionState == ECharDirectionState.AimDirection)
		{
			CharacterLockOnComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterLockOnComponent>();
			if (component == null || !component.TryRestoreLookAt())
			{
				SetDirectionState(ECharDirectionState.FaceDirection);
			}
		}
		((EntityComponent)this).Entity.GetComponent<CharacterLevelShootComponent>()?.OnExitAimShoot();
	}

	public void SetDirectionStateHandle(ECharDirectionState newDirectionState)
	{
		SetDirectionStateInternal(newDirectionState);
	}

	protected override void ClearDirectionTag(ECharDirectionState oldDirectionState)
	{
		if (oldDirectionState == ECharDirectionState.AimDirection)
		{
			ExitAimState();
		}
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态"]);
	}

	protected override void AddDirectionTag(ECharDirectionState charDirectionState)
	{
		if (charDirectionState == ECharDirectionState.AimDirection)
		{
			EnterAimState();
		}
		TagComponent.AddTag(DirectionEnumToTag[charDirectionState]);
	}

	protected void EnterAimState()
	{
		TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走.瞄准"]);
		switch (CurrentAimType)
		{
		case EAimViewState.瞄准154身高:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.154身高"]);
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身右转融合"]);
			break;
		case EAimViewState.瞄准180身高:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.180身高"]);
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身右转融合"]);
			break;
		case EAimViewState.寂寞小姐身高:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.寂寞小姐瞄准镜头"]);
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身右转融合"]);
			break;
		case EAimViewState.露帕瞄准:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.露帕瞄准"]);
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身右转融合"]);
			break;
		case EAimViewState.Rebecca瞄准:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头.Rebecca瞄准"]);
			break;
		default:
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身通用融合"]);
			break;
		}
	}

	protected void ExitAimState()
	{
		CurrentAimType = EAimViewState.EAimViewState_MAX;
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走.瞄准"]);
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身通用融合"]);
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身右转融合"]);
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["角色.Common.瞄准镜头"]);
	}

	public override void InitCharState()
	{
		Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "InitCharState2", new ReadOnlySpan<(string, object)>(("TagComp", (object)TagComponent)));
		TagComponent.AddTag(PositionEnumToTag[ECharPositionState.Ground]);
		TagComponent.AddTag(MoveEnumToTag[ECharMoveState.Stand]);
		TagComponent.AddTag(DirectionEnumToTag[ECharDirectionState.FaceDirection]);
		TagComponent.AddTag(PositionSubStateEnumToTag[ECharPositionSubState.None]);
	}

	public override void ResetCharState()
	{
		SetPositionSubState(ECharPositionSubState.None);
	}

	private void OnCharPositionSubStateChanged(ECharPositionSubState oldSubState, ECharPositionSubState newSubState)
	{
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnPositionSubStateChanged, oldSubState, newSubState);
	}

	private void UpdatePositionSubTag(ECharPositionSubState oldSubState, ECharPositionSubState newSubState)
	{
		ClearPositionSubTag(oldSubState);
		AddPositionSubTag(newSubState);
	}

	private void ClearPositionSubTag(ECharPositionSubState oldSubState)
	{
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态"]);
	}

	private void AddPositionSubTag(ECharPositionSubState charSubState)
	{
		TagComponent.AddTag(PositionSubStateEnumToTag[charSubState]);
	}

	public void SetPositionSubStateHandle(ECharPositionSubState newCharPositionSubState)
	{
		SetPositionSubStateInternal(newCharPositionSubState, forceAddTag: true);
	}

	public bool SetPositionSubStateInternal(ECharPositionSubState newCharPositionSubState, bool forceAddTag = false)
	{
		ECharPositionSubState positionSubState = PositionSubState;
		if (positionSubState == newCharPositionSubState)
		{
			if (forceAddTag)
			{
				UpdatePositionSubTag(positionSubState, newCharPositionSubState);
			}
			return false;
		}
		PositionSubStateInternal = newCharPositionSubState;
		UpdatePositionSubTag(positionSubState, newCharPositionSubState);
		return true;
	}

	public void SetPositionSubState(ECharPositionSubState newCharPositionSubState, bool forceAddTag = false)
	{
		if (ActorComponent.IsAutonomousProxy)
		{
			ECharPositionSubState positionSubState = PositionSubState;
			if (SetPositionSubStateInternal(newCharPositionSubState, forceAddTag))
			{
				OnCharPositionSubStateChanged(positionSubState, newCharPositionSubState);
			}
		}
	}

	private void EnterSprintRetain()
	{
		if (!TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持.长按"]))
		{
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持.长按"]);
		}
	}

	private void ExitSprintRetain()
	{
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持.长按"]);
	}

	public void SprintPress()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (RoleGaitComponent != null && RoleGaitComponent.EnableRoleGaitState(ERoleGaitEnableType.Sprint))
		{
			EnterSprintRetain();
			RoleAudioController instance = RoleAudioController.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			ECharMoveState moveState = MoveState;
			ECharPositionState positionState = PositionState;
			CharacterMoveComponent? moveComponent = MoveComponent;
			Nullable val;
			if (moveComponent == null)
			{
				val = null;
			}
			else
			{
				UCharacterMovementComponent? characterMovement = moveComponent.CharacterMovement;
				val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
			}
			Nullable val2 = val;
			int? movementMode = (val2.HasValue ? new int?(TEnumAsByte<EMovementMode>.op_Implicit(val2.GetValueOrDefault())) : ((int?)null));
			CharacterMoveComponent? moveComponent2 = MoveComponent;
			byte? b;
			if (moveComponent2 == null)
			{
				b = null;
			}
			else
			{
				UCharacterMovementComponent? characterMovement2 = moveComponent2.CharacterMovement;
				b = ((characterMovement2 != null) ? new byte?(characterMovement2.CustomMovementMode) : ((byte?)null));
			}
			instance.OnPlayAccelerateAudio(entity, moveState, positionState, movementMode, b);
		}
	}

	public void SprintRelease()
	{
		ExitSprintRetain();
	}

	public void WalkPress()
	{
		WalkPressInternal();
	}

	public void SwingPress()
	{
		SetMoveState(ECharMoveState.Swing);
	}

	public void SwingRelease()
	{
		SetMoveState(ECharMoveState.Other);
	}

	public void SwitchFastSwim(bool fastSwim)
	{
		CharacterMoveComponent? moveComponent = MoveComponent;
		byte? b;
		if (moveComponent == null)
		{
			b = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComponent.CharacterMovement;
			b = ((characterMovement != null) ? new byte?(characterMovement.CustomMovementMode) : ((byte?)null));
		}
		if (b == 1)
		{
			SetMoveState(fastSwim ? ECharMoveState.FastSwim : ECharMoveState.NormalSwim);
			if (fastSwim)
			{
				EnterSprintRetain();
			}
		}
	}

	public void SwitchFastClimb(bool fastClimb, bool noMatterEnterExit = false)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (fastClimb && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.快速攀爬禁止"])) || TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制快速攀爬"]);
		if (noMatterEnterExit || (MoveState != ECharMoveState.EnterClimb && MoveState != ECharMoveState.ExitClimb))
		{
			SetMoveState(flag ? ECharMoveState.FastClimb : ECharMoveState.NormalClimb);
		}
		if (flag)
		{
			EnterSprintRetain();
			RoleAudioController instance = RoleAudioController.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			ECharMoveState moveState = MoveState;
			ECharPositionState positionState = PositionState;
			CharacterMoveComponent? moveComponent = MoveComponent;
			Nullable val;
			if (moveComponent == null)
			{
				val = null;
			}
			else
			{
				UCharacterMovementComponent? characterMovement = moveComponent.CharacterMovement;
				val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
			}
			Nullable val2 = val;
			int? movementMode = (val2.HasValue ? new int?(TEnumAsByte<EMovementMode>.op_Implicit(val2.GetValueOrDefault())) : ((int?)null));
			CharacterMoveComponent? moveComponent2 = MoveComponent;
			byte? b;
			if (moveComponent2 == null)
			{
				b = null;
			}
			else
			{
				UCharacterMovementComponent? characterMovement2 = moveComponent2.CharacterMovement;
				b = ((characterMovement2 != null) ? new byte?(characterMovement2.CustomMovementMode) : ((byte?)null));
			}
			instance.OnPlayAccelerateAudio(entity, moveState, positionState, movementMode, b);
		}
	}

	public void ExitHitState(string reason = "")
	{
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击"]) && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]))
		{
			if (FloatingComponent != null && FloatingComponent.IsFloating)
			{
				FloatingComponent.ExitHitState();
			}
			else
			{
				SetMoveState(ECharMoveState.Other);
			}
		}
		((EntityComponent)this).Entity.GetComponent<CharacterHitComponent>().DeActiveStiff(reason);
		if (GameModeModel.Instance.IsMulti)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterMovementSyncComponent>().CollectSampleAndSend();
		}
		if (ActorComponent.IsMoveAutonomousProxy)
		{
			BaseHitComponent.HitEndRequest(((EntityComponent)this).Entity);
		}
		CharacterFightStateComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterFightStateComponent>();
		if (component != null && (component.CurrentState == ECharacterFightState.BeHit || component.CurrentState == ECharacterFightState.CounterattackBeHit || component.CurrentState == ECharacterFightState.BeBrokeWeakness))
		{
			((EntityComponent)this).Entity.GetComponent<CharacterFightStateComponent>().ResetState();
			ActorComponent.ResetMoveControlled("退出受击");
		}
	}

	private void WalkPressInternal()
	{
		if (MoveComponent != null && MoveComponent.CanWalkPress() && MarkWalkOrRun(!IsWalkModeInternal))
		{
			SetWalkOrRunInternal(IsWalkMode);
		}
	}

	public bool CustomSetWalkOrRun(bool isWalk)
	{
		bool flag = false;
		if (!((!isWalk) ? (MoveState != ECharMoveState.Run) : (MoveState != ECharMoveState.Walk)))
		{
			return true;
		}
		if (MoveComponent != null && MoveComponent.CanWalkPress())
		{
			if (MarkWalkOrRun(isWalk))
			{
				SetWalkOrRunInternal(isWalk);
			}
			return true;
		}
		return false;
	}

	public bool SetPlayerWalkOrRun(ECharMoveState state)
	{
		bool flag = !((EntityComponent)this).Valid;
		if (!flag)
		{
			bool flag2 = ((state == ECharMoveState.Walk || state == ECharMoveState.Run) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		bool flag3 = state == ECharMoveState.Walk;
		MarkWalkOrRun(flag3);
		return IsWalkBaseMode == flag3;
	}

	public bool MarkWalkOrRun(bool isWalk, bool showUi = true, bool? lockValue = null)
	{
		if (lockValue == false)
		{
			LockWalkRunState = false;
		}
		if (isWalk == IsWalkModeInternal || LockWalkRunState || (TagComponent != null && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.屏蔽切换走跑功能"])))
		{
			LockWalkRunState = lockValue ?? LockWalkRunState;
			return false;
		}
		LockWalkRunState = lockValue ?? LockWalkRunState;
		bool isWalkModeInternal = IsWalkModeInternal;
		IsWalkModeInternal = isWalk;
		if (!showUi || (TagComponent != null && TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.屏蔽切换行走提示"])))
		{
			EventSystem.Instance.Emit(EEventName.OnChangeWalkOrRun, isWalkModeInternal, isWalk, p3: false);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnChangeWalkOrRun, isWalkModeInternal, isWalk, p3: true);
		}
		return false;
	}

	private void SetWalkOrRunInternal(bool isWalk)
	{
		if (PositionState == ECharPositionState.Ground)
		{
			if (isWalk)
			{
				SetMoveState(ECharMoveState.Walk);
			}
			else
			{
				SetMoveState(ECharMoveState.Run);
			}
		}
	}

	public bool IsInFightState()
	{
		return TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
	}

	public void RefreshFightState(bool? inFight = null)
	{
		int valueOrDefault = (PlayerInfoModel.Instance?.GetId()).GetValueOrDefault();
		if (SceneTeamModel.Instance.GetAllGroupEntities(valueOrDefault).Exists((EntityHandle role) => role.Id == ((ObjectBase)((EntityComponent)this).Entity).Id))
		{
			if (inFight ?? (AggroSet.Count > 0))
			{
				TryAddInFightTags();
			}
			else
			{
				TryClearInFightTags();
			}
		}
	}

	private bool TryAddInFightTags()
	{
		TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
		if (InFightCueHandle == 0)
		{
			InFightCueHandle = CueComponent.AddCue(1101005001L);
		}
		return true;
	}

	public bool TryClearInFightTags()
	{
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
		if (InFightCueHandle != 0)
		{
			CueComponent?.RemoveCueByHandle(InFightCueHandle);
		}
		InFightCueHandle = 0;
		return true;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnPlayerBattleStateChangeNotify(Entity? entity, PlayerBattleStateChangeNotify data, CombatCommon? combatCommon = null)
	{
		foreach (EntityHandle allGroupEntity in SceneTeamModel.Instance.GetAllGroupEntities(data.PlayerId))
		{
			WorldEntity? entity2 = allGroupEntity.Entity;
			CharacterUnifiedStateComponent obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterUnifiedStateComponent>() : null);
			obj?.RefreshFightState(data.InBattle);
			obj?.OnInFight(data.InBattle);
		}
		if (data.PlayerId == CreatureModel.Instance.GetPlayerId())
		{
			FormationDataController.Instance.NotifyInFight(data.InBattle);
		}
	}

	public void OnAggroChanged(bool addOrRemove, AiController from)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		int id = ((ObjectBase)((EntityComponent)from.CharActorComp).Entity).Id;
		CharacterActorComponent? actorComponent = ActorComponent;
		bool flag = actorComponent != null && (int)actorComponent.CreatureData.GetEntityType() == 0;
		if (addOrRemove)
		{
			AggroSet.Add(id);
		}
		else
		{
			AggroSet.Remove(id);
		}
		if (((ObjectBase)((EntityComponent)this).Entity).Id == SceneTeamModel.Instance.GetCurrentEntity?.Id)
		{
			FormationDataController.Instance.MarkAggroDirty();
		}
		if (flag)
		{
			FormationDataController.Instance.RefreshFightState();
		}
		if ((!IsInFighting && !FormationDataController.Instance.GlobalIsInFight) & addOrRemove & flag)
		{
			float p = (float)Vector.Dist(ActorComponent.ActorLocationProxy, from.CharActorComp.ActorLocationProxy);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharFirstEnemyAggro, p);
		}
	}

	private void MarkActorInFighting(bool isInFighting)
	{
		IsInFighting = isInFighting;
		if (((EntityComponent)this).Entity != null && ((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
		{
			UKuroGameBudgetAllocatorCSharpInterface.MarkActorInFighting(ref ((EntityComponent)this).Entity.GameBudgetConfig.GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, isInFighting);
			TsBaseCharacter tsBaseCharacter = ActorComponent?.Actor;
			if (tsBaseCharacter != null)
			{
				EventSystem.Instance.EmitWithTarget(tsBaseCharacter, EEventName.OnMarkActorInFighting, isInFighting);
			}
		}
	}

	public void OnInFight(bool inFight)
	{
		MarkActorInFighting(inFight);
		((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.SetAnimParamsInFight(inFight);
		CombatMessageModel.Instance.AnyHateChange = true;
	}

	public void OnUpdateSceneTeam()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null && component.IsRole() && PlayerInfoModel.Instance.GetId() == component.GetPlayerId())
		{
			bool globalIsInFight = FormationDataController.Instance.GlobalIsInFight;
			bool flag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]) ?? false;
			if (globalIsInFight != flag)
			{
				RefreshFightState(globalIsInFight);
				OnInFight(globalIsInFight);
			}
		}
	}

	public new static void Load()
	{
		if (NeedLoad)
		{
			PositionTagList = new int[11]
			{
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.滑雪"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.载具"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.滑轨"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.悬浮"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.机甲全天候"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.花瓣飞行"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.花苞抓握"]
			};
			MoveTagList = new int[46]
			{
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.其他"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.站立"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.行走"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.行走停止"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.跑步"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.跑步停止"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.冲刺"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.冲刺停止"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.闪避"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.落地翻滚"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.击倒"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被弹反"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.轻击"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.重击"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常攀爬"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.快速攀爬"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑翔"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.击飞"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.加速游泳"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常游泳"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.摇荡"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑坡.普通滑坡"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.特殊飞行"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.攀爬.进入攀爬"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.攀爬.退出攀爬"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑雪.正常滑雪"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.倒地起身"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.XA"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.特殊滚动"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.风筝"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.贡多拉"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.NPC载具"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.空中步行"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被破弱"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.上升"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.下降"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.常规移动"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮.站立"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.正常潜水"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.花瓣飞行"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.花苞抓握"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮.移动"],
				GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮.移动停止"]
			};
			DirectionTagList = new int[5]
			{
				GameplayTagDefine.EGameplayTagId["行为状态.方向状态.注视方向"],
				GameplayTagDefine.EGameplayTagId["行为状态.方向状态.瞄准方向"],
				GameplayTagDefine.EGameplayTagId["行为状态.方向状态.面朝方向"],
				GameplayTagDefine.EGameplayTagId["行为状态.方向状态.看向方向"],
				GameplayTagDefine.EGameplayTagId["行为状态.方向状态.相机方向"]
			};
			PositionSubStateTagList = new int[5]
			{
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态.无次状态"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态.水面"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态.空中行走"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态.空中悬浮"],
				GameplayTagDefine.EGameplayTagId["行为状态.位置状态.次状态.地面悬浮"]
			};
			PositionEnumToTag = new Dictionary<ECharPositionState, int>();
			PositionEnumToTagInverse = new Dictionary<int, ECharPositionState>();
			Array source = typeof(ECharPositionState).GetEnumValuesAsUnderlyingType();
			ECharPositionState[] array = Unsafe.As<Array, ECharPositionState[]>(ref source);
			foreach (ECharPositionState eCharPositionState in array)
			{
				PositionEnumToTag[eCharPositionState] = PositionTagList[(int)eCharPositionState];
				PositionEnumToTagInverse[PositionTagList[(int)eCharPositionState]] = eCharPositionState;
			}
			MoveEnumToTag = new Dictionary<ECharMoveState, int>();
			MoveEnumToTagInverse = new Dictionary<int, ECharMoveState>();
			Array source2 = typeof(ECharMoveState).GetEnumValuesAsUnderlyingType();
			ECharMoveState[] array2 = Unsafe.As<Array, ECharMoveState[]>(ref source2);
			foreach (ECharMoveState eCharMoveState in array2)
			{
				MoveEnumToTag[eCharMoveState] = MoveTagList[(int)eCharMoveState];
				MoveEnumToTagInverse[MoveTagList[(int)eCharMoveState]] = eCharMoveState;
			}
			DirectionEnumToTag = new Dictionary<ECharDirectionState, int>();
			DirectionEnumToTagInverse = new Dictionary<int, ECharDirectionState>();
			Array source3 = typeof(ECharDirectionState).GetEnumValuesAsUnderlyingType();
			ECharDirectionState[] array3 = Unsafe.As<Array, ECharDirectionState[]>(ref source3);
			foreach (ECharDirectionState eCharDirectionState in array3)
			{
				DirectionEnumToTag[eCharDirectionState] = DirectionTagList[(int)eCharDirectionState];
				DirectionEnumToTagInverse[DirectionTagList[(int)eCharDirectionState]] = eCharDirectionState;
			}
			PositionSubStateEnumToTag = new Dictionary<ECharPositionSubState, int>();
			Array source4 = typeof(ECharPositionSubState).GetEnumValuesAsUnderlyingType();
			ECharPositionSubState[] array4 = Unsafe.As<Array, ECharPositionSubState[]>(ref source4);
			foreach (ECharPositionSubState eCharPositionSubState in array4)
			{
				PositionSubStateEnumToTag[eCharPositionSubState] = PositionSubStateTagList[(int)eCharPositionSubState];
			}
			NeedLoad = false;
		}
	}

	public void PreprocessChangeRole(bool inGame)
	{
		int[] array = outGameRoleTags;
		foreach (int num in array)
		{
			if (inGame)
			{
				TagComponent?.RemoveTag(num);
				continue;
			}
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(num))
			{
				TagComponent?.AddTag(num);
			}
		}
	}

	public HashSet<int> GetAggroSet()
	{
		return AggroSet;
	}

	public new static void CreateStaticDefaultValue()
	{
		NeedLoad = true;
	}

	public new static void ResetStaticDefaultValue()
	{
		NeedLoad = false;
		PositionTagList = null;
		MoveTagList = null;
		SubStateTagList = null;
		DirectionTagList = null;
		PositionSubStateTagList = null;
		MoveEnumToTag = null;
		MoveEnumToTagInverse = null;
		PositionEnumToTag = null;
		PositionEnumToTagInverse = null;
		DirectionEnumToTag = null;
		DirectionEnumToTagInverse = null;
		PositionSubStateEnumToTag = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterUnifiedStateComponent characterUnifiedStateComponent = (CharacterUnifiedStateComponent)(object)componentTemplate;
		if (characterUnifiedStateComponent.AbilityComponent == null)
		{
			AbilityComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityComponent), "AbilityComponent"))
		{
			return false;
		}
		if (characterUnifiedStateComponent.CueComponent == null)
		{
			CueComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CueComponent), "CueComponent"))
		{
			return false;
		}
		if (characterUnifiedStateComponent.RoleGaitComponent == null)
		{
			RoleGaitComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleGaitComponent), "RoleGaitComponent"))
		{
			return false;
		}
		if (characterUnifiedStateComponent.FloatingComponent == null)
		{
			FloatingComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingComponent), "FloatingComponent"))
		{
			return false;
		}
		if (characterUnifiedStateComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		LockWalkRunState = characterUnifiedStateComponent.LockWalkRunState;
		CachedPositionState = characterUnifiedStateComponent.CachedPositionState;
		CachedMoveState = characterUnifiedStateComponent.CachedMoveState;
		CachedDirectionState = characterUnifiedStateComponent.CachedDirectionState;
		CurrentAimType = characterUnifiedStateComponent.CurrentAimType;
		PositionSubStateInternal = characterUnifiedStateComponent.PositionSubStateInternal;
		InFightCueHandle = characterUnifiedStateComponent.InFightCueHandle;
		if (characterUnifiedStateComponent.AggroSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(AggroSet), "AggroSet"))
		{
			return false;
		}
		IsWalkModeInternal = characterUnifiedStateComponent.IsWalkModeInternal;
		return true;
	}
}
