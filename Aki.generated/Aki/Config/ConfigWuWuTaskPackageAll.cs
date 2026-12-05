using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWuWuTaskPackageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wuwutask.db";

	private const string FILE = "w.呜呜签到.xlsx";

	private const string TABLE = "WuWuTaskPackage";

	private const string COMMAND = "select BinData from `WuWuTaskPackage`";

	private const string KEY_PREFIX = "WuWuTaskPackageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWuWuTaskPackageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wuwutask.db"),
			("文件", "w.呜呜签到.xlsx"),
			("表名", "WuWuTaskPackage"),
			("语句", "select BinData from `WuWuTaskPackage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wuwutask.db", "select BinData from `WuWuTaskPackage`");
	}

	public static IReadOnlyList<WuWuTaskPackage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WuWuTaskPackage> readOnlyList = (IReadOnlyList<WuWuTaskPackage>)ConfigCommon.GetConfig("WuWuTaskPackageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<WuWuTaskPackage> list = new List<WuWuTaskPackage>();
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
			WuWuTaskPackage rootAsWuWuTaskPackage = WuWuTaskPackage.GetRootAsWuWuTaskPackage(new ByteBuffer(array));
			list.Add(rootAsWuWuTaskPackage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("WuWuTaskPackageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
