using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntranceIconTagById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_component_config.db";

	private const string FILE = "t.通用组件配置.xlsx";

	private const string TABLE = "EntranceIconTag";

	private const string COMMAND = "select BinData from `EntranceIconTag` where Id=?";

	private const string KEY_PREFIX = "EntranceIconTagById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntranceIconTagById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_component_config.db"),
			("文件", "t.通用组件配置.xlsx"),
			("表名", "EntranceIconTag"),
			("语句", "select BinData from `EntranceIconTag` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_component_config.db", "select BinData from `EntranceIconTag` where Id=?");
	}

	public static EntranceIconTag? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("EntranceIconTagById#" + p0Id);
			if (configBuffer != null)
			{
				return EntranceIconTag.GetRootAsEntranceIconTag(configBuffer);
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
		EntranceIconTag rootAsEntranceIconTag = EntranceIconTag.GetRootAsEntranceIconTag(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("EntranceIconTagById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEntranceIconTag;
	}
}
