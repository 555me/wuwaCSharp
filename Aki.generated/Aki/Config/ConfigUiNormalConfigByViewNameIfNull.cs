using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigUiNormalConfigByViewNameIfNull : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ui.db";

	private const string FILE = "u.UiNormal层级队列配置.csv";

	private const string TABLE = "UiNormalConfig";

	private const string COMMAND = "select BinData from `UiNormalConfig` where ViewName = ? AND (SELECT count(0) from `UiNormalConfig` WHERE ViewName = ?) > 0 OR ViewName = \"DefaultView\" AND (SELECT count(0) from `UiNormalConfig` WHERE ViewName = ?) <= 0";

	private const string KEY_PREFIX = "UiNormalConfigByViewNameIfNull";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigUiNormalConfigByViewNameIfNull()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ui.db"),
			("文件", "u.UiNormal层级队列配置.csv"),
			("表名", "UiNormalConfig"),
			("语句", "select BinData from `UiNormalConfig` where ViewName = ? AND (SELECT count(0) from `UiNormalConfig` WHERE ViewName = ?) > 0 OR ViewName = \"DefaultView\" AND (SELECT count(0) from `UiNormalConfig` WHERE ViewName = ?) <= 0")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ui.db", "select BinData from `UiNormalConfig` where ViewName = ? AND (SELECT count(0) from `UiNormalConfig` WHERE ViewName = ?) > 0 OR ViewName = \"DefaultView\" AND (SELECT count(0) from `UiNormalConfig` WHERE ViewName = ?) <= 0");
	}

	public static UiNormalConfig? GetConfig(string p0ViewName, string p1ViewName, string p2ViewName, bool useCache = true)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"UiNormalConfigByViewNameIfNull"}#{p0ViewName}#{p1ViewName}#{p2ViewName}");
			if (configBuffer != null)
			{
				return UiNormalConfig.GetRootAsUiNormalConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ViewName", (object)p0ViewName));
		((List<(string, object)>)(object)LogPair).Add(("ViewName", (object)p1ViewName));
		((List<(string, object)>)(object)LogPair).Add(("ViewName", (object)p2ViewName));
		if (!ConfigCommon.BindString(HandleId, 1, p0ViewName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1ViewName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 3, p2ViewName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		UiNormalConfig rootAsUiNormalConfig = UiNormalConfig.GetRootAsUiNormalConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"UiNormalConfigByViewNameIfNull"}#{p0ViewName}#{p1ViewName}#{p2ViewName}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsUiNormalConfig;
	}
}
