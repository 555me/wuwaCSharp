using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueWeeklyParamAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weeklyrogue.db";

	private const string FILE = "r.肉鸽周常.xlsx";

	private const string TABLE = "RogueWeeklyParam";

	private const string COMMAND = "select BinData from `RogueWeeklyParam`";

	private const string KEY_PREFIX = "RogueWeeklyParamAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueWeeklyParamAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weeklyrogue.db"),
			("文件", "r.肉鸽周常.xlsx"),
			("表名", "RogueWeeklyParam"),
			("语句", "select BinData from `RogueWeeklyParam`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weeklyrogue.db", "select BinData from `RogueWeeklyParam`");
	}

	public static IReadOnlyList<RogueWeeklyParam>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueWeeklyParam> readOnlyList = (IReadOnlyList<RogueWeeklyParam>)ConfigCommon.GetConfig("RogueWeeklyParamAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RogueWeeklyParam> list = new List<RogueWeeklyParam>();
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
			RogueWeeklyParam rootAsRogueWeeklyParam = RogueWeeklyParam.GetRootAsRogueWeeklyParam(new ByteBuffer(array));
			list.Add(rootAsRogueWeeklyParam);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RogueWeeklyParamAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
