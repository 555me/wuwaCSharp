using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMobileBattleUiSetByPanelIndex : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mobile_battle_ui_set.db";

	private const string FILE = "y.移动端主界面键位配置.xlsx";

	private const string TABLE = "MobileBattleUiSet";

	private const string COMMAND = "select BinData from `MobileBattleUiSet` where PanelIndex=?";

	private const string KEY_PREFIX = "MobileBattleUiSetByPanelIndex";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMobileBattleUiSetByPanelIndex()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mobile_battle_ui_set.db"),
			("文件", "y.移动端主界面键位配置.xlsx"),
			("表名", "MobileBattleUiSet"),
			("语句", "select BinData from `MobileBattleUiSet` where PanelIndex=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mobile_battle_ui_set.db", "select BinData from `MobileBattleUiSet` where PanelIndex=?");
	}

	public static IReadOnlyList<MobileBattleUiSet>? GetConfigList(int p0PanelIndex, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MobileBattleUiSet> readOnlyList = (IReadOnlyList<MobileBattleUiSet>)ConfigCommon.GetConfig($"{"MobileBattleUiSetByPanelIndex"}#{p0PanelIndex}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PanelIndex", (object)p0PanelIndex));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PanelIndex, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MobileBattleUiSet> list = new List<MobileBattleUiSet>();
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
			MobileBattleUiSet rootAsMobileBattleUiSet = MobileBattleUiSet.GetRootAsMobileBattleUiSet(new ByteBuffer(array));
			list.Add(rootAsMobileBattleUiSet);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MobileBattleUiSetByPanelIndex"}#{p0PanelIndex}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
