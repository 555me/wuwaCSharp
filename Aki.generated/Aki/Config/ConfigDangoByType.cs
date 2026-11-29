using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dango.db";

	private const string FILE = "t.团子.xlsx";

	private const string TABLE = "Dango";

	private const string COMMAND = "select BinData from `Dango` where Type=?";

	private const string KEY_PREFIX = "DangoByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoByType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dango.db"),
			("文件", "t.团子.xlsx"),
			("表名", "Dango"),
			("语句", "select BinData from `Dango` where Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dango.db", "select BinData from `Dango` where Type=?");
	}

	public static IReadOnlyList<Dango>? GetConfigList(int p0Type, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Dango> readOnlyList = (IReadOnlyList<Dango>)ConfigCommon.GetConfig($"{"DangoByType"}#{p0Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p0Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Dango> list = new List<Dango>();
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
			Dango rootAsDango = Dango.GetRootAsDango(new ByteBuffer(array));
			list.Add(rootAsDango);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DangoByType"}#{p0Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
