using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigElementInfoById2 : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_element_info.db";

	private const string FILE = "y.元素属性.xlsx";

	private const string TABLE = "ElementInfo";

	private const string COMMAND = "select BinData from `ElementInfo` where Id<>?";

	private const string KEY_PREFIX = "ElementInfoById2";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigElementInfoById2()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_element_info.db"),
			("文件", "y.元素属性.xlsx"),
			("表名", "ElementInfo"),
			("语句", "select BinData from `ElementInfo` where Id<>?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_element_info.db", "select BinData from `ElementInfo` where Id<>?");
	}

	public static IReadOnlyList<ElementInfo>? GetConfigList(int p0Id, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ElementInfo> readOnlyList = (IReadOnlyList<ElementInfo>)ConfigCommon.GetConfig($"{"ElementInfoById2"}#{p0Id}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ElementInfo> list = new List<ElementInfo>();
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
			ElementInfo rootAsElementInfo = ElementInfo.GetRootAsElementInfo(new ByteBuffer(array));
			list.Add(rootAsElementInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ElementInfoById2"}#{p0Id}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
