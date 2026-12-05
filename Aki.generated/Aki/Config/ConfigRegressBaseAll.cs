using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRegressBaseAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_regressactivity.db";

	private const string FILE = "h.回流活动(新).xlsx";

	private const string TABLE = "RegressBase";

	private const string COMMAND = "select BinData from `RegressBase`";

	private const string KEY_PREFIX = "RegressBaseAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRegressBaseAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_regressactivity.db"),
			("文件", "h.回流活动(新).xlsx"),
			("表名", "RegressBase"),
			("语句", "select BinData from `RegressBase`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_regressactivity.db", "select BinData from `RegressBase`");
	}

	public static IReadOnlyList<RegressBase>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RegressBase> readOnlyList = (IReadOnlyList<RegressBase>)ConfigCommon.GetConfig("RegressBaseAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RegressBase> list = new List<RegressBase>();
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
			RegressBase rootAsRegressBase = RegressBase.GetRootAsRegressBase(new ByteBuffer(array));
			list.Add(rootAsRegressBase);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RegressBaseAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
