using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaLevelByModelId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲养成.xlsx";

	private const string TABLE = "MechaLevel";

	private const string COMMAND = "select BinData from `MechaLevel` where ModelId=?";

	private const string KEY_PREFIX = "MechaLevelByModelId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaLevelByModelId()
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
			("语句", "select BinData from `MechaLevel` where ModelId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaLevel` where ModelId=?");
	}

	public static IReadOnlyList<MechaLevel>? GetConfigList(int p0ModelId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaLevel> readOnlyList = (IReadOnlyList<MechaLevel>)ConfigCommon.GetConfig($"{"MechaLevelByModelId"}#{p0ModelId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ModelId", (object)p0ModelId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ModelId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MechaLevel> list = new List<MechaLevel>();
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
			MechaLevel rootAsMechaLevel = MechaLevel.GetRootAsMechaLevel(new ByteBuffer(array));
			list.Add(rootAsMechaLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MechaLevelByModelId"}#{p0ModelId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
