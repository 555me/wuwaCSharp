using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDollGrabItemComboCsvAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dollgrabitemcombocsv.db";

	private const string FILE = "k.可视化编辑/c.Csv/j.夹娃娃机物品组合/*.csv*";

	private const string TABLE = "DollGrabItemComboCsv";

	private const string COMMAND = "select BinData from `DollGrabItemComboCsv`";

	private const string KEY_PREFIX = "DollGrabItemComboCsvAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDollGrabItemComboCsvAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dollgrabitemcombocsv.db"),
			("文件", "k.可视化编辑/c.Csv/j.夹娃娃机物品组合/*.csv*"),
			("表名", "DollGrabItemComboCsv"),
			("语句", "select BinData from `DollGrabItemComboCsv`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dollgrabitemcombocsv.db", "select BinData from `DollGrabItemComboCsv`");
	}

	public static IReadOnlyList<DollGrabItemComboCsv>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DollGrabItemComboCsv> readOnlyList = (IReadOnlyList<DollGrabItemComboCsv>)ConfigCommon.GetConfig("DollGrabItemComboCsvAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DollGrabItemComboCsv> list = new List<DollGrabItemComboCsv>();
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
			DollGrabItemComboCsv rootAsDollGrabItemComboCsv = DollGrabItemComboCsv.GetRootAsDollGrabItemComboCsv(new ByteBuffer(array));
			list.Add(rootAsDollGrabItemComboCsv);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DollGrabItemComboCsvAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
