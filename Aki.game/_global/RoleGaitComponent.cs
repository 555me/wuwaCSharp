using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;

public class RoleGaitComponent : EntityComponent
{
	private const float STOP_SPEED = 5f;

	private CharacterActorComponent? ActorComp;

	private CharacterInputComponent? InputComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterBuffComponent? BuffComp;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	private BaseTagComponent? TagComponent;

	private CharacterAiComponent? AiComponent;

	public RoleForbidMovementHelper? RoleForbidMovementHelper;

	public Dictionary<ERoleGaitEnableType, HashSet<int>> RoleGaitUnEnableState = new Dictionary<ERoleGaitEnableType, HashSet<int>>();

	private bool DisableStopAnim;

	private bool LastInKeyBoard = true;

	private bool MoveInputGaitSwitchEnabled = true;

	private bool IsDisableSprintStop;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent)
	};

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	private void OnForceWalkTagChanged(bool tagExist)
	{
		if (tagExist)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]);
			BuffComp?.RemoveBuffByTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]);
			RoleGaitUnEnableState[ERoleGaitEnableType.Run].Add(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"]);
			RoleGaitUnEnableState[ERoleGaitEnableType.Sprint].Add(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"]);
		}
		else
		{
			RoleGaitUnEnableState[ERoleGaitEnableType.Run].Remove(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"]);
			RoleGaitUnEnableState[ERoleGaitEnableType.Sprint].Remove(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"]);
		}
		RefreshMoveState();
	}

	private void OnForceRunTagChanged(bool tagExist)
	{
		if (tagExist)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]);
			BuffComp?.RemoveBuffByTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]);
			RoleGaitUnEnableState[ERoleGaitEnableType.Walk].Add(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"]);
			RoleGaitUnEnableState[ERoleGaitEnableType.Sprint].Add(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"]);
		}
		else
		{
			RoleGaitUnEnableState[ERoleGaitEnableType.Walk].Remove(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"]);
			RoleGaitUnEnableState[ERoleGaitEnableType.Sprint].Remove(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"]);
		}
		RefreshMoveState();
	}

	private void OnForceNotWalkTagChanged(bool tagExist)
	{
		if (tagExist)
		{
			RoleGaitUnEnableState[ERoleGaitEnableType.Walk].Add(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止行走"]);
		}
		else
		{
			RoleGaitUnEnableState[ERoleGaitEnableType.Walk].Remove(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止行走"]);
		}
		RefreshMoveState();
	}

	private void OnForbidSprintTagTagChanged(bool tagExist)
	{
		if (tagExist)
		{
			RoleGaitUnEnableState[ERoleGaitEnableType.Sprint].Add(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"]);
		}
		else
		{
			RoleGaitUnEnableState[ERoleGaitEnableType.Sprint].Remove(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"]);
		}
		RefreshMoveState();
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		RoleForbidMovementHelper = new RoleForbidMovementHelper();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		InputComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterInputComponent>();
		CharacterInputComponent? inputComp = InputComp;
		MoveInputGaitSwitchEnabled = inputComp == null || !inputComp.IsMoveInputOuterRingEnabled();
		BuffComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		AiComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterAiComponent>();
		RoleGaitStatic.Init();
		InitRoleForbidMovementHelper();
		return true;
	}

	public void InitRoleForbidMovementHelper()
	{
		RoleGaitUnEnableState[ERoleGaitEnableType.Run] = new HashSet<int>();
		RoleGaitUnEnableState[ERoleGaitEnableType.Walk] = new HashSet<int>();
		RoleGaitUnEnableState[ERoleGaitEnableType.Sprint] = new HashSet<int>();
		RoleForbidMovementHelper.TagComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		RoleForbidMovementHelper.CreateTagHandler(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"], 1, OnForceWalkTagChanged);
		RoleForbidMovementHelper.CreateTagHandler(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"], 1, OnForceRunTagChanged);
		RoleForbidMovementHelper.CreateTagHandler(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止行走"], 0, OnForceNotWalkTagChanged);
		RoleForbidMovementHelper? roleForbidMovementHelper = RoleForbidMovementHelper;
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"];
		num2++;
		span[num2] = GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止行走"];
		roleForbidMovementHelper.RegisterMutuallyTags(list);
		RoleForbidMovementHelper.CreateTagHandler(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"], 0, OnForbidSprintTagTagChanged);
		RoleForbidMovementHelper.Awake();
	}

	protected override bool OnClear()
	{
		RoleForbidMovementHelper?.Clear();
		return true;
	}

	protected override void OnTick(float delta)
	{
		RefreshMoveState();
	}

	private void RefreshMoveState()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsAutonomousProxy)
		{
			return;
		}
		UpdateMoveStateByControllerType();
		ECharMoveState moveState = UnifiedStateComponent.MoveState;
		ECharPositionState positionState = UnifiedStateComponent.PositionState;
		bool hasSprintRetain = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]) ?? false;
		CharacterAiComponent? aiComponent = AiComponent;
		bool flag = aiComponent != null && aiComponent.IsPlayerBehaviorTreeControlled && positionState == ECharPositionState.Ground;
		ECharDirectionState directionState = UnifiedStateComponent.DirectionState;
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp != null && moveComp.HasMoveInput)
		{
			if (!flag)
			{
				UpdateMovePressing(hasSprintRetain, positionState, moveState, directionState);
			}
		}
		else
		{
			UpdateMoveReleasing(hasSprintRetain, positionState, moveState, directionState);
		}
	}

	public bool EnableRoleGaitState(ERoleGaitEnableType type)
	{
		HashSet<int>? valueOrDefault = RoleGaitUnEnableState.GetValueOrDefault(type);
		if (valueOrDefault == null)
		{
			return false;
		}
		return valueOrDefault.Count == 0;
	}

	public ERoleGaitEnableType? FindEnableGaitState()
	{
		foreach (KeyValuePair<ERoleGaitEnableType, HashSet<int>> item in RoleGaitUnEnableState)
		{
			if (item.Value.Count == 0)
			{
				return item.Key;
			}
		}
		return null;
	}

	public ECharMoveState? FindEnableCharMoveState()
	{
		ERoleGaitEnableType? eRoleGaitEnableType = FindEnableGaitState();
		if (eRoleGaitEnableType.HasValue)
		{
			switch (eRoleGaitEnableType)
			{
			case ERoleGaitEnableType.Walk:
				return ECharMoveState.Walk;
			case ERoleGaitEnableType.Run:
				return ECharMoveState.Run;
			case ERoleGaitEnableType.Sprint:
				return ECharMoveState.Run;
			}
		}
		return null;
	}

	protected void UpdateMovePressing(bool hasSprintRetain, ECharPositionState positionState, ECharMoveState moveState, ECharDirectionState cameraState)
	{
		switch (positionState)
		{
		case ECharPositionState.Ground:
		{
			if (hasSprintRetain && EnableRoleGaitState(ERoleGaitEnableType.Sprint))
			{
				float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength);
				if (moveState != ECharMoveState.Sprint)
				{
					if (value >= 0.01f)
					{
						UnifiedStateComponent?.SetMoveState(ECharMoveState.Sprint);
						break;
					}
				}
				else if (value > 0f)
				{
					break;
				}
			}
			CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
			if (unifiedStateComponent != null && unifiedStateComponent.IsWalkBaseMode)
			{
				if (EnableRoleGaitState(ERoleGaitEnableType.Walk))
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.Walk);
				}
				else if (EnableRoleGaitState(ERoleGaitEnableType.Run))
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.Run);
				}
				else
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.Walk);
				}
			}
			else if (EnableRoleGaitState(ERoleGaitEnableType.Run))
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.Run);
			}
			else if (EnableRoleGaitState(ERoleGaitEnableType.Walk))
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.Walk);
			}
			else
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.Run);
			}
			break;
		}
		case ECharPositionState.Water:
			switch (moveState)
			{
			case ECharMoveState.Diving:
				UnifiedStateComponent?.SetMoveState(ECharMoveState.Diving);
				break;
			default:
				UnifiedStateComponent?.SetMoveState(ECharMoveState.NormalSwim);
				break;
			case ECharMoveState.FastSwim:
			case ECharMoveState.NormalSwim:
				break;
			}
			break;
		case ECharPositionState.Climb:
			if (moveState != ECharMoveState.EnterClimb && moveState != ECharMoveState.ExitClimb && moveState != ECharMoveState.FastClimb && moveState != ECharMoveState.NormalClimb)
			{
				if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制快速攀爬"]))
				{
					UnifiedStateComponent.SetMoveState(ECharMoveState.FastClimb);
				}
				else
				{
					UnifiedStateComponent.SetMoveState(ECharMoveState.NormalClimb);
				}
			}
			break;
		case ECharPositionState.MechAllTerrain:
			if (moveState == ECharMoveState.MechHover || (uint)(moveState - 44) <= 1u)
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.MechHoverMoving);
			}
			break;
		}
	}

	protected void UpdateMoveReleasing(bool hasSprintRetain, ECharPositionState positionState, ECharMoveState moveState, ECharDirectionState cameraState)
	{
		if (hasSprintRetain)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]);
			BuffComp?.RemoveBuffByTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]);
		}
		switch (positionState)
		{
		case ECharPositionState.Ground:
			if (cameraState == ECharDirectionState.AimDirection)
			{
				break;
			}
			switch (moveState)
			{
			case ECharMoveState.Walk:
			case ECharMoveState.Run:
			case ECharMoveState.Sprint:
			{
				if (!DisableStopAnim)
				{
					SetRunStop();
					break;
				}
				CharacterMoveComponent? moveComp3 = MoveComp;
				if (moveComp3 != null && moveComp3.Speed < 5f)
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.Stand);
				}
				break;
			}
			default:
			{
				CharacterMoveComponent? moveComp2 = MoveComp;
				if (moveComp2 != null && moveComp2.Speed < 5f)
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.Stand);
				}
				break;
			}
			case ECharMoveState.KnockDown:
			case ECharMoveState.Parry:
			case ECharMoveState.SoftKnock:
			case ECharMoveState.HeavyKnock:
			case ECharMoveState.KnockUp:
			case ECharMoveState.Captured:
			case ECharMoveState.BreakWeakness:
				break;
			}
			break;
		case ECharPositionState.Water:
			if (moveState == ECharMoveState.Diving)
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.Diving);
			}
			else
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.Other);
			}
			break;
		case ECharPositionState.Climb:
		{
			CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
			if (unifiedStateComponent == null || unifiedStateComponent.MoveState != ECharMoveState.EnterClimb)
			{
				CharacterUnifiedStateComponent? unifiedStateComponent2 = UnifiedStateComponent;
				if (unifiedStateComponent2 == null || unifiedStateComponent2.MoveState != ECharMoveState.ExitClimb)
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.Other);
				}
			}
			break;
		}
		case ECharPositionState.MechAllTerrain:
			if ((uint)(moveState - 44) <= 1u)
			{
				CharacterMoveComponent? moveComp = MoveComp;
				if (moveComp != null && moveComp.Speed >= 5f)
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.MechHoverMoveStop);
				}
				else
				{
					UnifiedStateComponent?.SetMoveState(ECharMoveState.MechHover);
				}
			}
			break;
		}
	}

	protected void SetRunStop()
	{
		ECharMoveState? eCharMoveState = UnifiedStateComponent?.MoveState;
		if (!eCharMoveState.HasValue)
		{
			return;
		}
		switch (eCharMoveState.GetValueOrDefault())
		{
		case ECharMoveState.Walk:
			UnifiedStateComponent?.SetMoveState(ECharMoveState.WalkStop);
			break;
		case ECharMoveState.Run:
		case ECharMoveState.Sprint:
		case ECharMoveState.Dodge:
		case ECharMoveState.LandRoll:
			if (!CanSprintStop())
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.RunStop);
			}
			else
			{
				UnifiedStateComponent?.SetMoveState(ECharMoveState.SprintStop);
			}
			break;
		case ECharMoveState.WalkStop:
		case ECharMoveState.RunStop:
		case ECharMoveState.SprintStop:
			break;
		}
	}

	public void SetMoveInputGaitSwitchEnabled(bool enabled)
	{
		MoveInputGaitSwitchEnabled = enabled;
	}

	private void UpdateMoveStateByControllerType()
	{
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp != null && moveComp.IsMovingToLocation())
		{
			return;
		}
		if (Info.Instance.IsInKeyBoard())
		{
			if (!LastInKeyBoard && UnifiedStateComponent.MarkWalkOrRun(isWalk: false, showUi: false))
			{
				UnifiedStateComponent.WalkPress();
			}
			LastInKeyBoard = true;
			return;
		}
		LastInKeyBoard = false;
		if (MoveInputGaitSwitchEnabled)
		{
			if (Info.Instance.IsInGamepad())
			{
				UpdateMoveStateByGamepad();
			}
			else if (Info.Instance.IsInTouch())
			{
				UpdateMoveStateByTouch();
			}
		}
	}

	private void UpdateMoveStateByGamepad()
	{
		Vector obj = InputComp?.GetMoveVectorCache();
		double num = ((obj != null) ? obj.SizeSquared() : 0.0);
		if (MathUtils.Instance.IsNearlyZero(num, (double?)null) || num > MathUtils.Instance.Square((double)RoleGaitStatic.GetWalkOrRunRate()))
		{
			if (UnifiedStateComponent.MarkWalkOrRun(isWalk: false, showUi: false))
			{
				UnifiedStateComponent.WalkPress();
			}
		}
		else if (UnifiedStateComponent.MarkWalkOrRun(isWalk: true, showUi: false))
		{
			UnifiedStateComponent.WalkPress();
		}
	}

	private void UpdateMoveStateByTouch()
	{
		Vector obj = InputComp?.GetMoveVectorCache();
		if (((obj != null) ? obj.SizeSquared() : 0.0) > MathUtils.Instance.Square((double)RoleGaitStatic.GetWalkOrRunRate()))
		{
			CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
			if (unifiedStateComponent != null && unifiedStateComponent.MoveState == ECharMoveState.Walk)
			{
				UnifiedStateComponent?.WalkPress();
			}
		}
		else
		{
			CharacterUnifiedStateComponent? unifiedStateComponent2 = UnifiedStateComponent;
			if (unifiedStateComponent2 != null && unifiedStateComponent2.MoveState == ECharMoveState.Run)
			{
				UnifiedStateComponent?.WalkPress();
			}
		}
	}

	public void EnableSprintStop(bool enable)
	{
		if (IsDisableSprintStop == enable)
		{
			IsDisableSprintStop = !enable;
		}
	}

	private bool CanSprintStop()
	{
		if (IsDisableSprintStop)
		{
			return false;
		}
		float sprintSpeed = MoveComp.MovementData.FaceDirection.Standing.SprintSpeed;
		float num = 150f;
		return MoveComp.Speed + num >= sprintSpeed;
	}

	public void SetDisableStopAnim(bool enable)
	{
		DisableStopAnim = enable;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleGaitComponent roleGaitComponent = (RoleGaitComponent)(object)componentTemplate;
		if (roleGaitComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (roleGaitComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (roleGaitComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (roleGaitComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		if (roleGaitComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		if (roleGaitComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (roleGaitComponent.AiComponent == null)
		{
			AiComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiComponent), "AiComponent"))
		{
			return false;
		}
		if (roleGaitComponent.RoleForbidMovementHelper == null)
		{
			RoleForbidMovementHelper = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleForbidMovementHelper), "RoleForbidMovementHelper"))
		{
			return false;
		}
		if (roleGaitComponent.RoleGaitUnEnableState == null)
		{
			RoleGaitUnEnableState = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleGaitUnEnableState), "RoleGaitUnEnableState"))
		{
			return false;
		}
		DisableStopAnim = roleGaitComponent.DisableStopAnim;
		LastInKeyBoard = roleGaitComponent.LastInKeyBoard;
		MoveInputGaitSwitchEnabled = roleGaitComponent.MoveInputGaitSwitchEnabled;
		IsDisableSprintStop = roleGaitComponent.IsDisableSprintStop;
		return true;
	}
}
