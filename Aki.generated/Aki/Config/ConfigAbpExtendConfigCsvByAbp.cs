using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbpExtendConfigCsvByAbp : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_abpextendconfigcsv.db";

	private const string FILE = "k.可视化编辑/c.Csv/a.ABP配置扩展表/*.csv*";

	private const string TABLE = "AbpExtendConfigCsv";

	private const string COMMAND = "select BinData from `AbpExtendConfigCsv` where Abp=?";

	private const string KEY_PREFIX = "AbpExtendConfigCsvByAbp";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbpExtendConfigCsvByAbp()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_abpextendconfigcsv.db"),
			("文件", "k.可视化编辑/c.Csv/a.ABP配置扩展表/*.csv*"),
			("表名", "AbpExtendConfigCsv"),
			("语句", "select BinData from `AbpExtendConfigCsv` where Abp=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_abpextendconfigcsv.db", "select BinData from `AbpExtendConfigCsv` where Abp=?");
	}

	public static IReadOnlyList<AbpExtendConfigCsv>? GetConfigList(string p0Abp, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AbpExtendConfigCsv> readOnlyList = (IReadOnlyList<AbpExtendConfigCsv>)ConfigCommon.GetConfig("AbpExtendConfigCsvByAbp#" + p0Abp);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Abp", (object)p0Abp));
		if (!ConfigCommon.BindString(HandleId, 1, p0Abp, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AbpExtendConfigCsv> list = new List<AbpExtendConfigCsv>();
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
			AbpExtendConfigCsv rootAsAbpExtendConfigCsv = AbpExtendConfigCsv.GetRootAsAbpExtendConfigCsv(new ByteBuffer(array));
			list.Add(rootAsAbpExtendConfigCsv);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AbpExtendConfigCsvByAbp#" + p0Abp, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
