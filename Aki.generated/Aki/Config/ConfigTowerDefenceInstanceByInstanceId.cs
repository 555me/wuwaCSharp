using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerDefenceInstanceByInstanceId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_towerdefense.db";

	private const string FILE = "l.联机塔防活动.xlsx";

	private const string TABLE = "TowerDefenceInstance";

	private const string COMMAND = "select BinData from `TowerDefenceInstance` where InstanceId = ?";

	private const string KEY_PREFIX = "TowerDefenceInstanceByInstanceId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerDefenceInstanceByInstanceId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_towerdefense.db"),
			("文件", "l.联机塔防活动.xlsx"),
			("表名", "TowerDefenceInstance"),
			("语句", "select BinData from `TowerDefenceInstance` where InstanceId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_towerdefense.db", "select BinData from `TowerDefenceInstance` where InstanceId = ?");
	}

	public static TowerDefenceInstance? GetConfig(int p0InstanceId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TowerDefenceInstanceByInstanceId"}#{p0InstanceId}");
			if (configBuffer != null)
			{
				return TowerDefenceInstance.GetRootAsTowerDefenceInstance(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InstanceId", (object)p0InstanceId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InstanceId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TowerDefenceInstance rootAsTowerDefenceInstance = TowerDefenceInstance.GetRootAsTowerDefenceInstance(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TowerDefenceInstanceByInstanceId"}#{p0InstanceId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTowerDefenceInstance;
	}
}
