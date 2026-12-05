using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrV2TreeBuildByAreaId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_villageinfr.db";

	private const string FILE = "j.基建V2.xlsx";

	private const string TABLE = "InfrV2TreeBuild";

	private const string COMMAND = "select BinData from `InfrV2TreeBuild` where AreaId=?";

	private const string KEY_PREFIX = "InfrV2TreeBuildByAreaId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrV2TreeBuildByAreaId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_villageinfr.db"),
			("文件", "j.基建V2.xlsx"),
			("表名", "InfrV2TreeBuild"),
			("语句", "select BinData from `InfrV2TreeBuild` where AreaId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_villageinfr.db", "select BinData from `InfrV2TreeBuild` where AreaId=?");
	}

	public static InfrV2TreeBuild? GetConfig(int p0AreaId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"InfrV2TreeBuildByAreaId"}#{p0AreaId}");
			if (configBuffer != null)
			{
				return InfrV2TreeBuild.GetRootAsInfrV2TreeBuild(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("AreaId", (object)p0AreaId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0AreaId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		InfrV2TreeBuild rootAsInfrV2TreeBuild = InfrV2TreeBuild.GetRootAsInfrV2TreeBuild(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"InfrV2TreeBuildByAreaId"}#{p0AreaId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsInfrV2TreeBuild;
	}
}
