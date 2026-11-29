using System;
using System.Collections.Generic;
using UnrealEngine;

public class UiModelTagConditionWatcher
{
	private readonly UiModelTagComponent? TagComponent;

	private readonly Action OnConditionChanged;

	private readonly Dictionary<int, Dictionary<int, bool>> DisplayTagMap = new Dictionary<int, Dictionary<int, bool>>();

	private readonly Dictionary<int, Dictionary<int, bool>> HideTagMap = new Dictionary<int, Dictionary<int, bool>>();

	private readonly Dictionary<int, int> ListenerRefCount = new Dictionary<int, int>();

	private int NextHandle = 1;

	public UiModelTagConditionWatcher(UiModelTagComponent? tagComponent, Action onConditionChanged)
	{
		TagComponent = tagComponent;
		OnConditionChanged = onConditionChanged;
	}

	public int Register(FGameplayTagContainer displayTags, FGameplayTagContainer hideTags)
	{
		int num = NextHandle++;
		if (TagComponent == null)
		{
			return num;
		}
		DisplayTagMap[num] = BuildTagStateMap(displayTags);
		HideTagMap[num] = BuildTagStateMap(hideTags);
		return num;
	}

	public void Unregister(int handle)
	{
		ReleaseTagStateMap(DisplayTagMap, handle);
		ReleaseTagStateMap(HideTagMap, handle);
	}

	public void Clear()
	{
		if (TagComponent != null)
		{
			foreach (int key in ListenerRefCount.Keys)
			{
				TagComponent.RemoveTagListener(key, OnTagChanged);
			}
		}
		ListenerRefCount.Clear();
		DisplayTagMap.Clear();
		HideTagMap.Clear();
	}

	public bool IsConditionMet(int handle)
	{
		DisplayTagMap.TryGetValue(handle, out Dictionary<int, bool> value);
		HideTagMap.TryGetValue(handle, out Dictionary<int, bool> value2);
		if (HasAnyTag(value, defaultValue: true))
		{
			return !HasAnyTag(value2, defaultValue: false);
		}
		return false;
	}

	private Dictionary<int, bool> BuildTagStateMap(FGameplayTagContainer container)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		TArray<FGameplayTag> gameplayTags = container.GameplayTags;
		for (int i = 0; i < gameplayTags.Num(); i++)
		{
			int num = GameplayTagExtensions.TagId(gameplayTags.Get(i));
			if (num != 0 && !dictionary.ContainsKey(num))
			{
				dictionary[num] = TagComponent.ContainsTagById(num);
				ListenerRefCount.TryGetValue(num, out var value);
				if (value == 0)
				{
					TagComponent.AddTagListener(num, OnTagChanged);
				}
				ListenerRefCount[num] = value + 1;
			}
		}
		return dictionary;
	}

	private void ReleaseTagStateMap(Dictionary<int, Dictionary<int, bool>> tagMap, int handle)
	{
		if (!tagMap.TryGetValue(handle, out Dictionary<int, bool> value))
		{
			return;
		}
		tagMap.Remove(handle);
		if (TagComponent == null)
		{
			return;
		}
		foreach (int key in value.Keys)
		{
			ListenerRefCount.TryGetValue(key, out var value2);
			if (value2 <= 1)
			{
				TagComponent.RemoveTagListener(key, OnTagChanged);
				ListenerRefCount.Remove(key);
			}
			else
			{
				ListenerRefCount[key] = value2 - 1;
			}
		}
	}

	private void OnTagChanged(int tagId, bool tagExist, params object[] _)
	{
		RefreshTagState(DisplayTagMap, tagId, tagExist);
		RefreshTagState(HideTagMap, tagId, tagExist);
		OnConditionChanged();
	}

	private static void RefreshTagState(Dictionary<int, Dictionary<int, bool>> tagMap, int tagId, bool tagExist)
	{
		foreach (Dictionary<int, bool> value in tagMap.Values)
		{
			if (value.ContainsKey(tagId))
			{
				value[tagId] = tagExist;
			}
		}
	}

	private static bool HasAnyTag(Dictionary<int, bool>? stateMap, bool defaultValue)
	{
		if (stateMap == null || stateMap.Count == 0)
		{
			return defaultValue;
		}
		foreach (bool value in stateMap.Values)
		{
			if (value)
			{
				return true;
			}
		}
		return false;
	}
}
