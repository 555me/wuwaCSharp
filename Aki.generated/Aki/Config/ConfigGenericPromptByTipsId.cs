using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGenericPromptByTipsId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_generic_tips.db";

	private const string FILE = "t.通用提示.xlsx";

	private const string TABLE = "GenericPrompt";

	private const string COMMAND = "select BinData from `GenericPrompt` where TipsId=?";

	private const string KEY_PREFIX = "GenericPromptByTipsId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGenericPromptByTipsId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_generic_tips.db"),
			("文件", "t.通用提示.xlsx"),
			("表名", "GenericPrompt"),
			("语句", "select BinData from `GenericPrompt` where TipsId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_generic_tips.db", "select BinData from `GenericPrompt` where TipsId=?");
	}

	public static GenericPrompt? GetConfig(string p0TipsId, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("GenericPromptByTipsId#" + p0TipsId);
			if (configBuffer != null)
			{
				return GenericPrompt.GetRootAsGenericPrompt(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TipsId", (object)p0TipsId));
		if (!ConfigCommon.BindString(HandleId, 1, p0TipsId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GenericPrompt rootAsGenericPrompt = GenericPrompt.GetRootAsGenericPrompt(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("GenericPromptByTipsId#" + p0TipsId, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGenericPrompt;
	}
}
