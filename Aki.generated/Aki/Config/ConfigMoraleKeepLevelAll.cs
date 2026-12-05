using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMoraleKeepLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moraleplay.db";

	private const string FILE = "c.插旗玩法.xlsx";

	private const string TABLE = "MoraleKeepLevel";

	private const string COMMAND = "select BinData from `MoraleKeepLevel`";

	private const string KEY_PREFIX = "MoraleKeepLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMoraleKeepLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moraleplay.db"),
			("文件", "c.插旗玩法.xlsx"),
			("表名", "MoraleKeepLevel"),
			("语句", "select BinData from `MoraleKeepLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moraleplay.db", "select BinData from `MoraleKeepLevel`");
	}

	public static IReadOnlyList<MoraleKeepLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MoraleKeepLevel> readOnlyList = (IReadOnlyList<MoraleKeepLevel>)ConfigCommon.GetConfig("MoraleKeepLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MoraleKeepLevel> list = new List<MoraleKeepLevel>();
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
			MoraleKeepLevel rootAsMoraleKeepLevel = MoraleKeepLevel.GetRootAsMoraleKeepLevel(new ByteBuffer(array));
			list.Add(rootAsMoraleKeepLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MoraleKeepLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
