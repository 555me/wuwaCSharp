using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHotKeyIconByKeyName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_uihotkot.db";

	private const string FILE = "j.界面快捷键.xlsx";

	private const string TABLE = "HotKeyIcon";

	private const string COMMAND = "select BinData from `HotKeyIcon` where KeyName=?";

	private const string KEY_PREFIX = "HotKeyIconByKeyName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHotKeyIconByKeyName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_uihotkot.db"),
			("文件", "j.界面快捷键.xlsx"),
			("表名", "HotKeyIcon"),
			("语句", "select BinData from `HotKeyIcon` where KeyName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_uihotkot.db", "select BinData from `HotKeyIcon` where KeyName=?");
	}

	public static HotKeyIcon? GetConfig(string p0KeyName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("HotKeyIconByKeyName#" + p0KeyName);
			if (configBuffer != null)
			{
				return HotKeyIcon.GetRootAsHotKeyIcon(configBuffer);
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
		HotKeyIcon rootAsHotKeyIcon = HotKeyIcon.GetRootAsHotKeyIcon(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("HotKeyIconByKeyName#" + p0KeyName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsHotKeyIcon;
	}
}
