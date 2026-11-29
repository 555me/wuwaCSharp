using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoverRogueQualityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roverlike.db";

	private const string FILE = "f.俯视肉鸽_局外.xlsx";

	private const string TABLE = "RoverRogueQuality";

	private const string COMMAND = "select BinData from `RoverRogueQuality`";

	private const string KEY_PREFIX = "RoverRogueQualityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoverRogueQualityAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roverlike.db"),
			("文件", "f.俯视肉鸽_局外.xlsx"),
			("表名", "RoverRogueQuality"),
			("语句", "select BinData from `RoverRogueQuality`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roverlike.db", "select BinData from `RoverRogueQuality`");
	}

	public static IReadOnlyList<RoverRogueQuality>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoverRogueQuality> readOnlyList = (IReadOnlyList<RoverRogueQuality>)ConfigCommon.GetConfig("RoverRogueQualityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoverRogueQuality> list = new List<RoverRogueQuality>();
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
			RoverRogueQuality rootAsRoverRogueQuality = RoverRogueQuality.GetRootAsRoverRogueQuality(new ByteBuffer(array));
			list.Add(rootAsRoverRogueQuality);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoverRogueQualityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
