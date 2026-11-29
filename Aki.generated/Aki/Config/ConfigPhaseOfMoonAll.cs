using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhaseOfMoonAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moonsignin.db";

	private const string FILE = "y.月相活动.xlsx";

	private const string TABLE = "PhaseOfMoon";

	private const string COMMAND = "select BinData from `PhaseOfMoon`";

	private const string KEY_PREFIX = "PhaseOfMoonAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhaseOfMoonAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moonsignin.db"),
			("文件", "y.月相活动.xlsx"),
			("表名", "PhaseOfMoon"),
			("语句", "select BinData from `PhaseOfMoon`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moonsignin.db", "select BinData from `PhaseOfMoon`");
	}

	public static IReadOnlyList<PhaseOfMoon>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhaseOfMoon> readOnlyList = (IReadOnlyList<PhaseOfMoon>)ConfigCommon.GetConfig("PhaseOfMoonAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhaseOfMoon> list = new List<PhaseOfMoon>();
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
			PhaseOfMoon rootAsPhaseOfMoon = PhaseOfMoon.GetRootAsPhaseOfMoon(new ByteBuffer(array));
			list.Add(rootAsPhaseOfMoon);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhaseOfMoonAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
