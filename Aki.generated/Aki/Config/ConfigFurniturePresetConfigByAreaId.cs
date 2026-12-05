using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFurniturePresetConfigByAreaId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_furniture.db";

	private const string FILE = "j.家具DIY玩法.xlsx";

	private const string TABLE = "FurniturePresetConfig";

	private const string COMMAND = "select BinData from `FurniturePresetConfig` where AreaId=?";

	private const string KEY_PREFIX = "FurniturePresetConfigByAreaId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFurniturePresetConfigByAreaId()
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
			("表名", "FurniturePresetConfig"),
			("语句", "select BinData from `FurniturePresetConfig` where AreaId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_furniture.db", "select BinData from `FurniturePresetConfig` where AreaId=?");
	}

	public static FurniturePresetConfig? GetConfig(int p0AreaId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FurniturePresetConfigByAreaId"}#{p0AreaId}");
			if (configBuffer != null)
			{
				return FurniturePresetConfig.GetRootAsFurniturePresetConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("AreaId", (object)p0AreaId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0AreaId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FurniturePresetConfig rootAsFurniturePresetConfig = FurniturePresetConfig.GetRootAsFurniturePresetConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FurniturePresetConfigByAreaId"}#{p0AreaId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFurniturePresetConfig;
	}
}
