using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCombinationActionByActionType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_input_settings.db";

	private const string FILE = "s.输入配置.xlsx";

	private const string TABLE = "CombinationAction";

	private const string COMMAND = "select BinData from `CombinationAction` where ActionType=?";

	private const string KEY_PREFIX = "CombinationActionByActionType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCombinationActionByActionType()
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
			("表名", "CombinationAction"),
			("语句", "select BinData from `CombinationAction` where ActionType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_input_settings.db", "select BinData from `CombinationAction` where ActionType=?");
	}

	public static IReadOnlyList<CombinationAction>? GetConfigList(int p0ActionType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CombinationAction> readOnlyList = (IReadOnlyList<CombinationAction>)ConfigCommon.GetConfig($"{"CombinationActionByActionType"}#{p0ActionType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActionType", (object)p0ActionType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActionType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<CombinationAction> list = new List<CombinationAction>();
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
			CombinationAction rootAsCombinationAction = CombinationAction.GetRootAsCombinationAction(new ByteBuffer(array));
			list.Add(rootAsCombinationAction);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"CombinationActionByActionType"}#{p0ActionType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
