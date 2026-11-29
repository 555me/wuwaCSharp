using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDragonPoolByCoreId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dragon_ball.db";

	private const string FILE = "m.鸣素体.xlsx";

	private const string TABLE = "DragonPool";

	private const string COMMAND = "select BinData from `DragonPool` where CoreId=?";

	private const string KEY_PREFIX = "DragonPoolByCoreId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDragonPoolByCoreId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dragon_ball.db"),
			("文件", "m.鸣素体.xlsx"),
			("表名", "DragonPool"),
			("语句", "select BinData from `DragonPool` where CoreId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dragon_ball.db", "select BinData from `DragonPool` where CoreId=?");
	}

	public static DragonPool? GetConfig(int p0CoreId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DragonPoolByCoreId"}#{p0CoreId}");
			if (configBuffer != null)
			{
				return DragonPool.GetRootAsDragonPool(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CoreId", (object)p0CoreId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CoreId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DragonPool rootAsDragonPool = DragonPool.GetRootAsDragonPool(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DragonPoolByCoreId"}#{p0CoreId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDragonPool;
	}

	public static IReadOnlyList<DragonPool>? GetConfigList(int p0CoreId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DragonPool> readOnlyList = (IReadOnlyList<DragonPool>)ConfigCommon.GetConfig($"{"DragonPoolByCoreId"}#{p0CoreId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CoreId", (object)p0CoreId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CoreId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DragonPool> list = new List<DragonPool>();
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
			DragonPool rootAsDragonPool = DragonPool.GetRootAsDragonPool(new ByteBuffer(array));
			list.Add(rootAsDragonPool);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DragonPoolByCoreId"}#{p0CoreId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
