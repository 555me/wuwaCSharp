using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.NewWorld.MechaScore;

public sealed class MechaScoreMultiplierTracker
{
	private readonly HashSet<int> ActiveTagIds = new HashSet<int>();

	private readonly Dictionary<int, float> MultiplierByTagId = new Dictionary<int, float>();

	private readonly Dictionary<int, string> TagNameByTagId = new Dictionary<int, string>();

	public float CurrentMultiplier { get; private set; } = 1f;

	public int OwnerTagId { get; private set; }

	public IReadOnlyCollection<int> RegisteredTagIds => MultiplierByTagId.Keys;

	public int RegisterFromTable()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaScoreMultiplierConfig> configList = ConfigMechaScoreMultiplierConfigAll.GetConfigList(true);
		if (configList == null || configList.Count <= 0)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:倍率表无任何配置,倍率将恒为默认值", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		foreach (MechaScoreMultiplierConfig item in configList)
		{
			RegisterConfig(item);
		}
		return MultiplierByTagId.Count;
	}

	private void RegisterConfig(MechaScoreMultiplierConfig config)
	{
		string tagName = config.TagName;
		if (string.IsNullOrEmpty(tagName))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:倍率表存在未配 TagName 的行,已跳过", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!GameplayTagDefine.EGameplayTagId.TryGetValue(tagName, out var value))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:倍率 TagName 无法解析,已跳过该倍率", new ReadOnlySpan<(string, object)>(("TagName", (object)tagName)));
			return;
		}
		float scoreMultiplier = config.ScoreMultiplier;
		if (!float.IsFinite(scoreMultiplier) || scoreMultiplier <= 0f || scoreMultiplier > 10f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("TagName", tagName);
			buffer[1] = ("倍率", scoreMultiplier);
			buffer[2] = ("倍率上限", 10f);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:倍率配置值非法,已跳过该倍率", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!MultiplierByTagId.TryAdd(value, scoreMultiplier))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:倍率表存在重复 TagName,已跳过后者", new ReadOnlySpan<(string, object)>(("TagName", (object)tagName)));
		}
		else
		{
			TagNameByTagId[value] = tagName;
		}
	}

	public bool OnTagSwitched(int tagId, bool tagExist)
	{
		if (!MultiplierByTagId.TryGetValue(tagId, out var value))
		{
			return false;
		}
		if (!tagExist)
		{
			return OnTagRemoved(tagId);
		}
		return OnTagAdded(tagId, value);
	}

	public bool InitFromSnapshot(Func<int, bool> hasTagPredicate)
	{
		ActiveTagIds.Clear();
		foreach (KeyValuePair<int, float> item in NoLinq.Where<KeyValuePair<int, float>>((IEnumerable<KeyValuePair<int, float>>)MultiplierByTagId, (Func<KeyValuePair<int, float>, bool>)((KeyValuePair<int, float> pair) => hasTagPredicate(pair.Key))))
		{
			ActiveTagIds.Add(item.Key);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("TagName", TagNameByTagId.GetValueOrDefault(item.Key, string.Empty));
			buffer[1] = ("TagId", item.Key);
			buffer[2] = ("被忽略的倍率", item.Value);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:系统开启时玩家已持有倍率Tag,已忽略该倍率(倍率应由玩法过程中的buff产生)", (ReadOnlySpan<(string, object)>)buffer);
		}
		bool flag = !IsNearlyEqual(1f, CurrentMultiplier);
		CurrentMultiplier = 1f;
		OwnerTagId = 0;
		if (flag)
		{
			EmitMultiplierChanged();
		}
		return flag;
	}

	public void Reset()
	{
		ActiveTagIds.Clear();
		CurrentMultiplier = 1f;
		OwnerTagId = 0;
	}

	public void Clear()
	{
		MultiplierByTagId.Clear();
		TagNameByTagId.Clear();
		Reset();
	}

	private bool OnTagAdded(int tagId, float multiplier)
	{
		if (!ActiveTagIds.Add(tagId))
		{
			return false;
		}
		if (multiplier <= CurrentMultiplier)
		{
			return false;
		}
		CurrentMultiplier = multiplier;
		OwnerTagId = tagId;
		EmitMultiplierChanged();
		return true;
	}

	private bool OnTagRemoved(int tagId)
	{
		if (!ActiveTagIds.Remove(tagId))
		{
			return false;
		}
		if (tagId != OwnerTagId)
		{
			return false;
		}
		CurrentMultiplier = 1f;
		OwnerTagId = 0;
		EmitMultiplierChanged();
		return true;
	}

	private void EmitMultiplierChanged()
	{
		EventSystem.Instance.Emit(EEventName.OnMechaScoreMultiplierChange, CurrentMultiplier);
	}

	private static bool IsNearlyEqual(float a, float b)
	{
		return MathF.Abs(a - b) < 0.0001f;
	}
}
