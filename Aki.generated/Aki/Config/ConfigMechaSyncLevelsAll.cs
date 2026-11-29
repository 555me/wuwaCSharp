using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaSyncLevelsAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mechasync.db";

	private const string FILE = "j.机甲同步活动.xlsx";

	private const string TABLE = "MechaSyncLevels";

	private const string COMMAND = "select BinData from `MechaSyncLevels`";

	private const string KEY_PREFIX = "MechaSyncLevelsAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaSyncLevelsAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mechasync.db"),
			("文件", "j.机甲同步活动.xlsx"),
			("表名", "MechaSyncLevels"),
			("语句", "select BinData from `MechaSyncLevels`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mechasync.db", "select BinData from `MechaSyncLevels`");
	}

	public static IReadOnlyList<MechaSyncLevels>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaSyncLevels> readOnlyList = (IReadOnlyList<MechaSyncLevels>)ConfigCommon.GetConfig("MechaSyncLevelsAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaSyncLevels> list = new List<MechaSyncLevels>();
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
			MechaSyncLevels rootAsMechaSyncLevels = MechaSyncLevels.GetRootAsMechaSyncLevels(new ByteBuffer(array));
			list.Add(rootAsMechaSyncLevels);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaSyncLevelsAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
