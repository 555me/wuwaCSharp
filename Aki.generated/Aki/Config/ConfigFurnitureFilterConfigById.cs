using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFurnitureFilterConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_furniture.db";

	private const string FILE = "j.家具DIY玩法.xlsx";

	private const string TABLE = "FurnitureFilterConfig";

	private const string COMMAND = "select BinData from `FurnitureFilterConfig` where Id=?";

	private const string KEY_PREFIX = "FurnitureFilterConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFurnitureFilterConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_furniture.db"),
			("文件", "j.家具DIY玩法.xlsx"),
			("表名", "FurnitureFilterConfig"),
			("语句", "select BinData from `FurnitureFilterConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_furniture.db", "select BinData from `FurnitureFilterConfig` where Id=?");
	}

	public static FurnitureFilterConfig? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FurnitureFilterConfigById"}#{p0Id}");
			if (configBuffer != null)
			{
				return FurnitureFilterConfig.GetRootAsFurnitureFilterConfig(configBuffer);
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
		FurnitureFilterConfig rootAsFurnitureFilterConfig = FurnitureFilterConfig.GetRootAsFurnitureFilterConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FurnitureFilterConfigById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFurnitureFilterConfig;
	}
}
