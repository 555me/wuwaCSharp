using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEmotionBubbleMonsterConfigByBp : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_emotionbubblemonsterconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/g.怪物表情气泡映射/*.csv*";

	private const string TABLE = "EmotionBubbleMonsterConfig";

	private const string COMMAND = "select BinData from `EmotionBubbleMonsterConfig` where MonsterBp=?";

	private const string KEY_PREFIX = "EmotionBubbleMonsterConfigByBp";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEmotionBubbleMonsterConfigByBp()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_emotionbubblemonsterconfig.db"),
			("文件", "k.可视化编辑/c.Csv/g.怪物表情气泡映射/*.csv*"),
			("表名", "EmotionBubbleMonsterConfig"),
			("语句", "select BinData from `EmotionBubbleMonsterConfig` where MonsterBp=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_emotionbubblemonsterconfig.db", "select BinData from `EmotionBubbleMonsterConfig` where MonsterBp=?");
	}

	public static IReadOnlyList<EmotionBubbleMonsterConfig>? GetConfigList(string p0MonsterBp, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EmotionBubbleMonsterConfig> readOnlyList = (IReadOnlyList<EmotionBubbleMonsterConfig>)ConfigCommon.GetConfig("EmotionBubbleMonsterConfigByBp#" + p0MonsterBp);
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
		List<EmotionBubbleMonsterConfig> list = new List<EmotionBubbleMonsterConfig>();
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
			EmotionBubbleMonsterConfig rootAsEmotionBubbleMonsterConfig = EmotionBubbleMonsterConfig.GetRootAsEmotionBubbleMonsterConfig(new ByteBuffer(array));
			list.Add(rootAsEmotionBubbleMonsterConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EmotionBubbleMonsterConfigByBp#" + p0MonsterBp, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
