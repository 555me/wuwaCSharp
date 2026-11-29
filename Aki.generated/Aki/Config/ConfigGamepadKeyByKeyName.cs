using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGamepadKeyByKeyName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_key.db";

	private const string FILE = "a.按键.xlsx";

	private const string TABLE = "GamepadKey";

	private const string COMMAND = "select BinData from `GamepadKey` where KeyName=?";

	private const string KEY_PREFIX = "GamepadKeyByKeyName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGamepadKeyByKeyName()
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
			("表名", "GamepadKey"),
			("语句", "select BinData from `GamepadKey` where KeyName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_key.db", "select BinData from `GamepadKey` where KeyName=?");
	}

	public static GamepadKey? GetConfig(string p0KeyName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("GamepadKeyByKeyName#" + p0KeyName);
			if (configBuffer != null)
			{
				return GamepadKey.GetRootAsGamepadKey(configBuffer);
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
		GamepadKey rootAsGamepadKey = GamepadKey.GetRootAsGamepadKey(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("GamepadKeyByKeyName#" + p0KeyName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGamepadKey;
	}
}
