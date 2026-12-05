using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTotalTopUpRotationAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_totaltopup.db";

	private const string FILE = "l.累充活动.xlsx";

	private const string TABLE = "TotalTopUpRotation";

	private const string COMMAND = "select BinData from `TotalTopUpRotation`";

	private const string KEY_PREFIX = "TotalTopUpRotationAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTotalTopUpRotationAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_totaltopup.db"),
			("文件", "l.累充活动.xlsx"),
			("表名", "TotalTopUpRotation"),
			("语句", "select BinData from `TotalTopUpRotation`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_totaltopup.db", "select BinData from `TotalTopUpRotation`");
	}

	public static IReadOnlyList<TotalTopUpRotation>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TotalTopUpRotation> readOnlyList = (IReadOnlyList<TotalTopUpRotation>)ConfigCommon.GetConfig("TotalTopUpRotationAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TotalTopUpRotation> list = new List<TotalTopUpRotation>();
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
			TotalTopUpRotation rootAsTotalTopUpRotation = TotalTopUpRotation.GetRootAsTotalTopUpRotation(new ByteBuffer(array));
			list.Add(rootAsTotalTopUpRotation);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TotalTopUpRotationAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
