using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRedDotByRelativeName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_reddot.db";

	private const string FILE = "h.红点.xlsx";

	private const string TABLE = "RedDot";

	private const string COMMAND = "select BinData from `RedDot` where RelativeName IS NOT NULL";

	private const string KEY_PREFIX = "RedDotByRelativeName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRedDotByRelativeName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_reddot.db"),
			("文件", "h.红点.xlsx"),
			("表名", "RedDot"),
			("语句", "select BinData from `RedDot` where RelativeName IS NOT NULL")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_reddot.db", "select BinData from `RedDot` where RelativeName IS NOT NULL");
	}

	public static IReadOnlyList<RedDot>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RedDot> readOnlyList = (IReadOnlyList<RedDot>)ConfigCommon.GetConfig("RedDotByRelativeName");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RedDot> list = new List<RedDot>();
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
			RedDot rootAsRedDot = RedDot.GetRootAsRedDot(new ByteBuffer(array));
			list.Add(rootAsRedDot);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RedDotByRelativeName", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
