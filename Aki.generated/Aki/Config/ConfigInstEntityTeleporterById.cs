using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInstEntityTeleporterById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_teleporter.db";

	private const string FILE = "c.传送.xlsx";

	private const string TABLE = "InstEntityTeleporter";

	private const string COMMAND = "select BinData from `InstEntityTeleporter` where Id = ?";

	private const string KEY_PREFIX = "InstEntityTeleporterById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInstEntityTeleporterById()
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
			("语句", "select BinData from `InstEntityTeleporter` where Id = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_teleporter.db", "select BinData from `InstEntityTeleporter` where Id = ?");
	}

	public static InstEntityTeleporter? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"InstEntityTeleporterById"}#{p0Id}");
			if (configBuffer != null)
			{
				return InstEntityTeleporter.GetRootAsInstEntityTeleporter(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		InstEntityTeleporter rootAsInstEntityTeleporter = InstEntityTeleporter.GetRootAsInstEntityTeleporter(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"InstEntityTeleporterById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsInstEntityTeleporter;
	}
}
