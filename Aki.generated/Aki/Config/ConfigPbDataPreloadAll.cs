using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPbDataPreloadAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_pbdata_preload.db";

	private const string FILE = "Preload/PbDataPreload.csv";

	private const string TABLE = "PbDataPreload";

	private const string COMMAND = "select BinData from `PbDataPreload`";

	private const string KEY_PREFIX = "PbDataPreloadAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPbDataPreloadAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_pbdata_preload.db"),
			("文件", "Preload/PbDataPreload.csv"),
			("表名", "PbDataPreload"),
			("语句", "select BinData from `PbDataPreload`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_pbdata_preload.db", "select BinData from `PbDataPreload`");
	}

	public static IReadOnlyList<PbDataPreload>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PbDataPreload> readOnlyList = (IReadOnlyList<PbDataPreload>)ConfigCommon.GetConfig("PbDataPreloadAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PbDataPreload> list = new List<PbDataPreload>();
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
			PbDataPreload rootAsPbDataPreload = PbDataPreload.GetRootAsPbDataPreload(new ByteBuffer(array));
			list.Add(rootAsPbDataPreload);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PbDataPreloadAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
