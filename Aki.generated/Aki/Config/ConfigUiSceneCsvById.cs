using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigUiSceneCsvById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_uiscene.db";

	private const string FILE = "u.UI场景.csv";

	private const string TABLE = "UiSceneCsv";

	private const string COMMAND = "select BinData from `UiSceneCsv` where Id=?";

	private const string KEY_PREFIX = "UiSceneCsvById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigUiSceneCsvById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_uiscene.db"),
			("文件", "u.UI场景.csv"),
			("表名", "UiSceneCsv"),
			("语句", "select BinData from `UiSceneCsv` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_uiscene.db", "select BinData from `UiSceneCsv` where Id=?");
	}

	public static UiSceneCsv? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("UiSceneCsvById#" + p0Id);
			if (configBuffer != null)
			{
				return UiSceneCsv.GetRootAsUiSceneCsv(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		UiSceneCsv rootAsUiSceneCsv = UiSceneCsv.GetRootAsUiSceneCsv(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("UiSceneCsvById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsUiSceneCsv;
	}
}
