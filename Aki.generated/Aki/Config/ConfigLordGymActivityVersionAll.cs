using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLordGymActivityVersionAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_lordgym.db";

	private const string FILE = "l.领主道馆.xlsx";

	private const string TABLE = "LordGymActivityVersion";

	private const string COMMAND = "select BinData from `LordGymActivityVersion`";

	private const string KEY_PREFIX = "LordGymActivityVersionAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLordGymActivityVersionAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_lordgym.db"),
			("文件", "l.领主道馆.xlsx"),
			("表名", "LordGymActivityVersion"),
			("语句", "select BinData from `LordGymActivityVersion`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_lordgym.db", "select BinData from `LordGymActivityVersion`");
	}

	public static IReadOnlyList<LordGymActivityVersion>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LordGymActivityVersion> readOnlyList = (IReadOnlyList<LordGymActivityVersion>)ConfigCommon.GetConfig("LordGymActivityVersionAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<LordGymActivityVersion> list = new List<LordGymActivityVersion>();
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
			LordGymActivityVersion rootAsLordGymActivityVersion = LordGymActivityVersion.GetRootAsLordGymActivityVersion(new ByteBuffer(array));
			list.Add(rootAsLordGymActivityVersion);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LordGymActivityVersionAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
