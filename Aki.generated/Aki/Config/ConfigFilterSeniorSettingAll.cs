using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFilterSeniorSettingAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_menu.db";

	private const string FILE = "s.设置系统.xlsx";

	private const string TABLE = "FilterSeniorSetting";

	private const string COMMAND = "select BinData from `FilterSeniorSetting`";

	private const string KEY_PREFIX = "FilterSeniorSettingAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFilterSeniorSettingAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_menu.db"),
			("文件", "s.设置系统.xlsx"),
			("表名", "FilterSeniorSetting"),
			("语句", "select BinData from `FilterSeniorSetting`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_menu.db", "select BinData from `FilterSeniorSetting`");
	}

	public static IReadOnlyList<FilterSeniorSetting>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FilterSeniorSetting> readOnlyList = (IReadOnlyList<FilterSeniorSetting>)ConfigCommon.GetConfig("FilterSeniorSettingAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FilterSeniorSetting> list = new List<FilterSeniorSetting>();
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
			FilterSeniorSetting rootAsFilterSeniorSetting = FilterSeniorSetting.GetRootAsFilterSeniorSetting(new ByteBuffer(array));
			list.Add(rootAsFilterSeniorSetting);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FilterSeniorSettingAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
