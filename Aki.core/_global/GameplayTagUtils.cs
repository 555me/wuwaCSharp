using System;
using System.Collections.Generic;
using UnrealEngine;

public class GameplayTagUtils : IStaticVariableResetter
{
	private static HashSet<int> ErrorIdSet;

	[StaticVariableRuleIgnore]
	private static readonly Stat Stat;

	private static Dictionary<int, Nullable> GameplayTagMap;

	static GameplayTagUtils()
	{
		Stat = global::Stat.Create("GameplayTagUtils.FnvHash");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static int GetTagIdByName(string tagName)
	{
		if (!GameplayTagDefine.EGameplayTagId.TryGetValue(tagName, out var value))
		{
			return UGASBPLibrary.FnvHash(tagName);
		}
		return value;
	}

	public static string? GetNameByTagId(int tagId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayTagById = GetGameplayTagById(tagId);
		if (!gameplayTagById.HasValue)
		{
			return null;
		}
		string text = ((object)gameplayTagById.Value.OriginalTagName()/*cast due to constrained. prefix*/).ToString();
		if (!string.IsNullOrEmpty(text) && text != "None")
		{
			return text;
		}
		FGameplayTag value = gameplayTagById.Value;
		return ((object)value.TagName/*cast due to constrained. prefix*/).ToString();
	}

	public static Nullable GetGameplayTagByName(string tagName)
	{
		return GetGameplayTagById(GetTagIdByName(tagName));
	}

	public static Nullable GetGameplayTagById(int tagId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!GameplayTagMap.TryGetValue(tagId, out var value))
		{
			value = UGASBPLibrary.GetGameplayTagFromTagHash(tagId);
			GameplayTagMap[tagId] = value;
		}
		if (!value.HasValue)
		{
			if (!ErrorIdSet.Contains(tagId))
			{
				ErrorIdSet.Add(tagId);
				Log.Instance.Error((ELogModule)23, (ELogAuthor)37, "TagId对应的GameplayTag不存在，请检查GameplayTag设置", ("TagId", (object)tagId));
			}
			return null;
		}
		return value;
	}

	public static int GetParentTag(int tag)
	{
		return GameplayTagDefine.ParentTagIdMap.GetValueOrDefault(tag, 0);
	}

	public static bool IsChildTag(int tagA, int tagB)
	{
		if (tagA == tagB)
		{
			return true;
		}
		IReadOnlyDictionary<int, int> parentTagIdMap = GameplayTagDefine.ParentTagIdMap;
		int key = tagA;
		int value;
		while (parentTagIdMap.TryGetValue(key, out value))
		{
			if (value == tagB)
			{
				return true;
			}
			key = value;
		}
		return false;
	}

	public static bool Contains(IEnumerable<int>? tagContainer, int tag)
	{
		if (tagContainer == null)
		{
			return false;
		}
		foreach (int item in tagContainer)
		{
			if (IsChildTag(tag, item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsExact(IEnumerable<int>? tagContainer, int tag)
	{
		if (tagContainer == null)
		{
			return false;
		}
		foreach (int item in tagContainer)
		{
			if (item == tag)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAll(IEnumerable<int>? tagContainerA, IEnumerable<int>? tagContainerB)
	{
		if (tagContainerB == null)
		{
			return true;
		}
		foreach (int item in tagContainerB)
		{
			if (!Contains(tagContainerA, item))
			{
				return false;
			}
		}
		return true;
	}

	public static bool HasAny(IEnumerable<int>? tagContainerA, IEnumerable<int>? tagContainerB)
	{
		if (tagContainerB == null)
		{
			return false;
		}
		foreach (int item in tagContainerB)
		{
			if (Contains(tagContainerA, item))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> ConvertFromUeContainer(FGameplayTagContainer? ueContainer)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)ueContainer == (UnrealScriptStructProxy)null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		int num = ueContainer.GameplayTags.Num();
		for (int i = 0; i < num; i++)
		{
			list.Add(ueContainer.GameplayTags.Get(i).TagId());
		}
		return list;
	}

	public static bool IsValidTag(Nullable gameplayTag)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!gameplayTag.HasValue)
		{
			return false;
		}
		return gameplayTag.Value.TagName != FName.NAME_None;
	}

	public static void CreateStaticDefaultValue()
	{
		ErrorIdSet = new HashSet<int>();
		GameplayTagMap = new Dictionary<int, Nullable>();
	}

	public static void ResetStaticDefaultValue()
	{
		ErrorIdSet = null;
		GameplayTagMap = null;
	}

	public static IList<int> GameplayTagsToTagIds(TArray<FGameplayTag> tags)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (tags.Num() > 0)
		{
			for (int i = 0; i < tags.Num(); i++)
			{
				list.Add(tags.Get(i).TagId());
			}
		}
		return list;
	}

	public static IList<string> GameplayTagsToTagNames(TArray<FGameplayTag> tags)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		if (tags.Num() > 0)
		{
			for (int i = 0; i < tags.Num(); i++)
			{
				FGameplayTag val = tags.Get(i);
				list.Add(((object)val.TagName/*cast due to constrained. prefix*/).ToString());
			}
		}
		return list;
	}
}
