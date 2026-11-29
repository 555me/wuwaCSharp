using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEmotionBubbleConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_emotionbubbleconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/b.表情气泡/*.csv*";

	private const string TABLE = "EmotionBubbleConfig";

	private const string COMMAND = "select BinData from `EmotionBubbleConfig`";

	private const string KEY_PREFIX = "EmotionBubbleConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEmotionBubbleConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_emotionbubbleconfig.db"),
			("文件", "k.可视化编辑/c.Csv/b.表情气泡/*.csv*"),
			("表名", "EmotionBubbleConfig"),
			("语句", "select BinData from `EmotionBubbleConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_emotionbubbleconfig.db", "select BinData from `EmotionBubbleConfig`");
	}

	public static IReadOnlyList<EmotionBubbleConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EmotionBubbleConfig> readOnlyList = (IReadOnlyList<EmotionBubbleConfig>)ConfigCommon.GetConfig("EmotionBubbleConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EmotionBubbleConfig> list = new List<EmotionBubbleConfig>();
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
			EmotionBubbleConfig rootAsEmotionBubbleConfig = EmotionBubbleConfig.GetRootAsEmotionBubbleConfig(new ByteBuffer(array));
			list.Add(rootAsEmotionBubbleConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EmotionBubbleConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
