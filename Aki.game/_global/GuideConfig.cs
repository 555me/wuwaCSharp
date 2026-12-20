using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

[Config(0)]
public class GuideConfig : ConfigBase
{
	public bool GmMuteTutorial;

	public readonly Dictionary<EInputControllerMainType, int> inputControllerType2IndexInConfig = new Dictionary<EInputControllerMainType, int>
	{
		{
			(EInputControllerMainType)1,
			0
		},
		{
			(EInputControllerMainType)2,
			1
		},
		{
			(EInputControllerMainType)3,
			2
		}
	};

	public readonly string TabTag = "tab";

	public readonly string SlotTag = "slot";

	private IReadOnlySet<string>? GuidePopupIgnoreViews;

	private static GuideConfig? _Instance;

	public static GuideConfig Instance => _Instance;

	protected override bool OnInit()
	{
		GuidePopupIgnoreViews = null;
		return true;
	}

	public IReadOnlySet<string> GetGuidePopupIgnoreViews()
	{
		return GuidePopupIgnoreViews ?? (GuidePopupIgnoreViews = new HashSet<string>(ConfigCommonParamById.GetStringArrayConfig("GuidePopupIgnoreViews") ?? Array.Empty<string>()));
	}

	public IReadOnlyList<GuideTutorial>? GetAllTutorial()
	{
		return ConfigGuideTutorialAll.GetConfigList(true);
	}

	public Nullable GetStep(int stepId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuideStepById.GetConfig(stepId, true).Value;
	}

	public Nullable TryGetStep(int stepId)
	{
		return ConfigGuideStepById.GetConfig(stepId, true);
	}

	public List<int> FilterStepIdsForCurrentController(IReadOnlyList<int> stepIds)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return FilterStepIdsByController(stepIds, Info.Instance.InputControllerMainType);
	}

	public List<int> FilterStepIdsByController(IReadOnlyList<int> stepIds, EInputControllerMainType controllerType)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (stepIds == null || stepIds.Count == 0 || !inputControllerType2IndexInConfig.TryGetValue(controllerType, out var value))
		{
			return list;
		}
		for (int i = 0; i < stepIds.Count; i++)
		{
			Nullable val = TryGetStep(stepIds[i]);
			if (val.HasValue)
			{
				GuideStep value2 = val.Value;
				string controller = value2.Controller;
				if (!string.IsNullOrEmpty(controller) && value < controller.Length && controller[value] == 'T')
				{
					list.Add(stepIds[i]);
				}
			}
		}
		return list;
	}

	public Nullable GetGuideTutorialPage(int pageId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuideTutorialPageById.GetConfig(pageId, true).Value;
	}

	public int[] GetGuideTutorialPageIds(int stepId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GuideTutorial value = GetGuideTutorial(stepId).Value;
		int pageReplaceConditionGroupId = value.PageReplaceConditionGroupId;
		if (pageReplaceConditionGroupId > 0)
		{
			if (!LevelGeneralController.Instance.CheckCondition(pageReplaceConditionGroupId.ToString(), null, true))
			{
				return value.PageId();
			}
			return value.ReplacePageId();
		}
		return value.PageId();
	}

	public Nullable GetGuideTutorial(int stepId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuideTutorialById.GetConfig(stepId, true).Value;
	}

	public Nullable GetGuideFocus(int stepId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuideFocusNewByGuideId.GetConfig(stepId, true).Value;
	}

	public Nullable GetGuideTips(int stepId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuideTipsByGuideId.GetConfig(stepId, true).Value;
	}

	public string GetGuideText(string textId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(textId, (string)null) ?? "";
	}

	public Nullable GetGuideDungeonSet(string setId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigGuideDungeonSetDefineByStrId.GetConfig(setId, true).Value;
	}

	public IReadOnlyList<int>? GetGuideTopMiddleOffset()
	{
		return ConfigCommonParamById.GetIntArrayConfig("guide_top_middle_offset");
	}

	public IReadOnlyList<GuideGroup>? GetAllGroup()
	{
		return ConfigGuideGroupAll.GetConfigList(true);
	}

	public Nullable GetGroup(int groupId)
	{
		if (groupId <= 0)
		{
			return null;
		}
		return ConfigGuideGroupById.GetConfig(groupId, true);
	}

	public int[] GetOrderedStepIdsOfGroup(int groupId, EInputControllerMainType controllerType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		Nullable val = GetGroup(groupId);
		if (val.HasValue && inputControllerType2IndexInConfig.TryGetValue(controllerType, out var value))
		{
			GuideGroup value2 = val.Value;
			int[] array = value2.Step();
			foreach (int num in array)
			{
				GuideStep value3 = GetStep(num).Value;
				if (value3.Controller[value] == 'T')
				{
					list.Add(num);
				}
			}
		}
		return list.ToArray();
	}

	public HashSet<int> GetLimitRepeatStepSetOfGroup(int groupId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		Nullable val = GetGroup(groupId);
		if (val.HasValue)
		{
			GuideGroup value = val.Value;
			int[] array = value.LimitRepeat();
			foreach (int item in array)
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	public HashSet<int>? GetBreakExcludeStepIdSetOfGroup(int groupId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GetGroup(groupId);
		if (val.HasValue)
		{
			GuideGroup value = val.Value;
			if (value.PriorityBreakExcludeLength != 0)
			{
				HashSet<int> hashSet = new HashSet<int>();
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = val.Value;
					if (num2 >= value.PriorityBreakExcludeLength)
					{
						break;
					}
					value = val.Value;
					hashSet.Add(value.PriorityBreakExclude(num));
					num++;
				}
				return hashSet;
			}
		}
		return null;
	}

	public FVectorDouble GetGuideFocusCenterTextPos()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("GuideFocusTextOffsetY").GetValueOrDefault();
		return new FVectorDouble(0.0, 0.0, (double)valueOrDefault);
	}

	public static GuideConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new GuideConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuideConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
