using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigVehicleEntryByFunctionId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_function.db";

	private const string FILE = "z.载具入口.xlsx";

	private const string TABLE = "VehicleEntry";

	private const string COMMAND = "select BinData from `VehicleEntry` where FunctionId=?";

	private const string KEY_PREFIX = "VehicleEntryByFunctionId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigVehicleEntryByFunctionId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_function.db"),
			("文件", "z.载具入口.xlsx"),
			("表名", "VehicleEntry"),
			("语句", "select BinData from `VehicleEntry` where FunctionId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_function.db", "select BinData from `VehicleEntry` where FunctionId=?");
	}

	public static VehicleEntry? GetConfig(int p0FunctionId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"VehicleEntryByFunctionId"}#{p0FunctionId}");
			if (configBuffer != null)
			{
				return VehicleEntry.GetRootAsVehicleEntry(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FunctionId", (object)p0FunctionId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FunctionId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		VehicleEntry rootAsVehicleEntry = VehicleEntry.GetRootAsVehicleEntry(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"VehicleEntryByFunctionId"}#{p0FunctionId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsVehicleEntry;
	}
}
