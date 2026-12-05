using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoverRogueItemAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roverlike.db";

	private const string FILE = "f.俯视肉鸽_增益.xlsx";

	private const string TABLE = "RoverRogueItem";

	private const string COMMAND = "select BinData from `RoverRogueItem`";

	private const string KEY_PREFIX = "RoverRogueItemAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoverRogueItemAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roverlike.db"),
			("文件", "f.俯视肉鸽_增益.xlsx"),
			("表名", "RoverRogueItem"),
			("语句", "select BinData from `RoverRogueItem`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roverlike.db", "select BinData from `RoverRogueItem`");
	}

	public static IReadOnlyList<RoverRogueItem>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoverRogueItem> readOnlyList = (IReadOnlyList<RoverRogueItem>)ConfigCommon.GetConfig("RoverRogueItemAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoverRogueItem> list = new List<RoverRogueItem>();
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
			RoverRogueItem rootAsRoverRogueItem = RoverRogueItem.GetRootAsRoverRogueItem(new ByteBuffer(array));
			list.Add(rootAsRoverRogueItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoverRogueItemAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
