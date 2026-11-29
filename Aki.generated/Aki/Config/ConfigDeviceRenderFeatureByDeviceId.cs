using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDeviceRenderFeatureByDeviceId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_device_render_feature.db";

	private const string FILE = "s.设置机型适配.xlsx";

	private const string TABLE = "DeviceRenderFeature";

	private const string COMMAND = "select BinData from `DeviceRenderFeature` where DeviceId = ?";

	private const string KEY_PREFIX = "DeviceRenderFeatureByDeviceId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDeviceRenderFeatureByDeviceId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_device_render_feature.db"),
			("文件", "s.设置机型适配.xlsx"),
			("表名", "DeviceRenderFeature"),
			("语句", "select BinData from `DeviceRenderFeature` where DeviceId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_device_render_feature.db", "select BinData from `DeviceRenderFeature` where DeviceId = ?");
	}

	public static IReadOnlyList<DeviceRenderFeature>? GetConfigList(int p0DeviceId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DeviceRenderFeature> readOnlyList = (IReadOnlyList<DeviceRenderFeature>)ConfigCommon.GetConfig($"{"DeviceRenderFeatureByDeviceId"}#{p0DeviceId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("DeviceId", (object)p0DeviceId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0DeviceId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DeviceRenderFeature> list = new List<DeviceRenderFeature>();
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
			DeviceRenderFeature rootAsDeviceRenderFeature = DeviceRenderFeature.GetRootAsDeviceRenderFeature(new ByteBuffer(array));
			list.Add(rootAsDeviceRenderFeature);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DeviceRenderFeatureByDeviceId"}#{p0DeviceId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
