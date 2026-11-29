using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAvignonStageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_avignon.db";

	private const string FILE = "a.阿维纽林神学院.xlsx";

	private const string TABLE = "AvignonStage";

	private const string COMMAND = "select BinData from `AvignonStage`";

	private const string KEY_PREFIX = "AvignonStageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAvignonStageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_avignon.db"),
			("文件", "a.阿维纽林神学院.xlsx"),
			("表名", "AvignonStage"),
			("语句", "select BinData from `AvignonStage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_avignon.db", "select BinData from `AvignonStage`");
	}

	public static IReadOnlyList<AvignonStage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AvignonStage> readOnlyList = (IReadOnlyList<AvignonStage>)ConfigCommon.GetConfig("AvignonStageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AvignonStage> list = new List<AvignonStage>();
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
			AvignonStage rootAsAvignonStage = AvignonStage.GetRootAsAvignonStage(new ByteBuffer(array));
			list.Add(rootAsAvignonStage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AvignonStageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
