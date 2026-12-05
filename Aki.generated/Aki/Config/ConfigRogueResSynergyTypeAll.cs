using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueResSynergyTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_permanentrogue.db";

	private const string FILE = "c.常驻肉鸽.xlsx";

	private const string TABLE = "RogueResSynergyType";

	private const string COMMAND = "select BinData from `RogueResSynergyType`";

	private const string KEY_PREFIX = "RogueResSynergyTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueResSynergyTypeAll()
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
			("表名", "RogueResSynergyType"),
			("语句", "select BinData from `RogueResSynergyType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_permanentrogue.db", "select BinData from `RogueResSynergyType`");
	}

	public static IReadOnlyList<RogueResSynergyType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueResSynergyType> readOnlyList = (IReadOnlyList<RogueResSynergyType>)ConfigCommon.GetConfig("RogueResSynergyTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RogueResSynergyType> list = new List<RogueResSynergyType>();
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
			RogueResSynergyType rootAsRogueResSynergyType = RogueResSynergyType.GetRootAsRogueResSynergyType(new ByteBuffer(array));
			list.Add(rootAsRogueResSynergyType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RogueResSynergyTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
