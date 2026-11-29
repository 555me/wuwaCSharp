using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHotKeyTextByTextId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_uihotkot.db";

	private const string FILE = "j.界面快捷键.xlsx";

	private const string TABLE = "HotKeyText";

	private const string COMMAND = "select BinData from `HotKeyText` where TextId=?";

	private const string KEY_PREFIX = "HotKeyTextByTextId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHotKeyTextByTextId()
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
			("表名", "HotKeyText"),
			("语句", "select BinData from `HotKeyText` where TextId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_uihotkot.db", "select BinData from `HotKeyText` where TextId=?");
	}

	public static HotKeyText? GetConfig(string p0TextId, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("HotKeyTextByTextId#" + p0TextId);
			if (configBuffer != null)
			{
				return HotKeyText.GetRootAsHotKeyText(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TextId", (object)p0TextId));
		if (!ConfigCommon.BindString(HandleId, 1, p0TextId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		HotKeyText rootAsHotKeyText = HotKeyText.GetRootAsHotKeyText(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("HotKeyTextByTextId#" + p0TextId, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsHotKeyText;
	}
}
