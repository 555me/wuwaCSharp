using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEmotionBubbleConfigByName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_emotionbubbleconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/b.表情气泡/*.csv*";

	private const string TABLE = "EmotionBubbleConfig";

	private const string COMMAND = "select BinData from `EmotionBubbleConfig` where EmotionName=?";

	private const string KEY_PREFIX = "EmotionBubbleConfigByName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEmotionBubbleConfigByName()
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
			("语句", "select BinData from `EmotionBubbleConfig` where EmotionName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_emotionbubbleconfig.db", "select BinData from `EmotionBubbleConfig` where EmotionName=?");
	}

	public static EmotionBubbleConfig? GetConfig(string p0EmotionName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("EmotionBubbleConfigByName#" + p0EmotionName);
			if (configBuffer != null)
			{
				return EmotionBubbleConfig.GetRootAsEmotionBubbleConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EmotionName", (object)p0EmotionName));
		if (!ConfigCommon.BindString(HandleId, 1, p0EmotionName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		EmotionBubbleConfig rootAsEmotionBubbleConfig = EmotionBubbleConfig.GetRootAsEmotionBubbleConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("EmotionBubbleConfigByName#" + p0EmotionName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEmotionBubbleConfig;
	}
}
