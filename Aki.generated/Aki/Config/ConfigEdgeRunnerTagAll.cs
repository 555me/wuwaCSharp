using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEdgeRunnerTagAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_edgerunner.db";

	private const string FILE = "b.边缘行者联动.xlsx";

	private const string TABLE = "EdgeRunnerTag";

	private const string COMMAND = "select BinData from `EdgeRunnerTag`";

	private const string KEY_PREFIX = "EdgeRunnerTagAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEdgeRunnerTagAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_edgerunner.db"),
			("文件", "b.边缘行者联动.xlsx"),
			("表名", "EdgeRunnerTag"),
			("语句", "select BinData from `EdgeRunnerTag`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_edgerunner.db", "select BinData from `EdgeRunnerTag`");
	}

	public static IReadOnlyList<EdgeRunnerTag>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EdgeRunnerTag> readOnlyList = (IReadOnlyList<EdgeRunnerTag>)ConfigCommon.GetConfig("EdgeRunnerTagAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EdgeRunnerTag> list = new List<EdgeRunnerTag>();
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
			EdgeRunnerTag rootAsEdgeRunnerTag = EdgeRunnerTag.GetRootAsEdgeRunnerTag(new ByteBuffer(array));
			list.Add(rootAsEdgeRunnerTag);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EdgeRunnerTagAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
