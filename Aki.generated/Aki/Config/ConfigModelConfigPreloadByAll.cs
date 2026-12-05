using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigModelConfigPreloadByAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_model_config_preload.db";

	private const string FILE = "Preload/ModelConfigPreload.csv";

	private const string TABLE = "ModelConfigPreload";

	private const string COMMAND = "select BinData from `ModelConfigPreload`";

	private const string KEY_PREFIX = "ModelConfigPreloadByAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigModelConfigPreloadByAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_model_config_preload.db"),
			("文件", "Preload/ModelConfigPreload.csv"),
			("表名", "ModelConfigPreload"),
			("语句", "select BinData from `ModelConfigPreload`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_model_config_preload.db", "select BinData from `ModelConfigPreload`");
	}

	public static IReadOnlyList<ModelConfigPreload>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ModelConfigPreload> readOnlyList = (IReadOnlyList<ModelConfigPreload>)ConfigCommon.GetConfig("ModelConfigPreloadByAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ModelConfigPreload> list = new List<ModelConfigPreload>();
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
			ModelConfigPreload rootAsModelConfigPreload = ModelConfigPreload.GetRootAsModelConfigPreload(new ByteBuffer(array));
			list.Add(rootAsModelConfigPreload);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ModelConfigPreloadByAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
