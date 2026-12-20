using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCharacterTagsRestrict : LevelConditionBase, IStaticVariableResetter
{
	private readonly Dictionary<int, TagIdRule> RuleCache = new Dictionary<int, TagIdRule>();

	private static Dictionary<TTagChangedCallback, List<int>> RegisteredCallbacks;

	private static Dictionary<TTagChangedCallback, BaseTagComponent.TTagSwitchedCallback> CallbackWrappers;

	private static WorldEntity? SubscribedEntity;

	static LevelConditionCheckCharacterTagsRestrict()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RegisteredCallbacks = new Dictionary<TTagChangedCallback, List<int>>();
		CallbackWrappers = new Dictionary<TTagChangedCallback, BaseTagComponent.TTagSwitchedCallback>();
		SubscribedEntity = null;
	}

	public static void ResetStaticDefaultValue()
	{
		RegisteredCallbacks = null;
		CallbackWrappers = null;
		SubscribedEntity = null;
	}

	private static List<string> ParseTagNames(string? raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return new List<string>();
		}
		return NoLinq.ToList<string>((IEnumerable<string>)raw.TrimStart('[').TrimEnd(']').Split(','));
	}

	public static List<string> GetTagNames(Condition inConditionInfo)
	{
		List<string> list = new List<string>();
		list.AddRange(ParseTagNames(inConditionInfo.GetLimitParams("RequireTags")));
		list.AddRange(ParseTagNames(inConditionInfo.GetLimitParams("BanTags")));
		return list;
	}

	private static BaseTagComponent.TTagSwitchedCallback GetWrapper(TTagChangedCallback callback)
	{
		if (!CallbackWrappers.TryGetValue(callback, out BaseTagComponent.TTagSwitchedCallback value))
		{
			value = (int tagId, bool tagExist) =>
			{
				callback(tagId, tagExist);
			};
			CallbackWrappers[callback] = value;
		}
		return value;
	}

	public static void RegisterEvents(Condition inConditionInfo, TTagChangedCallback callback)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (RegisteredCallbacks.Count == 0)
		{
			EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			SubscribedEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		}
		List<int> list = new List<int>();
		foreach (string tagName in GetTagNames(inConditionInfo))
		{
			list.Add(GameplayTagUtils.GetTagIdByName(tagName));
		}
		RegisteredCallbacks[callback] = list;
		SubscribeCallback(callback, list);
	}

	public static void UnRegisterEvents(Condition inConditionInfo, TTagChangedCallback callback)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!RegisteredCallbacks.Remove(callback))
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (string tagName in GetTagNames(inConditionInfo))
		{
			list.Add(GameplayTagUtils.GetTagIdByName(tagName));
		}
		UnsubscribeCallback(callback, list);
		CallbackWrappers.Remove(callback);
		if (RegisteredCallbacks.Count == 0)
		{
			EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			SubscribedEntity = null;
		}
	}

	private static void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		TTagChangedCallback key;
		List<int> value;
		foreach (KeyValuePair<TTagChangedCallback, List<int>> registeredCallback in RegisteredCallbacks)
		{
			registeredCallback.Deconstruct(out key, out value);
			TTagChangedCallback callback = key;
			List<int> tagIds = value;
			UnsubscribeCallback(callback, tagIds);
		}
		SubscribedEntity = newEntity?.Entity;
		foreach (KeyValuePair<TTagChangedCallback, List<int>> registeredCallback2 in RegisteredCallbacks)
		{
			registeredCallback2.Deconstruct(out key, out value);
			TTagChangedCallback callback2 = key;
			List<int> tagIds2 = value;
			SubscribeCallback(callback2, tagIds2);
		}
	}

	private static void SubscribeCallback(TTagChangedCallback callback, List<int> tagIds)
	{
		WorldEntity? subscribedEntity = SubscribedEntity;
		BaseTagComponent baseTagComponent = ((subscribedEntity != null) ? ((Entity)subscribedEntity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return;
		}
		BaseTagComponent.TTagSwitchedCallback wrapper = GetWrapper(callback);
		foreach (int tagId in tagIds)
		{
			baseTagComponent.AddTagAddOrRemoveListener(tagId, wrapper);
		}
	}

	private static void UnsubscribeCallback(TTagChangedCallback callback, List<int> tagIds)
	{
		WorldEntity? subscribedEntity = SubscribedEntity;
		BaseTagComponent baseTagComponent = ((subscribedEntity != null) ? ((Entity)subscribedEntity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return;
		}
		BaseTagComponent.TTagSwitchedCallback wrapper = GetWrapper(callback);
		foreach (int tagId in tagIds)
		{
			baseTagComponent.RemoveTagAddOrRemoveListener(tagId, wrapper);
		}
	}

	private List<int> ParseTagIds(string? raw)
	{
		List<int> list = new List<int>();
		foreach (string item in ParseTagNames(raw))
		{
			list.Add(GameplayTagUtils.GetTagIdByName(item));
		}
		return list;
	}

	private TagIdRule GetRule(Condition inConditionInfo)
	{
		if (!RuleCache.TryGetValue(inConditionInfo.Id, out TagIdRule value))
		{
			value = new TagIdRule
			{
				RequireTags = ParseTagIds(inConditionInfo.GetLimitParams("RequireTags")),
				BanTags = ParseTagIds(inConditionInfo.GetLimitParams("BanTags")),
				LastReached = false
			};
			RuleCache[inConditionInfo.Id] = value;
		}
		return value;
	}

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		TagIdRule rule = GetRule(inConditionInfo);
		if (rule.RequireTags.Count == 0 && rule.BanTags.Count == 0)
		{
			return false;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return false;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		BaseTagComponent tagComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (tagComp == null)
		{
			Log.Instance.Warn((ELogModule)123, (ELogAuthor)88, "[CheckRoleStateTag]无法获取当前角色BaseTagComponent组件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		bool flag = true;
		bool flag2 = false;
		if (rule.RequireTags.Count > 0)
		{
			flag = rule.RequireTags.TrueForAll((int tagId) => tagComp.HasTag(tagId));
		}
		if (rule.BanTags.Count > 0)
		{
			flag2 = rule.BanTags.Exists((int tagId) => tagComp.HasTag(tagId));
		}
		rule.LastReached = flag2 || !flag;
		_ = rule.LastReached;
		return rule.LastReached;
	}
}
