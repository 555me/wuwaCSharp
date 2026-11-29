using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPcKeyByKeyName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_key.db";

	private const string FILE = "a.按键.xlsx";

	private const string TABLE = "PcKey";

	private const string COMMAND = "select BinData from `PcKey` where KeyName=?";

	private const string KEY_PREFIX = "PcKeyByKeyName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPcKeyByKeyName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_key.db"),
			("文件", "a.按键.xlsx"),
			("表名", "PcKey"),
			("语句", "select BinData from `PcKey` where KeyName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_key.db", "select BinData from `PcKey` where KeyName=?");
	}

	public static PcKey? GetConfig(string p0KeyName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("PcKeyByKeyName#" + p0KeyName);
			if (configBuffer != null)
			{
				return PcKey.GetRootAsPcKey(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("KeyName", (object)p0KeyName));
		if (!ConfigCommon.BindString(HandleId, 1, p0KeyName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PcKey rootAsPcKey = PcKey.GetRootAsPcKey(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("PcKeyByKeyName#" + p0KeyName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPcKey;
	}
}
