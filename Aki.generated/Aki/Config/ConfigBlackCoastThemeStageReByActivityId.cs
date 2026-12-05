using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBlackCoastThemeStageReByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_blackcoasttheme.db";

	private const string FILE = "h.黑海岸主题活动.xlsx";

	private const string TABLE = "BlackCoastThemeStageRe";

	private const string COMMAND = "select BinData from `BlackCoastThemeStageRe` where ActivityId=?";

	private const string KEY_PREFIX = "BlackCoastThemeStageReByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBlackCoastThemeStageReByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_blackcoasttheme.db"),
			("文件", "h.黑海岸主题活动.xlsx"),
			("表名", "BlackCoastThemeStageRe"),
			("语句", "select BinData from `BlackCoastThemeStageRe` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_blackcoasttheme.db", "select BinData from `BlackCoastThemeStageRe` where ActivityId=?");
	}

	public static IReadOnlyList<BlackCoastThemeStageRe>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BlackCoastThemeStageRe> readOnlyList = (IReadOnlyList<BlackCoastThemeStageRe>)ConfigCommon.GetConfig($"{"BlackCoastThemeStageReByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<BlackCoastThemeStageRe> list = new List<BlackCoastThemeStageRe>();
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
			BlackCoastThemeStageRe rootAsBlackCoastThemeStageRe = BlackCoastThemeStageRe.GetRootAsBlackCoastThemeStageRe(new ByteBuffer(array));
			list.Add(rootAsBlackCoastThemeStageRe);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"BlackCoastThemeStageReByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
