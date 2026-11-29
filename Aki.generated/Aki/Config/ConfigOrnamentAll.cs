using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigOrnamentAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ornament.db";

	private const string FILE = "s.饰品.xlsx";

	private const string TABLE = "Ornament";

	private const string COMMAND = "select BinData from `Ornament`";

	private const string KEY_PREFIX = "OrnamentAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigOrnamentAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ornament.db"),
			("文件", "s.饰品.xlsx"),
			("表名", "Ornament"),
			("语句", "select BinData from `Ornament`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ornament.db", "select BinData from `Ornament`");
	}

	public static IReadOnlyList<Ornament>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Ornament> readOnlyList = (IReadOnlyList<Ornament>)ConfigCommon.GetConfig("OrnamentAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<Ornament> list = new List<Ornament>();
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
			Ornament rootAsOrnament = Ornament.GetRootAsOrnament(new ByteBuffer(array));
			list.Add(rootAsOrnament);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("OrnamentAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
