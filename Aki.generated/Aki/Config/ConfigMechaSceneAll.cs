using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaSceneAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲.xlsx";

	private const string TABLE = "MechaScene";

	private const string COMMAND = "select BinData from `MechaScene`";

	private const string KEY_PREFIX = "MechaSceneAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaSceneAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲.xlsx"),
			("表名", "MechaScene"),
			("语句", "select BinData from `MechaScene`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaScene`");
	}

	public static IReadOnlyList<MechaScene>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaScene> readOnlyList = (IReadOnlyList<MechaScene>)ConfigCommon.GetConfig("MechaSceneAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaScene> list = new List<MechaScene>();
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
			MechaScene rootAsMechaScene = MechaScene.GetRootAsMechaScene(new ByteBuffer(array));
			list.Add(rootAsMechaScene);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaSceneAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
