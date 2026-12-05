using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbpMontageDataById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_abpmontagedata.db";

	private const string FILE = "k.可视化编辑/c.Csv/a.ABP蒙太奇映射表/*.csv*";

	private const string TABLE = "AbpMontageData";

	private const string COMMAND = "select BinData from `AbpMontageData` where Id=?";

	private const string KEY_PREFIX = "AbpMontageDataById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbpMontageDataById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_abpmontagedata.db"),
			("文件", "k.可视化编辑/c.Csv/a.ABP蒙太奇映射表/*.csv*"),
			("表名", "AbpMontageData"),
			("语句", "select BinData from `AbpMontageData` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_abpmontagedata.db", "select BinData from `AbpMontageData` where Id=?");
	}

	public static AbpMontageData? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AbpMontageDataById"}#{p0Id}");
			if (configBuffer != null)
			{
				return AbpMontageData.GetRootAsAbpMontageData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AbpMontageData rootAsAbpMontageData = AbpMontageData.GetRootAsAbpMontageData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AbpMontageDataById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAbpMontageData;
	}
}
