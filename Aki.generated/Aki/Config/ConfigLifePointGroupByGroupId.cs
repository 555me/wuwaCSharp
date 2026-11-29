using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLifePointGroupByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_lifepoint.db";

	private const string FILE = "y.溢彩画.xlsx";

	private const string TABLE = "LifePointGroup";

	private const string COMMAND = "select BinData from `LifePointGroup` where GroupId=?";

	private const string KEY_PREFIX = "LifePointGroupByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLifePointGroupByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_lifepoint.db"),
			("文件", "y.溢彩画.xlsx"),
			("表名", "LifePointGroup"),
			("语句", "select BinData from `LifePointGroup` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_lifepoint.db", "select BinData from `LifePointGroup` where GroupId=?");
	}

	public static LifePointGroup? GetConfig(int p0GroupId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"LifePointGroupByGroupId"}#{p0GroupId}");
			if (configBuffer != null)
			{
				return LifePointGroup.GetRootAsLifePointGroup(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		LifePointGroup rootAsLifePointGroup = LifePointGroup.GetRootAsLifePointGroup(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"LifePointGroupByGroupId"}#{p0GroupId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLifePointGroup;
	}
}
