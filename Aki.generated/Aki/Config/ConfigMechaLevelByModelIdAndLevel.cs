using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaLevelByModelIdAndLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲养成.xlsx";

	private const string TABLE = "MechaLevel";

	private const string COMMAND = "select BinData from `MechaLevel` where ModelId=? And Level=?";

	private const string KEY_PREFIX = "MechaLevelByModelIdAndLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaLevelByModelIdAndLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲养成.xlsx"),
			("表名", "MechaLevel"),
			("语句", "select BinData from `MechaLevel` where ModelId=? And Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaLevel` where ModelId=? And Level=?");
	}

	public static MechaLevel? GetConfig(int p0ModelId, int p1Level, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MechaLevelByModelIdAndLevel"}#{p0ModelId}#{p1Level}");
			if (configBuffer != null)
			{
				return MechaLevel.GetRootAsMechaLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ModelId", (object)p0ModelId));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ModelId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MechaLevel rootAsMechaLevel = MechaLevel.GetRootAsMechaLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MechaLevelByModelIdAndLevel"}#{p0ModelId}#{p1Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMechaLevel;
	}
}
