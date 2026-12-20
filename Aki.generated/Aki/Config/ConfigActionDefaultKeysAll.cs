using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActionDefaultKeysAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_input_settings.db";

	private const string FILE = "s.输入配置.xlsx";

	private const string TABLE = "ActionDefaultKeys";

	private const string COMMAND = "select BinData from `ActionDefaultKeys`";

	private const string KEY_PREFIX = "ActionDefaultKeysAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActionDefaultKeysAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_input_settings.db"),
			("文件", "s.输入配置.xlsx"),
			("表名", "ActionDefaultKeys"),
			("语句", "select BinData from `ActionDefaultKeys`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_input_settings.db", "select BinData from `ActionDefaultKeys`");
	}

	public static IReadOnlyList<ActionDefaultKeys>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ActionDefaultKeys> readOnlyList = (IReadOnlyList<ActionDefaultKeys>)ConfigCommon.GetConfig("ActionDefaultKeysAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ActionDefaultKeys> list = new List<ActionDefaultKeys>();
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
			ActionDefaultKeys rootAsActionDefaultKeys = ActionDefaultKeys.GetRootAsActionDefaultKeys(new ByteBuffer(array));
			list.Add(rootAsActionDefaultKeys);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ActionDefaultKeysAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
