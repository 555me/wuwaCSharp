using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchFilterTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanch.db";

	private const string FILE = "f.弗洛洛牧场.xlsx";

	private const string TABLE = "FloroRanchFilterType";

	private const string COMMAND = "select BinData from `FloroRanchFilterType`";

	private const string KEY_PREFIX = "FloroRanchFilterTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchFilterTypeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flororanch.db"),
			("文件", "f.弗洛洛牧场.xlsx"),
			("表名", "FloroRanchFilterType"),
			("语句", "select BinData from `FloroRanchFilterType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanch.db", "select BinData from `FloroRanchFilterType`");
	}

	public static IReadOnlyList<FloroRanchFilterType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloroRanchFilterType> readOnlyList = (IReadOnlyList<FloroRanchFilterType>)ConfigCommon.GetConfig("FloroRanchFilterTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FloroRanchFilterType> list = new List<FloroRanchFilterType>();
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
			FloroRanchFilterType rootAsFloroRanchFilterType = FloroRanchFilterType.GetRootAsFloroRanchFilterType(new ByteBuffer(array));
			list.Add(rootAsFloroRanchFilterType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FloroRanchFilterTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
