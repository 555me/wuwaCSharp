using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEmotionBubbleMonsterConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_emotionbubblemonsterconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/g.怪物表情气泡映射/*.csv*";

	private const string TABLE = "EmotionBubbleMonsterConfig";

	private const string COMMAND = "select BinData from `EmotionBubbleMonsterConfig`";

	private const string KEY_PREFIX = "EmotionBubbleMonsterConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEmotionBubbleMonsterConfigAll()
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
			("语句", "select BinData from `EmotionBubbleMonsterConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_emotionbubblemonsterconfig.db", "select BinData from `EmotionBubbleMonsterConfig`");
	}

	public static IReadOnlyList<EmotionBubbleMonsterConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EmotionBubbleMonsterConfig> readOnlyList = (IReadOnlyList<EmotionBubbleMonsterConfig>)ConfigCommon.GetConfig("EmotionBubbleMonsterConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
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
			ConfigCommon.SaveConfig("EmotionBubbleMonsterConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
