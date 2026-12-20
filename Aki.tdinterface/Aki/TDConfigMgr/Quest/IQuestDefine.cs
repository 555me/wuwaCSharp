using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public static class IQuestDefine
{
	public static readonly IReadOnlyDictionary<string, Dictionary<string, string>> combatStateConfig = new Dictionary<string, Dictionary<string, string>>
	{
		["无冠者"] = new Dictionary<string, string>
		{
			["濒死"] = "怪物.MB1Wuguanzhe00601.濒死触发",
			["二阶段"] = "怪物.MB1Wuguanzhe00601.转二阶段镜头",
			["三阶段"] = "怪物.MB1Wuguanzhe00601.转三阶段镜头"
		},
		["路迟"] = new Dictionary<string, string> { ["半血演出"] = "怪物.common.状态标识.可以表演" },
		["控物"] = new Dictionary<string, string> { ["被控中"] = "关卡.Common.属性.被控中" }
	};

	public static readonly IReadOnlyDictionary<string, string> questSubTypeCnMapper = new Dictionary<string, string> { ["[EQuestSubType.DangoActivity]"] = "2.3团子活动任务" };

	public static readonly IReadOnlyDictionary<string, string> questTypeCNMapper = new Dictionary<string, string>
	{
		["[EQuest.Test]"] = "测试",
		["[EQuest.Main]"] = "主线",
		["[EQuest.Branch]"] = "支线",
		["[EQuest.Role]"] = "角色",
		["[EQuest.Daily]"] = "日常",
		["[EQuest.Guide]"] = "引导",
		["[EQuest.POI]"] = "POI",
		["[EQuest.Activity]"] = "活动",
		["[EQuest.Hidden]"] = "隐藏任务",
		["[EQuest.DangoActivity]"] = "2.3团子活动",
		["[EQuest.SpringFestivalInvitation]"] = "3.1春节邀约",
		["[EQuest.Recall]"] = "回顾",
		["[EQuest.Linkage]"] = "联动任务",
		["[EQuest.POI2]"] = "奇谭任务"
	};

	public static readonly IReadOnlyDictionary<string, string> questRegionCNMapper = new Dictionary<string, string>
	{
		["[EQuestRegion.RegionTest]"] = "测试",
		["[EQuestRegion.Region1]"] = "云陵谷",
		["[EQuestRegion.Region2]"] = "中曲台地",
		["[EQuestRegion.Region3]"] = "荒石高地",
		["[EQuestRegion.Region4]"] = "遗落原乡",
		["[EQuestRegion.Region5]"] = "无光之森",
		["[EQuestRegion.Region6]"] = "天城城区",
		["[EQuestRegion.Region7]"] = "旧城遗址",
		["[EQuestRegion.Region8]"] = "虎口山脉",
		["[EQuestRegion.Region9]"] = "怨鸟泽",
		["[EQuestRegion.Region10]"] = "北落野",
		["[EQuestRegion.Region11]"] = "黑海岸",
		["[EQuestRegion.Region12]"] = "乘霄山",
		["[EQuestRegion.Region13]"] = "帕尔米罗墓岛",
		["[EQuestRegion.Region14]"] = "拉古那城",
		["[EQuestRegion.Region15]"] = "扶风水畔",
		["[EQuestRegion.Region16]"] = "声骸猎场",
		["[EQuestRegion.Region17]"] = "槲生半岛",
		["[EQuestRegion.Region18]"] = "氤柔水境",
		["[EQuestRegion.Region19]"] = "狄萨莱海脊",
		["[EQuestRegion.Region20]"] = "埃弗拉德金库",
		["[EQuestRegion.Region21]"] = "黎乔利群岛",
		["[EQuestRegion.Region22]"] = "归墟港市",
		["[EQuestRegion.Region23]"] = "阿维纽林",
		["[EQuestRegion.Region24]"] = "七丘",
		["[EQuestRegion.Region25]"] = "隐海试验场",
		["[EQuestRegion.Region26]"] = "拉海洛",
		["[EQuestRegion.Region27]"] = "无尽宴会",
		["[EQuestRegion.Region28]"] = "玄方地界",
		["[EQuestRegion.Region29]"] = "新联邦"
	};
}
