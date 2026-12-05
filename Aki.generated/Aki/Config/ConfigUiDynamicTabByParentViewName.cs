using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigUiDynamicTabByParentViewName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ui.db";

	private const string FILE = "u.UI动态页签.csv";

	private const string TABLE = "UiDynamicTab";

	private const string COMMAND = "select BinData from `UiDynamicTab` where ParentViewName = ?";

	private const string KEY_PREFIX = "UiDynamicTabByParentViewName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigUiDynamicTabByParentViewName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ui.db"),
			("文件", "u.UI动态页签.csv"),
			("表名", "UiDynamicTab"),
			("语句", "select BinData from `UiDynamicTab` where ParentViewName = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ui.db", "select BinData from `UiDynamicTab` where ParentViewName = ?");
	}

	public static IReadOnlyList<UiDynamicTab>? GetConfigList(string p0ParentViewName, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<UiDynamicTab> readOnlyList = (IReadOnlyList<UiDynamicTab>)ConfigCommon.GetConfig("UiDynamicTabByParentViewName#" + p0ParentViewName);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ParentViewName", (object)p0ParentViewName));
		if (!ConfigCommon.BindString(HandleId, 1, p0ParentViewName, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<UiDynamicTab> list = new List<UiDynamicTab>();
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
			UiDynamicTab rootAsUiDynamicTab = UiDynamicTab.GetRootAsUiDynamicTab(new ByteBuffer(array));
			list.Add(rootAsUiDynamicTab);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("UiDynamicTabByParentViewName#" + p0ParentViewName, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
