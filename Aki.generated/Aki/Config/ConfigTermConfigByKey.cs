using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTermConfigByKey : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_term.db";

	private const string FILE = "s.术语/*.csv*";

	private const string TABLE = "TermConfig";

	private const string COMMAND = "select BinData from `TermConfig` where Term=?";

	private const string KEY_PREFIX = "TermConfigByKey";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTermConfigByKey()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_term.db"),
			("文件", "s.术语/*.csv*"),
			("表名", "TermConfig"),
			("语句", "select BinData from `TermConfig` where Term=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_term.db", "select BinData from `TermConfig` where Term=?");
	}

	public static TermConfig? GetConfig(string p0Term, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("TermConfigByKey#" + p0Term);
			if (configBuffer != null)
			{
				return TermConfig.GetRootAsTermConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Term", (object)p0Term));
		if (!ConfigCommon.BindString(HandleId, 1, p0Term, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TermConfig rootAsTermConfig = TermConfig.GetRootAsTermConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("TermConfigByKey#" + p0Term, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTermConfig;
	}
}
