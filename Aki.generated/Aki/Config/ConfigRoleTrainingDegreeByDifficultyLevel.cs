using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTrainingDegreeByDifficultyLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletrainingdegree.db";

	private const string FILE = "j.角色练度标准.xlsx";

	private const string TABLE = "RoleTrainingDegree";

	private const string COMMAND = "select BinData from `RoleTrainingDegree` where DifficultyLevel = ?";

	private const string KEY_PREFIX = "RoleTrainingDegreeByDifficultyLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTrainingDegreeByDifficultyLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roletrainingdegree.db"),
			("文件", "j.角色练度标准.xlsx"),
			("表名", "RoleTrainingDegree"),
			("语句", "select BinData from `RoleTrainingDegree` where DifficultyLevel = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletrainingdegree.db", "select BinData from `RoleTrainingDegree` where DifficultyLevel = ?");
	}

	public static RoleTrainingDegree? GetConfig(int p0DifficultyLevel, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoleTrainingDegreeByDifficultyLevel"}#{p0DifficultyLevel}");
			if (configBuffer != null)
			{
				return RoleTrainingDegree.GetRootAsRoleTrainingDegree(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("DifficultyLevel", (object)p0DifficultyLevel));
		if (!ConfigCommon.BindInt(HandleId, 1, p0DifficultyLevel, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoleTrainingDegree rootAsRoleTrainingDegree = RoleTrainingDegree.GetRootAsRoleTrainingDegree(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoleTrainingDegreeByDifficultyLevel"}#{p0DifficultyLevel}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoleTrainingDegree;
	}
}
