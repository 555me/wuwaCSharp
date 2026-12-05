using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class BaseUnifiedStateComponent : EntityComponent, IStaticVariableResetter
{
	protected static int[]? PositionTagIdList;

	protected static int[]? MoveTagIdList;

	protected static int[]? SubStateTagIdList;

	protected static int[]? DirectionTagIdList;

	protected static Dictionary<ECharMoveState, int>? MoveEnumToTagId;

	protected static Dictionary<int, ECharMoveState>? MoveEnumToTagIdInverse;

	protected static Dictionary<ECharPositionState, int>? PositionEnumToTagId;

	protected static Dictionary<int, ECharPositionState>? PositionEnumToTagIdInverse;

	protected static Dictionary<ECharDirectionState, int>? DirectionEnumToTagId;

	protected static Dictionary<int, ECharDirectionState>? DirectionEnumToTagIdInverse;

	protected BaseTagComponent? TagComponent;

	protected BaseActorComponent? ActorComponent;

	public bool IsInFighting;

	protected bool? IsInGameInternal;

	protected static bool BaseNeedLoad;

	protected virtual ECharPositionState CachedPositionState { get; set; }

	protected virtual ECharMoveState CachedMoveState { get; set; } = ECharMoveState.Stand;

	protected virtual ECharDirectionState CachedDirectionState { get; set; } = ECharDirectionState.FaceDirection;

	public bool? IsInGame => IsInGameInternal;

	public virtual ECharPositionState PositionState
	{
		get
		{
			if (!ActorComponent.IsAutonomousProxy)
			{
				int[] positionTagIdList = PositionTagIdList;
				foreach (int num in positionTagIdList)
				{
					BaseTagComponent? tagComponent = TagComponent;
					if (tagComponent != null && tagComponent.HasTag(num))
					{
						return PositionEnumToTagIdInverse[num];
					}
				}
			}
			return CachedPositionState;
		}
	}

	public virtual ECharMoveState MoveState
	{
		get
		{
			if (!ActorComponent.IsAutonomousProxy)
			{
				int[] moveTagIdList = MoveTagIdList;
				foreach (int num in moveTagIdList)
				{
					BaseTagComponent? tagComponent = TagComponent;
					if (tagComponent != null && tagComponent.HasTag(num))
					{
						return MoveEnumToTagIdInverse[num];
					}
				}
			}
			return CachedMoveState;
		}
	}

	public virtual ECharDirectionState DirectionState
	{
		get
		{
			if (!ActorComponent.IsAutonomousProxy)
			{
				int[] directionTagIdList = DirectionTagIdList;
				foreach (int num in directionTagIdList)
				{
					BaseTagComponent? tagComponent = TagComponent;
					if (tagComponent != null && tagComponent.HasTag(num))
					{
						return DirectionEnumToTagIdInverse[num];
					}
				}
			}
			return CachedDirectionState;
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	static BaseUnifiedStateComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		IsInGameInternal = false;
		InitCharState();
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		return true;
	}

	private void OnMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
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
		case 6:
			switch (newCustomMode)
			{
			case 0:
			case 13:
				SetPositionState(ECharPositionState.Climb);
				break;
			case 1:
				SetPositionState(ECharPositionState.Water);
				break;
			case 2:
				SetPositionState(ECharPositionState.Air);
				SetMoveState(ECharMoveState.Glide);
				break;
			case 5:
				SetPositionState(ECharPositionState.Ground);
				break;
			case 8:
				SetPositionState(ECharPositionState.Ski);
				break;
			case 11:
				SetPositionState(ECharPositionState.Ride);
				break;
			case 12:
				SetPositionState(ECharPositionState.RailSlide);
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

	protected override void OnActivate()
	{
		SetIsInGame(((EntityComponent)this).Entity.Active);
	}

	protected override bool OnInit()
	{
		Load();
		return true;
	}

	protected override void OnEnable()
	{
		SetIsInGame(isInGame: true);
	}

	protected override void OnDisable(string reason)
	{
		SetIsInGame(isInGame: false);
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		return true;
	}

	public void SetIsInGame(bool isInGame)
	{
		IsInGameInternal = isInGame;
	}

	public static void Load()
	{
		if (!BaseNeedLoad)
		{
			return;
		}
		PositionTagIdList = new int[8]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.滑雪"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.载具"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.滑轨"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.悬浮"]
		};
		MoveTagIdList = new int[39]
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
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.悬浮.常规移动"]
		};
		DirectionTagIdList = new int[5]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.方向状态.注视方向"],
			GameplayTagDefine.EGameplayTagId["行为状态.方向状态.瞄准方向"],
			GameplayTagDefine.EGameplayTagId["行为状态.方向状态.面朝方向"],
			GameplayTagDefine.EGameplayTagId["行为状态.方向状态.看向方向"],
			GameplayTagDefine.EGameplayTagId["行为状态.方向状态.相机方向"]
		};
		PositionEnumToTagId = new Dictionary<ECharPositionState, int>();
		PositionEnumToTagIdInverse = new Dictionary<int, ECharPositionState>();
		Array source = typeof(ECharPositionState).GetEnumValuesAsUnderlyingType();
		ECharPositionState[] array = Unsafe.As<Array, ECharPositionState[]>(ref source);
		foreach (ECharPositionState eCharPositionState in array)
		{
			if (eCharPositionState >= ECharPositionState.Ground && (int)eCharPositionState < PositionTagIdList.Length)
			{
				PositionEnumToTagId[eCharPositionState] = PositionTagIdList[(int)eCharPositionState];
				PositionEnumToTagIdInverse[PositionTagIdList[(int)eCharPositionState]] = eCharPositionState;
			}
		}
		MoveEnumToTagId = new Dictionary<ECharMoveState, int>();
		MoveEnumToTagIdInverse = new Dictionary<int, ECharMoveState>();
		Array source2 = typeof(ECharMoveState).GetEnumValuesAsUnderlyingType();
		ECharMoveState[] array2 = Unsafe.As<Array, ECharMoveState[]>(ref source2);
		foreach (ECharMoveState eCharMoveState in array2)
		{
			if (eCharMoveState >= ECharMoveState.Other && (int)eCharMoveState < MoveTagIdList.Length)
			{
				MoveEnumToTagId[eCharMoveState] = MoveTagIdList[(int)eCharMoveState];
				MoveEnumToTagIdInverse[MoveTagIdList[(int)eCharMoveState]] = eCharMoveState;
			}
		}
		DirectionEnumToTagId = new Dictionary<ECharDirectionState, int>();
		DirectionEnumToTagIdInverse = new Dictionary<int, ECharDirectionState>();
		Array source3 = typeof(ECharDirectionState).GetEnumValuesAsUnderlyingType();
		ECharDirectionState[] array3 = Unsafe.As<Array, ECharDirectionState[]>(ref source3);
		foreach (ECharDirectionState eCharDirectionState in array3)
		{
			DirectionEnumToTagId[eCharDirectionState] = DirectionTagIdList[(int)eCharDirectionState];
			DirectionEnumToTagIdInverse[DirectionTagIdList[(int)eCharDirectionState]] = eCharDirectionState;
		}
		BaseNeedLoad = false;
	}

	public virtual void InitCharState()
	{
		TagComponent?.AddTag(PositionEnumToTagId[ECharPositionState.Ground]);
		TagComponent?.AddTag(MoveEnumToTagId[ECharMoveState.Stand]);
		TagComponent?.AddTag(DirectionEnumToTagId[ECharDirectionState.FaceDirection]);
	}

	public virtual void ResetCharState()
	{
		SetMoveState(ECharMoveState.Stand);
		SetDirectionState(ECharDirectionState.FaceDirection);
	}

	public virtual void SetPositionState(ECharPositionState newPositionState)
	{
		ECharPositionState positionState = PositionState;
		if (!ActorComponent.IsAutonomousProxy)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态"]);
			if (PositionEnumToTagId.TryGetValue(newPositionState, out var value))
			{
				TagComponent?.AddTag(value);
			}
			positionState = CachedPositionState;
			CachedPositionState = newPositionState;
			OnPositionStateChange(positionState, newPositionState);
		}
		else if (positionState != newPositionState)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态"]);
			if (PositionEnumToTagId.TryGetValue(newPositionState, out var value2))
			{
				TagComponent?.AddTag(value2);
			}
			CachedPositionState = newPositionState;
			OnPositionStateChange(positionState, newPositionState);
		}
	}

	protected virtual void OnPositionStateChange(ECharPositionState oldState, ECharPositionState newState)
	{
		if (newState == ECharPositionState.Ground)
		{
			OnLand();
		}
		else if (DirectionState == ECharDirectionState.AimDirection)
		{
			SetDirectionState(ECharDirectionState.FaceDirection);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, oldState, newState);
	}

	protected virtual void OnLand()
	{
		SetMoveState(ECharMoveState.Other);
	}

	public virtual void SetMoveState(ECharMoveState newMoveState)
	{
		if (!ActorComponent.IsAutonomousProxy)
		{
			return;
		}
		ECharMoveState moveState = MoveState;
		if (moveState != newMoveState)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态"]);
			if (MoveEnumToTagId.TryGetValue(newMoveState, out var value))
			{
				TagComponent?.AddTag(value);
			}
			CachedMoveState = newMoveState;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, moveState, newMoveState);
		}
	}

	public virtual void SetDirectionState(ECharDirectionState newDirectionState)
	{
		if (ActorComponent.IsAutonomousProxy)
		{
			ECharDirectionState directionState = DirectionState;
			if (SetDirectionStateInternal(newDirectionState))
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnDirectionStateChanged, directionState, newDirectionState);
			}
		}
	}

	protected bool SetDirectionStateInternal(ECharDirectionState newDirectionState)
	{
		ECharDirectionState directionState = DirectionState;
		if (directionState == newDirectionState)
		{
			return false;
		}
		UpdateDirectionTag(directionState, newDirectionState);
		return true;
	}

	protected virtual void UpdateDirectionTag(ECharDirectionState oldDirectionState, ECharDirectionState newDirectionState)
	{
		CachedDirectionState = newDirectionState;
		ClearDirectionTag(oldDirectionState);
		AddDirectionTag(newDirectionState);
	}

	protected virtual void ClearDirectionTag(ECharDirectionState oldDirectionState)
	{
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态"]);
	}

	protected virtual void AddDirectionTag(ECharDirectionState charDirectionState)
	{
		TagComponent?.AddTag(DirectionEnumToTagId[charDirectionState]);
	}

	public static void CreateStaticDefaultValue()
	{
		BaseNeedLoad = true;
	}

	public static void ResetStaticDefaultValue()
	{
		BaseNeedLoad = false;
		PositionTagIdList = null;
		MoveTagIdList = null;
		SubStateTagIdList = null;
		DirectionTagIdList = null;
		MoveEnumToTagId = null;
		MoveEnumToTagIdInverse = null;
		PositionEnumToTagId = null;
		PositionEnumToTagIdInverse = null;
		DirectionEnumToTagId = null;
		DirectionEnumToTagIdInverse = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseUnifiedStateComponent baseUnifiedStateComponent = (BaseUnifiedStateComponent)(object)componentTemplate;
		if (baseUnifiedStateComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (baseUnifiedStateComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		CachedPositionState = baseUnifiedStateComponent.CachedPositionState;
		CachedMoveState = baseUnifiedStateComponent.CachedMoveState;
		CachedDirectionState = baseUnifiedStateComponent.CachedDirectionState;
		IsInFighting = baseUnifiedStateComponent.IsInFighting;
		IsInGameInternal = baseUnifiedStateComponent.IsInGameInternal;
		return true;
	}
}
