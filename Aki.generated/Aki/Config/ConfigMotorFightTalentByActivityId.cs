using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorFightTalentByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorfight.db";

	private const string FILE = "m.摩托战斗_局外.xlsx";

	private const string TABLE = "MotorFightTalent";

	private const string COMMAND = "select BinData from `MotorFightTalent` where ActivityId=?";

	private const string KEY_PREFIX = "MotorFightTalentByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorFightTalentByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorfight.db"),
			("文件", "m.摩托战斗_局外.xlsx"),
			("表名", "MotorFightTalent"),
			("语句", "select BinData from `MotorFightTalent` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorfight.db", "select BinData from `MotorFightTalent` where ActivityId=?");
	}

	public static IReadOnlyList<MotorFightTalent>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorFightTalent> readOnlyList = (IReadOnlyList<MotorFightTalent>)ConfigCommon.GetConfig($"{"MotorFightTalentByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MotorFightTalent> list = new List<MotorFightTalent>();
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
			MotorFightTalent rootAsMotorFightTalent = MotorFightTalent.GetRootAsMotorFightTalent(new ByteBuffer(array));
			list.Add(rootAsMotorFightTalent);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MotorFightTalentByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
