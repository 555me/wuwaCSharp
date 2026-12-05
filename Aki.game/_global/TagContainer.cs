using System;
using System.Collections.Generic;
using UnrealEngine;

public class TagContainer : IClear
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ETagChannel, string> channelDebugName = new Dictionary<ETagChannel, string>
	{
		[ETagChannel.Common] = "Tag",
		[ETagChannel.BattleBuff] = "Buff",
		[ETagChannel.LevelServer] = "关卡服务器",
		[ETagChannel.Anim] = "动画",
		[ETagChannel.Player] = "玩家编队",
		[ETagChannel.Frozen] = "Frozen",
		[ETagChannel.PassiveSkill] = "被动技能"
	};

	private readonly Dictionary<ETagChannel, Dictionary<int, int>> RawTags = new Dictionary<ETagChannel, Dictionary<int, int>>();

	private readonly Dictionary<int, int> ExactTags = new Dictionary<int, int>();

	private readonly Dictionary<int, int> ParentTags = new Dictionary<int, int>();

	private readonly HashSet<TAnyTagChangeCallback> AnyTagListeners = new HashSet<TAnyTagChangeCallback>();

	private readonly HashSet<TAnyTagChangeCallback> AnyExactTagListeners = new HashSet<TAnyTagChangeCallback>();

	private UBaseAbilitySystemComponent? UeContainer;

	[StaticVariableRuleIgnore]
	private static readonly Stat ModifyTagInnerStat = Stat.Create("TagContainer.ModifyTagInner", "STATGROUP_KuroBattle", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ModifyTagInnerModifyCountStat = Stat.Create("TagContainer.ModifyTagInner.ModifyCount", "STATGROUP_KuroBattle", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ModifyTagInnerUpdateUeStat = Stat.Create("TagContainer.ModifyTagInner.UpdateUe", "STATGROUP_KuroBattle", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat InvokeEventsStat = Stat.Create("TagContainer.InvokeEvents", "STATGROUP_KuroBattle", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateExactTagStat = Stat.Create("TagContainer.UpdateExactTag", "STATGROUP_KuroBattle", "");

	public IEnumerable<int> GetAllExactTags()
	{
		return ExactTags.Keys;
	}

	public IEnumerable<ETagChannel> GetAllChannels()
	{
		return RawTags.Keys;
	}

	public void BindTsTagContainer(UBaseAbilitySystemComponent? tsAbilityComponent)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UeContainer = tsAbilityComponent;
		if (tsAbilityComponent == null)
		{
			return;
		}
		foreach (int key in ExactTags.Keys)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(key);
			if (gameplayTagById.HasValue)
			{
				FGameplayTag value = gameplayTagById.Value;
				((UAbilitySystemComponent)tsAbilityComponent).UpdateTagMap(ref value, ExactTags.GetValueOrDefault(key, 0));
			}
		}
	}

	public bool Clear()
	{
		ExactTags.Clear();
		RawTags.Clear();
		ParentTags.Clear();
		AnyTagListeners.Clear();
		AnyExactTagListeners.Clear();
		UeContainer = null;
		return true;
	}

	public bool ClearObject()
	{
		return Clear();
	}

	private (int tagId, int newCount, int oldCount, bool isExact, int exactTagId)[] ModifyTagInner(int tagId, int deltaCount)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (deltaCount == 0)
		{
			return new (int, int, int, bool, int)[0];
		}
		int valueOrDefault = ExactTags.GetValueOrDefault(tagId, 0);
		int num = Math.Max(0, valueOrDefault + deltaCount);
		deltaCount = num - valueOrDefault;
		if (valueOrDefault == num)
		{
			return new (int, int, int, bool, int)[0];
		}
		if (num <= 0)
		{
			ExactTags.Remove(tagId);
		}
		else
		{
			ExactTags[tagId] = num;
		}
		int parentTag = GameplayTagUtils.GetParentTag(tagId);
		List<(int, int, int, bool, int)> list = new List<(int, int, int, bool, int)> { (tagId, num, valueOrDefault, true, tagId) };
		while (parentTag != 0)
		{
			int valueOrDefault2 = ParentTags.GetValueOrDefault(parentTag, 0);
			int valueOrDefault3 = ExactTags.GetValueOrDefault(parentTag, 0);
			int num2 = Math.Max(0, valueOrDefault2 + deltaCount);
			if (num2 <= 0)
			{
				ParentTags.Remove(parentTag);
			}
			else
			{
				ParentTags[parentTag] = num2;
			}
			list.Add((parentTag, num2 + valueOrDefault3, valueOrDefault2 + valueOrDefault3, false, tagId));
			parentTag = GameplayTagUtils.GetParentTag(parentTag);
		}
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagId);
		if (gameplayTagById.HasValue)
		{
			UBaseAbilitySystemComponent? ueContainer = UeContainer;
			if (ueContainer != null)
			{
				FGameplayTag value = gameplayTagById.Value;
				((UAbilitySystemComponent)ueContainer).UpdateTagMap(ref value, deltaCount);
			}
		}
		return list.ToArray();
	}

	private void InvokeEvents((int tagId, int newCount, int oldCount, bool isExact, int exactTagId)[]? callbackList)
	{
		if (callbackList == null || callbackList.Length == 0)
		{
			return;
		}
		for (int i = 0; i < callbackList.Length; i++)
		{
			var (tagId, newCount, oldCount, flag, exactTagId) = callbackList[i];
			TAnyTagChangeCallback[] array2;
			if (flag)
			{
				TAnyTagChangeCallback[] array = new TAnyTagChangeCallback[AnyExactTagListeners.Count];
				AnyExactTagListeners.CopyTo(array);
				array2 = array;
				foreach (TAnyTagChangeCallback tAnyTagChangeCallback in array2)
				{
					try
					{
						tAnyTagChangeCallback(tagId, newCount, oldCount, exactTagId);
					}
					catch (Exception ex)
					{
						Log.Instance.ErrorWithStack((ELogModule)29, (ELogAuthor)20, "执行Tag监听回调时出错", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					}
				}
			}
			TAnyTagChangeCallback[] array3 = new TAnyTagChangeCallback[AnyTagListeners.Count];
			AnyTagListeners.CopyTo(array3);
			array2 = array3;
			foreach (TAnyTagChangeCallback tAnyTagChangeCallback2 in array2)
			{
				try
				{
					tAnyTagChangeCallback2(tagId, newCount, oldCount, exactTagId);
				}
				catch (Exception ex2)
				{
					Log.Instance.ErrorWithStack((ELogModule)29, (ELogAuthor)20, "执行Tag监听回调时出错", ex2, new ReadOnlySpan<(string, object)>(("error", (object)ex2.Message)));
				}
			}
		}
	}

	public void AddExactTag(ETagChannel tagChannel, int tagId)
	{
		if (!RawTags.TryGetValue(tagChannel, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			RawTags[tagChannel] = value;
		}
		value[tagId] = value.GetValueOrDefault(tagId, 0) + 1;
		(int, int, int, bool, int)[] callbackList = ModifyTagInner(tagId, 1);
		InvokeEvents(callbackList);
	}

	public void RemoveTag(ETagChannel tagChannel, int tagId)
	{
		if (!RawTags.TryGetValue(tagChannel, out Dictionary<int, int> value))
		{
			return;
		}
		int valueOrDefault = value.GetValueOrDefault(tagId, 0);
		value.Remove(tagId);
		(int, int, int, bool, int)[] array = ModifyTagInner(tagId, -valueOrDefault) ?? new (int, int, int, bool, int)[0];
		if (ParentTags.GetValueOrDefault(tagId, 0) > 0)
		{
			List<int> list = new List<int>();
			foreach (int key in value.Keys)
			{
				if (GameplayTagUtils.IsChildTag(key, tagId))
				{
					list.Add(key);
				}
			}
			foreach (int item in list)
			{
				int valueOrDefault2 = value.GetValueOrDefault(item, 0);
				value.Remove(item);
				(int, int, int, bool, int)[] array2 = ModifyTagInner(item, -valueOrDefault2);
				if (array2 != null)
				{
					(int, int, int, bool, int)[] array3 = new (int, int, int, bool, int)[array.Length + array2.Length];
					array.CopyTo(array3, 0);
					array2.CopyTo(array3, array.Length);
					array = array3;
				}
			}
		}
		if (value.Count == 0)
		{
			RawTags.Remove(tagChannel);
		}
		InvokeEvents(array);
	}

	public void RemoveExactTag(ETagChannel tagChannel, int tagId)
	{
		if (RawTags.TryGetValue(tagChannel, out Dictionary<int, int> value))
		{
			int valueOrDefault = value.GetValueOrDefault(tagId, 0);
			(int, int, int, bool, int)[] callbackList = null;
			if (valueOrDefault > 0)
			{
				callbackList = ModifyTagInner(tagId, -valueOrDefault);
				value.Remove(tagId);
			}
			if (value.Count == 0)
			{
				RawTags.Remove(tagChannel);
			}
			InvokeEvents(callbackList);
		}
	}

	public void UpdateExactTag(ETagChannel tagChannel, int tagId, int deltaCount)
	{
		if (!RawTags.TryGetValue(tagChannel, out Dictionary<int, int> value))
		{
			if (deltaCount <= 0)
			{
				return;
			}
			value = new Dictionary<int, int>();
			RawTags[tagChannel] = value;
		}
		int valueOrDefault = value.GetValueOrDefault(tagId, 0);
		int num = Math.Max(0, valueOrDefault + deltaCount);
		if (num > 0)
		{
			value[tagId] = num;
		}
		else
		{
			value.Remove(tagId);
		}
		(int, int, int, bool, int)[] callbackList = ModifyTagInner(tagId, num - valueOrDefault);
		if (value.Count == 0)
		{
			RawTags.Remove(tagChannel);
		}
		InvokeEvents(callbackList);
	}

	public bool ContainsTag(int tagId)
	{
		if (!ExactTags.ContainsKey(tagId))
		{
			return ParentTags.ContainsKey(tagId);
		}
		return true;
	}

	public bool ContainsExactTag(int tagId)
	{
		return ExactTags.ContainsKey(tagId);
	}

	public int GetRawTagCount(ETagChannel channel, int tagId)
	{
		if (RawTags.TryGetValue(channel, out Dictionary<int, int> value))
		{
			return value.GetValueOrDefault(tagId, 0);
		}
		return 0;
	}

	public int GetTagCount(int tagId)
	{
		return ExactTags.GetValueOrDefault(tagId, 0) + ParentTags.GetValueOrDefault(tagId, 0);
	}

	public int GetExactTagCount(int tagId)
	{
		return ExactTags.GetValueOrDefault(tagId, 0);
	}

	public void AddAnyTagListener(TAnyTagChangeCallback listener)
	{
		AnyTagListeners.Add(listener);
	}

	public void RemoveAnyTagListener(TAnyTagChangeCallback listener)
	{
		AnyTagListeners.Remove(listener);
	}

	public void AddAnyExactTagListener(TAnyTagChangeCallback listener)
	{
		AnyExactTagListeners.Add(listener);
	}

	public void RemoveExactAnyTagListener(TAnyTagChangeCallback listener)
	{
		AnyExactTagListeners.Remove(listener);
	}

	public string GetDebugString()
	{
		string text = "汇总tag:\n";
		text += GetExactTagsDebugString();
		text += "\n\n父tag:\n";
		List<(string, int)> list = new List<(string, int)>();
		int num = 0;
		foreach (KeyValuePair<int, int> parentTag in ParentTags)
		{
			list.Add(($"{GameplayTagUtils.GetNameByTagId(parentTag.Key)} * {parentTag.Value}\n", num));
			num++;
		}
		list.Sort(((string text, int order) left, (string text, int order) right) =>
		{
			int num2 = Comparer<string>.Default.Compare(left.text, right.text);
			return (num2 == 0) ? left.order.CompareTo(right.order) : num2;
		});
		return text + string.Join("", list.ConvertAll(((string text, int order) item) => item.text));
	}

	public string GetExactTagsDebugString()
	{
		List<(string, int)> list = new List<(string, int)>();
		int num = 0;
		foreach (KeyValuePair<int, int> exactTag in ExactTags)
		{
			string text = $"{GameplayTagUtils.GetNameByTagId(exactTag.Key)} x {exactTag.Value}(";
			foreach (ETagChannel key in RawTags.Keys)
			{
				if (RawTags.TryGetValue(key, out Dictionary<int, int> value))
				{
					int valueOrDefault = value.GetValueOrDefault(exactTag.Key, 0);
					if (valueOrDefault != 0)
					{
						text += $"{channelDebugName[key]} x {valueOrDefault}";
					}
				}
			}
			list.Add((text + ")\n", num));
			num++;
		}
		list.Sort(((string text, int order) left, (string text, int order) right) =>
		{
			int num2 = Comparer<string>.Default.Compare(left.text, right.text);
			return (num2 == 0) ? left.order.CompareTo(right.order) : num2;
		});
		return string.Join("", list.ConvertAll(((string text, int order) item) => item.text));
	}

	public bool HasAnyTag(TagContainer otherContainer)
	{
		foreach (int allExactTag in otherContainer.GetAllExactTags())
		{
			if (ContainsTag(allExactTag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAllTag(TagContainer otherContainer)
	{
		foreach (int allExactTag in otherContainer.GetAllExactTags())
		{
			if (!ContainsTag(allExactTag))
			{
				return false;
			}
		}
		return true;
	}

	public bool NotHasAnyTag(TagContainer otherContainer)
	{
		foreach (int allExactTag in otherContainer.GetAllExactTags())
		{
			if (!ContainsTag(allExactTag))
			{
				return true;
			}
		}
		return false;
	}

	public bool NotHasAllTag(TagContainer otherContainer)
	{
		foreach (int allExactTag in otherContainer.GetAllExactTags())
		{
			if (ContainsTag(allExactTag))
			{
				return false;
			}
		}
		return true;
	}
}
