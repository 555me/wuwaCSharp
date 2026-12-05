using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEmotionBubbleAnimalConfigByBp : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_emotionbubbleanimalconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/d.动物表情气泡映射/*.csv*";

	private const string TABLE = "EmotionBubbleAnimalConfig";

	private const string COMMAND = "select BinData from `EmotionBubbleAnimalConfig` where MonsterBp=?";

	private const string KEY_PREFIX = "EmotionBubbleAnimalConfigByBp";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEmotionBubbleAnimalConfigByBp()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_emotionbubbleanimalconfig.db"),
			("文件", "k.可视化编辑/c.Csv/d.动物表情气泡映射/*.csv*"),
			("表名", "EmotionBubbleAnimalConfig"),
			("语句", "select BinData from `EmotionBubbleAnimalConfig` where MonsterBp=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_emotionbubbleanimalconfig.db", "select BinData from `EmotionBubbleAnimalConfig` where MonsterBp=?");
	}

	public static IReadOnlyList<EmotionBubbleAnimalConfig>? GetConfigList(string p0MonsterBp, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EmotionBubbleAnimalConfig> readOnlyList = (IReadOnlyList<EmotionBubbleAnimalConfig>)ConfigCommon.GetConfig("EmotionBubbleAnimalConfigByBp#" + p0MonsterBp);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MonsterBp", (object)p0MonsterBp));
		if (!ConfigCommon.BindString(HandleId, 1, p0MonsterBp, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<EmotionBubbleAnimalConfig> list = new List<EmotionBubbleAnimalConfig>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			EmotionBubbleAnimalConfig rootAsEmotionBubbleAnimalConfig = EmotionBubbleAnimalConfig.GetRootAsEmotionBubbleAnimalConfig(new ByteBuffer(array));
			list.Add(rootAsEmotionBubbleAnimalConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EmotionBubbleAnimalConfigByBp#" + p0MonsterBp, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
