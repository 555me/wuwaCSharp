using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigVehicleRidingRolesById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_vehicleridingroles.db";

	private const string FILE = "k.可视化编辑/c.Csv/z.载具共乘角色配置/*.csv*";

	private const string TABLE = "VehicleRidingRoles";

	private const string COMMAND = "select BinData from `VehicleRidingRoles` where Id=?";

	private const string KEY_PREFIX = "VehicleRidingRolesById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigVehicleRidingRolesById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_vehicleridingroles.db"),
			("文件", "k.可视化编辑/c.Csv/z.载具共乘角色配置/*.csv*"),
			("表名", "VehicleRidingRoles"),
			("语句", "select BinData from `VehicleRidingRoles` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_vehicleridingroles.db", "select BinData from `VehicleRidingRoles` where Id=?");
	}

	public static VehicleRidingRoles? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"VehicleRidingRolesById"}#{p0Id}");
			if (configBuffer != null)
			{
				return VehicleRidingRoles.GetRootAsVehicleRidingRoles(configBuffer);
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
		VehicleRidingRoles rootAsVehicleRidingRoles = VehicleRidingRoles.GetRootAsVehicleRidingRoles(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"VehicleRidingRolesById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsVehicleRidingRoles;
	}
}
