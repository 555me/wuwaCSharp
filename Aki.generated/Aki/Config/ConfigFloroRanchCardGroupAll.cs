using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchCardGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanch.db";

	private const string FILE = "f.弗洛洛牧场.xlsx";

	private const string TABLE = "FloroRanchCardGroup";

	private const string COMMAND = "select BinData from `FloroRanchCardGroup`";

	private const string KEY_PREFIX = "FloroRanchCardGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchCardGroupAll()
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
			("表名", "FloroRanchCardGroup"),
			("语句", "select BinData from `FloroRanchCardGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanch.db", "select BinData from `FloroRanchCardGroup`");
	}

	public static IReadOnlyList<FloroRanchCardGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloroRanchCardGroup> readOnlyList = (IReadOnlyList<FloroRanchCardGroup>)ConfigCommon.GetConfig("FloroRanchCardGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FloroRanchCardGroup> list = new List<FloroRanchCardGroup>();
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
			FloroRanchCardGroup rootAsFloroRanchCardGroup = FloroRanchCardGroup.GetRootAsFloroRanchCardGroup(new ByteBuffer(array));
			list.Add(rootAsFloroRanchCardGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FloroRanchCardGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
