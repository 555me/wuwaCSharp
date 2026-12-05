using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInstEntityTeleporterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_teleporter.db";

	private const string FILE = "c.传送.xlsx";

	private const string TABLE = "InstEntityTeleporter";

	private const string COMMAND = "select BinData from `InstEntityTeleporter`";

	private const string KEY_PREFIX = "InstEntityTeleporterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInstEntityTeleporterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_teleporter.db"),
			("文件", "c.传送.xlsx"),
			("表名", "InstEntityTeleporter"),
			("语句", "select BinData from `InstEntityTeleporter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_teleporter.db", "select BinData from `InstEntityTeleporter`");
	}

	public static IReadOnlyList<InstEntityTeleporter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<InstEntityTeleporter> readOnlyList = (IReadOnlyList<InstEntityTeleporter>)ConfigCommon.GetConfig("InstEntityTeleporterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<InstEntityTeleporter> list = new List<InstEntityTeleporter>();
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
			InstEntityTeleporter rootAsInstEntityTeleporter = InstEntityTeleporter.GetRootAsInstEntityTeleporter(new ByteBuffer(array));
			list.Add(rootAsInstEntityTeleporter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("InstEntityTeleporterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
