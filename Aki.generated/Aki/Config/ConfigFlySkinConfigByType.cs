using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFlySkinConfigByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skin.db";

	private const string FILE = "p.皮肤外观.xlsx";

	private const string TABLE = "FlySkinConfig";

	private const string COMMAND = "select BinData from `FlySkinConfig` where SkinType=?";

	private const string KEY_PREFIX = "FlySkinConfigByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFlySkinConfigByType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_skin.db"),
			("文件", "p.皮肤外观.xlsx"),
			("表名", "FlySkinConfig"),
			("语句", "select BinData from `FlySkinConfig` where SkinType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skin.db", "select BinData from `FlySkinConfig` where SkinType=?");
	}

	public static IReadOnlyList<FlySkinConfig>? GetConfigList(int p0SkinType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FlySkinConfig> readOnlyList = (IReadOnlyList<FlySkinConfig>)ConfigCommon.GetConfig($"{"FlySkinConfigByType"}#{p0SkinType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SkinType", (object)p0SkinType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SkinType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FlySkinConfig> list = new List<FlySkinConfig>();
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
			FlySkinConfig rootAsFlySkinConfig = FlySkinConfig.GetRootAsFlySkinConfig(new ByteBuffer(array));
			list.Add(rootAsFlySkinConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FlySkinConfigByType"}#{p0SkinType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
