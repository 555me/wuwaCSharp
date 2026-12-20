using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCharacterMotionState : LevelConditionBase, IStaticVariableResetter
{
	private sealed class CallbackAdapters
	{
		public required Action<ECharMoveState, ECharMoveState> MoveState;

		public required Action<ECharPositionState, ECharPositionState> PositionState;

		public required Action<ECharPositionSubState, ECharPositionSubState> PositionSubState;
	}

	private readonly Dictionary<int, List<string>> ModeCache = new Dictionary<int, List<string>>();

	private static Dictionary<TMotionStateCallback, CallbackAdapters> RegisteredCallbacks;

	private static WorldEntity? SubscribedEntity;

	static LevelConditionCheckCharacterMotionState()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RegisteredCallbacks = new Dictionary<TMotionStateCallback, CallbackAdapters>();
		SubscribedEntity = null;
	}

	public static void ResetStaticDefaultValue()
	{
		RegisteredCallbacks = null;
		SubscribedEntity = null;
	}

	private List<string> ParseModes(string? raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return new List<string>();
		}
		return NoLinq.ToList<string>((IEnumerable<string>)raw.TrimStart('[').TrimEnd(']').Split(','));
	}

	private List<string> GetModes(Condition inConditionInfo)
	{
		if (!ModeCache.TryGetValue(inConditionInfo.Id, out List<string> value))
		{
			value = ParseModes(inConditionInfo.GetLimitParams("MotionState"));
			ModeCache[inConditionInfo.Id] = value;
		}
		return value;
	}

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			Log.Instance.Warn((ELogModule)123, (ELogAuthor)88, "[CheckPlayerMotionState]无法获取当前角色", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CharacterUnifiedStateComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterUnifiedStateComponent>();
		if (component == null)
		{
			Log.Instance.Warn((ELogModule)123, (ELogAuthor)88, "[CheckPlayerMotionState]无法获取当前角色UnifiedState组件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		List<string> modes = GetModes(inConditionInfo);
		if (modes.Count == 0)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (string item in modes)
		{
			switch (item)
			{
			case "Ground":
				flag = component.PositionState == ECharPositionState.Ground && component.PositionSubState == ECharPositionSubState.None;
				break;
			case "Air":
				flag = component.PositionState == ECharPositionState.Air;
				break;
			case "Climb":
				flag = component.PositionState == ECharPositionState.Climb;
				break;
			case "OnClimbing":
				flag = component.PositionState == ECharPositionState.Climb && (component.MoveState == ECharMoveState.Other || component.MoveState == ECharMoveState.NormalClimb || component.MoveState == ECharMoveState.FastClimb);
				break;
			case "Water":
				flag = component.PositionState == ECharPositionState.Water;
				break;
			case "WalkOnWater":
				flag = component.PositionState == ECharPositionState.Ground && component.PositionSubState == ECharPositionSubState.WaterSurface;
				break;
			case "GlideInAir":
				flag = component.PositionState == ECharPositionState.Air && component.MoveState == ECharMoveState.Glide;
				break;
			case "FallInAir":
				flag = component.PositionState == ECharPositionState.Air && component.MoveState == ECharMoveState.Other;
				break;
			case "Soaring":
				flag = component.PositionState == ECharPositionState.Air && component.MoveState == ECharMoveState.Soar;
				break;
			case "Gongduola":
				flag = component.PositionState == ECharPositionState.Ride && component.MoveState == ECharMoveState.Gongduola;
				break;
			default:
				flag2 = true;
				break;
			}
			if (flag2)
			{
				BaseTagComponent component2 = ((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>();
				if (component2 == null)
				{
					Log.Instance.Warn((ELogModule)123, (ELogAuthor)88, "[CheckPlayerMotionState]无法获取当前角色CharacterGameplayTag组件", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				switch (item)
				{
				case "SwitchSkill":
					flag = component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.QTE"]);
					break;
				case "UltimateDodge":
					flag = component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.极限闪避"]);
					break;
				case "UltimateSkill":
					flag = component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"]);
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		string text = inConditionInfo.GetLimitParamsOpe("MotionState") ?? "";
		bool result = false;
		switch (text)
		{
		default:
			if (text.Length != 0)
			{
				break;
			}
			goto case "=";
		case "!=":
			result = !flag;
			break;
		case "=":
			result = flag;
			break;
		case null:
			break;
		}
		return result;
	}

	public static void RegisterEvents(TMotionStateCallback callback)
	{
		if (!RegisteredCallbacks.ContainsKey(callback))
		{
			if (RegisteredCallbacks.Count == 0)
			{
				EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
				SubscribedEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
			}
			CallbackAdapters callbackAdapters = new CallbackAdapters
			{
				MoveState = (ECharMoveState oldState, ECharMoveState newState) =>
				{
					callback(oldState, newState);
				},
				PositionState = (ECharPositionState oldState, ECharPositionState newState) =>
				{
					callback(oldState, newState);
				},
				PositionSubState = (ECharPositionSubState oldState, ECharPositionSubState newState) =>
				{
					callback(oldState, newState);
				}
			};
			RegisteredCallbacks[callback] = callbackAdapters;
			SubscribeCallback(callbackAdapters);
		}
	}

	public static void UnRegisterEvents(TMotionStateCallback callback)
	{
		if (RegisteredCallbacks.TryGetValue(callback, out CallbackAdapters value))
		{
			RegisteredCallbacks.Remove(callback);
			UnsubscribeCallback(value);
			if (RegisteredCallbacks.Count == 0)
			{
				EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
				SubscribedEntity = null;
			}
		}
	}

	private static void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		foreach (CallbackAdapters value in RegisteredCallbacks.Values)
		{
			UnsubscribeCallback(value);
		}
		SubscribedEntity = newEntity?.Entity;
		foreach (CallbackAdapters value2 in RegisteredCallbacks.Values)
		{
			SubscribeCallback(value2);
		}
	}

	private static void SubscribeCallback(CallbackAdapters adapters)
	{
		WorldEntity subscribedEntity = SubscribedEntity;
		if (subscribedEntity != null)
		{
			EventSystem.Instance.AddWithTarget(subscribedEntity, EEventName.CharOnUnifiedMoveStateChanged, adapters.MoveState);
			EventSystem.Instance.AddWithTarget(subscribedEntity, EEventName.CharOnPositionStateChanged, adapters.PositionState);
			EventSystem.Instance.AddWithTarget(subscribedEntity, EEventName.CharOnPositionSubStateChanged, adapters.PositionSubState);
		}
	}

	private static void UnsubscribeCallback(CallbackAdapters adapters)
	{
		WorldEntity subscribedEntity = SubscribedEntity;
		if (subscribedEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget(subscribedEntity, EEventName.CharOnUnifiedMoveStateChanged, adapters.MoveState);
			EventSystem.Instance.RemoveWithTarget(subscribedEntity, EEventName.CharOnPositionStateChanged, adapters.PositionState);
			EventSystem.Instance.RemoveWithTarget(subscribedEntity, EEventName.CharOnPositionSubStateChanged, adapters.PositionSubState);
		}
	}
}
