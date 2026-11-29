using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAreaByDeliveryMarkId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_area.db";

	private const string FILE = "q.区域.xlsx";

	private const string TABLE = "Area";

	private const string COMMAND = "select BinData from `Area` where DeliveryMarkId=?";

	private const string KEY_PREFIX = "AreaByDeliveryMarkId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAreaByDeliveryMarkId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_area.db"),
			("文件", "q.区域.xlsx"),
			("表名", "Area"),
			("语句", "select BinData from `Area` where DeliveryMarkId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_area.db", "select BinData from `Area` where DeliveryMarkId=?");
	}

	public static Area? GetConfig(int p0DeliveryMarkId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AreaByDeliveryMarkId"}#{p0DeliveryMarkId}");
			if (configBuffer != null)
			{
				return Area.GetRootAsArea(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("DeliveryMarkId", (object)p0DeliveryMarkId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0DeliveryMarkId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		Area rootAsArea = Area.GetRootAsArea(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AreaByDeliveryMarkId"}#{p0DeliveryMarkId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsArea;
	}
}
