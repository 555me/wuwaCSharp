using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.NewWorld.MechaScore;

public sealed class MechaScoreConfigCache
{
	public readonly Dictionary<int, MechaScoreRule> AllRulesByScoreId = new Dictionary<int, MechaScoreRule>();

	public readonly Dictionary<int, MechaScoreRule> MechanismRulesByScoreId = new Dictionary<int, MechaScoreRule>();

	public readonly Dictionary<int, MechaScoreRule> StuntRulesByFrameEventId = new Dictionary<int, MechaScoreRule>();

	public readonly Dictionary<int, List<MechaScoreRule>> TagRulesByTagId = new Dictionary<int, List<MechaScoreRule>>();

	public int RequestedGroupId { get; private set; }

	public int EffectiveGroupId { get; private set; }

	public bool Build(int scoreGroupId)
	{
		Clear();
		RequestedGroupId = scoreGroupId;
		int num = scoreGroupId;
		int num2 = LoadGroup(num);
		if (num2 <= 0 && scoreGroupId != 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("请求组Id", scoreGroupId);
			buffer[1] = ("回退组Id", 1);
			instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:计分组无配置,回退到默认组", (ReadOnlySpan<(string, object)>)buffer);
			num = 1;
			Clear();
			RequestedGroupId = scoreGroupId;
			num2 = LoadGroup(num);
		}
		if (num2 <= 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:计分组无任何配置,系统无法开启", new ReadOnlySpan<(string, object)>(("请求组Id", (object)scoreGroupId)));
			Clear();
			return false;
		}
		EffectiveGroupId = num;
		return true;
	}

	public void Clear()
	{
		StuntRulesByFrameEventId.Clear();
		TagRulesByTagId.Clear();
		MechanismRulesByScoreId.Clear();
		AllRulesByScoreId.Clear();
		RequestedGroupId = 0;
		EffectiveGroupId = 0;
	}

	public MechaScoreRule? GetRule(int scoreId)
	{
		return AllRulesByScoreId.GetValueOrDefault(scoreId);
	}

	private int LoadGroup(int groupId)
	{
		LoadEventType(groupId, EMechaScoreEventType.StuntFrameEvent);
		LoadEventType(groupId, EMechaScoreEventType.TagDetection);
		LoadEventType(groupId, EMechaScoreEventType.MechanismState);
		return AllRulesByScoreId.Count;
	}

