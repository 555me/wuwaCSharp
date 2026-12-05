using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueResGlobalParamAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_permanentrogue.db";

	private const string FILE = "c.常驻肉鸽.xlsx";

	private const string TABLE = "RogueResGlobalParam";

	private const string COMMAND = "select BinData from `RogueResGlobalParam`";

	private const string KEY_PREFIX = "RogueResGlobalParamAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueResGlobalParamAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_permanentrogue.db"),
			("文件", "c.常驻肉鸽.xlsx"),
			("表名", "RogueResGlobalParam"),
			("语句", "select BinData from `RogueResGlobalParam`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_permanentrogue.db", "select BinData from `RogueResGlobalParam`");
	}

	public static IReadOnlyList<RogueResGlobalParam>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueResGlobalParam> readOnlyList = (IReadOnlyList<RogueResGlobalParam>)ConfigCommon.GetConfig("RogueResGlobalParamAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RogueResGlobalParam> list = new List<RogueResGlobalParam>();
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
			RogueResGlobalParam rootAsRogueResGlobalParam = RogueResGlobalParam.GetRootAsRogueResGlobalParam(new ByteBuffer(array));
			list.Add(rootAsRogueResGlobalParam);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RogueResGlobalParamAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
