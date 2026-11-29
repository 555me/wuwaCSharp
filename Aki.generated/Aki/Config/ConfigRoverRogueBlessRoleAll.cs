using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoverRogueBlessRoleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roverlike.db";

	private const string FILE = "f.俯视肉鸽_局外.xlsx";

	private const string TABLE = "RoverRogueBlessRole";

	private const string COMMAND = "select BinData from `RoverRogueBlessRole`";

	private const string KEY_PREFIX = "RoverRogueBlessRoleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoverRogueBlessRoleAll()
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
			("表名", "RoverRogueBlessRole"),
			("语句", "select BinData from `RoverRogueBlessRole`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roverlike.db", "select BinData from `RoverRogueBlessRole`");
	}

	public static IReadOnlyList<RoverRogueBlessRole>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoverRogueBlessRole> readOnlyList = (IReadOnlyList<RoverRogueBlessRole>)ConfigCommon.GetConfig("RoverRogueBlessRoleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoverRogueBlessRole> list = new List<RoverRogueBlessRole>();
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
			RoverRogueBlessRole rootAsRoverRogueBlessRole = RoverRogueBlessRole.GetRootAsRoverRogueBlessRole(new ByteBuffer(array));
			list.Add(rootAsRoverRogueBlessRole);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoverRogueBlessRoleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
