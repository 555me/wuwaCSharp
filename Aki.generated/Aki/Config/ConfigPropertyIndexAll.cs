using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPropertyIndexAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_property.db";

	private const string FILE = "s.属性.xlsx";

	private const string TABLE = "PropertyIndex";

	private const string COMMAND = "select BinData from `PropertyIndex`";

	private const string KEY_PREFIX = "PropertyIndexAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPropertyIndexAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_property.db"),
			("文件", "s.属性.xlsx"),
			("表名", "PropertyIndex"),
			("语句", "select BinData from `PropertyIndex`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_property.db", "select BinData from `PropertyIndex`");
	}

	public static IReadOnlyList<PropertyIndex>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PropertyIndex> readOnlyList = (IReadOnlyList<PropertyIndex>)ConfigCommon.GetConfig("PropertyIndexAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PropertyIndex> list = new List<PropertyIndex>();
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
			PropertyIndex rootAsPropertyIndex = PropertyIndex.GetRootAsPropertyIndex(new ByteBuffer(array));
			list.Add(rootAsPropertyIndex);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PropertyIndexAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
