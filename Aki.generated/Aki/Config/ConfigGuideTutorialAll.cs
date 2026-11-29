using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGuideTutorialAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_guide_new.db";

	private const string FILE = "y.引导(新).xlsx";

	private const string TABLE = "GuideTutorial";

	private const string COMMAND = "select BinData from `GuideTutorial`";

	private const string KEY_PREFIX = "GuideTutorialAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGuideTutorialAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_guide_new.db"),
			("文件", "y.引导(新).xlsx"),
			("表名", "GuideTutorial"),
			("语句", "select BinData from `GuideTutorial`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_guide_new.db", "select BinData from `GuideTutorial`");
	}

	public static IReadOnlyList<GuideTutorial>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GuideTutorial> readOnlyList = (IReadOnlyList<GuideTutorial>)ConfigCommon.GetConfig("GuideTutorialAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GuideTutorial> list = new List<GuideTutorial>();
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
			GuideTutorial rootAsGuideTutorial = GuideTutorial.GetRootAsGuideTutorial(new ByteBuffer(array));
			list.Add(rootAsGuideTutorial);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GuideTutorialAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
