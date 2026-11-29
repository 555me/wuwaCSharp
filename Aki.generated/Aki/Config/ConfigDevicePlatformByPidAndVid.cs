using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDevicePlatformByPidAndVid : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_deviceplatform.db";

	private const string FILE = "s.设备平台.xlsx";

	private const string TABLE = "DevicePlatform";

	private const string COMMAND = "select BinData from `DevicePlatform` where PidAndVid=?";

	private const string KEY_PREFIX = "DevicePlatformByPidAndVid";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDevicePlatformByPidAndVid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_deviceplatform.db"),
			("文件", "s.设备平台.xlsx"),
			("表名", "DevicePlatform"),
			("语句", "select BinData from `DevicePlatform` where PidAndVid=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_deviceplatform.db", "select BinData from `DevicePlatform` where PidAndVid=?");
	}

	public static DevicePlatform? GetConfig(string p0PidAndVid, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("DevicePlatformByPidAndVid#" + p0PidAndVid);
			if (configBuffer != null)
			{
				return DevicePlatform.GetRootAsDevicePlatform(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PidAndVid", (object)p0PidAndVid));
		if (!ConfigCommon.BindString(HandleId, 1, p0PidAndVid, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DevicePlatform rootAsDevicePlatform = DevicePlatform.GetRootAsDevicePlatform(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("DevicePlatformByPidAndVid#" + p0PidAndVid, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDevicePlatform;
	}
}
