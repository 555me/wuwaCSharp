using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrAutoPilotCircleByAutoPilotCirclePathId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_infrastructure.db";

	private const string FILE = "j.基建.xlsx";

	private const string TABLE = "InfrAutoPilotCircle";

	private const string COMMAND = "select BinData from `InfrAutoPilotCircle` where AutoPilotCirclePathId=?";

	private const string KEY_PREFIX = "InfrAutoPilotCircleByAutoPilotCirclePathId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrAutoPilotCircleByAutoPilotCirclePathId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_infrastructure.db"),
			("文件", "j.基建.xlsx"),
			("表名", "InfrAutoPilotCircle"),
			("语句", "select BinData from `InfrAutoPilotCircle` where AutoPilotCirclePathId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_infrastructure.db", "select BinData from `InfrAutoPilotCircle` where AutoPilotCirclePathId=?");
	}

	public static InfrAutoPilotCircle? GetConfig(int p0AutoPilotCirclePathId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"InfrAutoPilotCircleByAutoPilotCirclePathId"}#{p0AutoPilotCirclePathId}");
			if (configBuffer != null)
			{
				return InfrAutoPilotCircle.GetRootAsInfrAutoPilotCircle(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("AutoPilotCirclePathId", (object)p0AutoPilotCirclePathId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0AutoPilotCirclePathId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		InfrAutoPilotCircle rootAsInfrAutoPilotCircle = InfrAutoPilotCircle.GetRootAsInfrAutoPilotCircle(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"InfrAutoPilotCircleByAutoPilotCirclePathId"}#{p0AutoPilotCirclePathId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsInfrAutoPilotCircle;
	}
}
