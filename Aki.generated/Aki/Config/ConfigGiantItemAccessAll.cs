using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGiantItemAccessAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_giant.db";

	private const string FILE = "j.巨人信物.xlsx";

	private const string TABLE = "GiantItemAccess";

	private const string COMMAND = "select BinData from `GiantItemAccess`";

	private const string KEY_PREFIX = "GiantItemAccessAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGiantItemAccessAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_giant.db"),
			("文件", "j.巨人信物.xlsx"),
			("表名", "GiantItemAccess"),
			("语句", "select BinData from `GiantItemAccess`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_giant.db", "select BinData from `GiantItemAccess`");
	}

	public static IReadOnlyList<GiantItemAccess>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GiantItemAccess> readOnlyList = (IReadOnlyList<GiantItemAccess>)ConfigCommon.GetConfig("GiantItemAccessAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GiantItemAccess> list = new List<GiantItemAccess>();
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
			GiantItemAccess rootAsGiantItemAccess = GiantItemAccess.GetRootAsGiantItemAccess(new ByteBuffer(array));
			list.Add(rootAsGiantItemAccess);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GiantItemAccessAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
