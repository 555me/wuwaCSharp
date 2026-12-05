using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGongduolaPassengerVoiceConfigByRoleIdAndVehicleTriggerType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gongduolapassengervoiceconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/g.贡多拉共乘角色语音配置/*.csv*";

	private const string TABLE = "GongduolaPassengerVoiceConfig";

	private const string COMMAND = "select BinData from `GongduolaPassengerVoiceConfig` where RoleId=? And TriggerType=? And VehicleType=?";

	private const string KEY_PREFIX = "GongduolaPassengerVoiceConfigByRoleIdAndVehicleTriggerType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGongduolaPassengerVoiceConfigByRoleIdAndVehicleTriggerType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gongduolapassengervoiceconfig.db"),
			("文件", "k.可视化编辑/c.Csv/g.贡多拉共乘角色语音配置/*.csv*"),
			("表名", "GongduolaPassengerVoiceConfig"),
			("语句", "select BinData from `GongduolaPassengerVoiceConfig` where RoleId=? And TriggerType=? And VehicleType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gongduolapassengervoiceconfig.db", "select BinData from `GongduolaPassengerVoiceConfig` where RoleId=? And TriggerType=? And VehicleType=?");
	}

	public static IReadOnlyList<GongduolaPassengerVoiceConfig>? GetConfigList(int p0RoleId, int p1TriggerType, string p2VehicleType, bool useCache = true)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GongduolaPassengerVoiceConfig> readOnlyList = (IReadOnlyList<GongduolaPassengerVoiceConfig>)ConfigCommon.GetConfig($"{"GongduolaPassengerVoiceConfigByRoleIdAndVehicleTriggerType"}#{p0RoleId}#{p1TriggerType}#{p2VehicleType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		((List<(string, object)>)(object)LogPair).Add(("TriggerType", (object)p1TriggerType));
		((List<(string, object)>)(object)LogPair).Add(("VehicleType", (object)p2VehicleType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1TriggerType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 3, p2VehicleType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<GongduolaPassengerVoiceConfig> list = new List<GongduolaPassengerVoiceConfig>();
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
			GongduolaPassengerVoiceConfig rootAsGongduolaPassengerVoiceConfig = GongduolaPassengerVoiceConfig.GetRootAsGongduolaPassengerVoiceConfig(new ByteBuffer(array));
			list.Add(rootAsGongduolaPassengerVoiceConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"GongduolaPassengerVoiceConfigByRoleIdAndVehicleTriggerType"}#{p0RoleId}#{p1TriggerType}#{p2VehicleType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
