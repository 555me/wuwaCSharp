using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGmTypeInfoAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gm.db";

	private const string FILE = "g.GM.xlsx";

	private const string TABLE = "GmTypeInfo";

	private const string COMMAND = "select BinData from `GmTypeInfo`";

	private const string KEY_PREFIX = "GmTypeInfoAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGmTypeInfoAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gm.db"),
			("文件", "g.GM.xlsx"),
			("表名", "GmTypeInfo"),
			("语句", "select BinData from `GmTypeInfo`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gm.db", "select BinData from `GmTypeInfo`");
	}

	public static IReadOnlyList<GmTypeInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GmTypeInfo> readOnlyList = (IReadOnlyList<GmTypeInfo>)ConfigCommon.GetConfig("GmTypeInfoAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GmTypeInfo> list = new List<GmTypeInfo>();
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
			GmTypeInfo rootAsGmTypeInfo = GmTypeInfo.GetRootAsGmTypeInfo(new ByteBuffer(array));
			list.Add(rootAsGmTypeInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GmTypeInfoAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