	private void LoadEventType(int groupId, EMechaScoreEventType eventType)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaScoreConfig> configList = ConfigMechaScoreConfigByGroupIdAndEventType.GetConfigList(groupId, (int)eventType, true);
		if (configList == null)
		{
			return;
		}
		foreach (MechaScoreConfig item in configList)
		{
			AddRule(item);
		}
	}

	private void AddRule(MechaScoreConfig config)
	{
		int id = config.Id;
		if (id == 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:配置表存在 Id 为 0 的行,已跳过", new ReadOnlySpan<(string, object)>(("组Id", (object)config.GroupId)));
			return;
		}
		EMechaScoreEventType scoreEventType = (EMechaScoreEventType)config.ScoreEventType;
		if ((uint)(scoreEventType - 1) > 2u)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ScoreId", id);
			buffer[1] = ("ScoreEventType", config.ScoreEventType);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:配置行的计分事件类型无效,已跳过", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (config.ScoreValue <= 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("ScoreId", id);
			buffer2[1] = ("ScoreValue", config.ScoreValue);
			instance2.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:配置行的基础分非正,已跳过", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		if (AllRulesByScoreId.ContainsKey(id))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:配置表存在重复 ScoreId,已跳过后者", new ReadOnlySpan<(string, object)>(("ScoreId", (object)id)));
			return;
		}
		MechaScoreRule mechaScoreRule = new MechaScoreRule
		{
			ScoreId = id,
			GroupId = config.GroupId,
			ReportGroupId = RequestedGroupId,
			EventType = scoreEventType,
			FrameEventType = (EMechaScoreFrameEventType)config.FrameEventType,
			FrameEventId = config.FrameEventId,
			TagName = config.TagName,
			TagScoreType = (EMechaScoreTagScoreType)config.TagScoreType,
			TriggerIntervalMs = config.TriggerInterval,
			ScoreValue = config.ScoreValue,
			UiStyleType = config.UiStyleType
		};
		ResolveUiStyle(mechaScoreRule);
		if (scoreEventType switch
		{
			EMechaScoreEventType.StuntFrameEvent => AddStuntRule(mechaScoreRule), 
			EMechaScoreEventType.TagDetection => AddTagRule(mechaScoreRule), 
			EMechaScoreEventType.MechanismState => AddMechanismRule(mechaScoreRule), 
			_ => false, 
		})
		{
			AllRulesByScoreId[id] = mechaScoreRule;
		}
	}

	private static void ResolveUiStyle(MechaScoreRule rule)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		if (rule.UiStyleType <= 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:配置行未配置 UiStyleType,得分文本与音效表现缺失", new ReadOnlySpan<(string, object)>(("ScoreId", (object)rule.ScoreId)));
			return;
		}
		Nullable config = ConfigMechaScoreUiStyleConfigByUiStyleType.GetConfig(rule.UiStyleType, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ScoreId", rule.ScoreId);
			buffer[1] = ("UiStyleType", rule.UiStyleType);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:UiStyleType 无对应表现配置,得分文本与音效表现缺失", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			MechaScoreUiStyleConfig value = config.Value;
			rule.Tid = value.Tid;
			value = config.Value;
			rule.WwiseEventName = value.WwiseEventName;
			rule.ScoreItemStyleType = ResolveScoreItemStyleType(config.Value, rule.ScoreId);
			rule.StyleUpgradeThreshold = ResolveStyleUpgradeThreshold(config.Value, rule.ScoreId);
		}
	}

	private static int ResolveScoreItemStyleType(MechaScoreUiStyleConfig uiStyle, int scoreId)
	{
		int scoreItemStyleType = uiStyle.ScoreItemStyleType;
		if (scoreItemStyleType >= 0 && scoreItemStyleType <= 2)
		{
			return scoreItemStyleType;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ScoreId", scoreId);
		buffer[1] = ("ScoreItemStyleType", scoreItemStyleType);
		instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:ScoreItemStyleType 越界,已回退到 0", (ReadOnlySpan<(string, object)>)buffer);
		return 0;
	}

	private static int[] ResolveStyleUpgradeThreshold(MechaScoreUiStyleConfig uiStyle, int scoreId)
	{
		int[] styleUpgradeThresholdArray = uiStyle.GetStyleUpgradeThresholdArray();
		if (styleUpgradeThresholdArray.Length == 0)
		{
			return Array.Empty<int>();
		}
		List<int> list = new List<int>(2);
		int[] array = styleUpgradeThresholdArray;
		foreach (int num in array)
		{
			if (list.Count >= 2)
			{
				break;
			}
			if (num < 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ScoreId", scoreId);
				buffer[1] = ("Threshold", num);
				instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:升档阈值为负,已丢弃该项", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			if (list.Count > 0)
			{
				if (num <= list[list.Count - 1])
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("ScoreId", scoreId);
					buffer2[1] = ("Threshold", num);
					instance2.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:升档阈值非严格递增,已丢弃该项", (ReadOnlySpan<(string, object)>)buffer2);
					continue;
				}
			}
			list.Add(num);
		}
		return list.ToArray();
	}

	private bool AddStuntRule(MechaScoreRule rule)
	{
		if (rule.FrameEventId <= 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:特技帧事件规则未配置 FrameEventId,已跳过该检测", new ReadOnlySpan<(string, object)>(("ScoreId", (object)rule.ScoreId)));
			return false;
		}
		if (!StuntRulesByFrameEventId.TryAdd(rule.FrameEventId, rule))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ScoreId", rule.ScoreId);
			buffer[1] = ("FrameEventId", rule.FrameEventId);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:同一 FrameEventId 配置了多条特技规则,已跳过后者", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private bool AddTagRule(MechaScoreRule rule)
	{
		if (string.IsNullOrEmpty(rule.TagName))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:Tag检测规则未配置 TagName,已跳过该检测", new ReadOnlySpan<(string, object)>(("ScoreId", (object)rule.ScoreId)));
			return false;
		}
		if (!GameplayTagDefine.EGameplayTagId.TryGetValue(rule.TagName, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ScoreId", rule.ScoreId);
			buffer[1] = ("TagName", rule.TagName);
			instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:TagName 无法解析,已跳过该检测", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (rule.TagScoreType == EMechaScoreTagScoreType.Invalid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("ScoreId", rule.ScoreId);
			buffer2[1] = ("TagName", rule.TagName);
			instance2.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:Tag检测规则的加分类型无效,已跳过该检测", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (rule != null && rule.TagScoreType == EMechaScoreTagScoreType.Continuous && rule.TriggerIntervalMs < 100)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("ScoreId", rule.ScoreId);
			buffer3[1] = ("配置间隔", rule.TriggerIntervalMs);
			buffer3[2] = ("下限", 100);
			instance3.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:持续型Tag的触发间隔过小,已钳制到下限", (ReadOnlySpan<(string, object)>)buffer3);
			rule.TriggerIntervalMs = 100;
		}
		rule.TagId = value;
		if (!TagRulesByTagId.TryGetValue(value, out List<MechaScoreRule> value2))
		{
			value2 = new List<MechaScoreRule>();
			TagRulesByTagId[value] = value2;
		}
		value2.Add(rule);
		return true;
	}

	private bool AddMechanismRule(MechaScoreRule rule)
	{
		MechanismRulesByScoreId[rule.ScoreId] = rule;
		return true;
	}
}
