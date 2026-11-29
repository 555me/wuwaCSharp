using System;
using Aki.Common.Proxy;

namespace Aki.Config;

public static class ConfigDefine
{
	public static string? GetLangLocalText(string tableName, int textKey)
	{
		switch (tableName)
		{
		case "AvgLocationChange":
			return ConfigAvgLocationChangeLang.GetLocalText(textKey);
		case "CustomSequence":
			return ConfigCustomSequenceLang.GetLocalText(textKey);
		case "FlowText":
			return ConfigFlowTextLang.GetLocalText(textKey);
		case "HotPatchText":
			return ConfigHotPatchTextLang.GetLocalText(textKey);
		case "MonsterDisplay":
			return ConfigMonsterDisplayLang.GetLocalText(textKey);
		case "MultiText":
			return ConfigMultiTextLang.GetLocalText(textKey);
		case "OccupationConfig":
			return ConfigOccupationConfigLang.GetLocalText(textKey);
		case "Speaker":
			return ConfigSpeakerLang.GetLocalText(textKey);
		case "SubtitleText":
			return ConfigSubtitleTextLang.GetLocalText(textKey);
		case "CommonParam":
			return ConfigCommonParamLang.GetLocalText(textKey);
		default:
		{
			ILog instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("表名", tableName);
			buffer[1] = ("文本Key", textKey);
			instance.Error((ELogModule)13, (ELogAuthor)64, "查询多语言配置失败, 没有被定义的表!", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		}
	}
}
