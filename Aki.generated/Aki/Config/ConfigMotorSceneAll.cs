using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorSceneAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motordiy.db";

	private const string FILE = "m.摩托车自定义.xlsx";

	private const string TABLE = "MotorScene";

	private const string COMMAND = "select BinData from `MotorScene`";

	private const string KEY_PREFIX = "MotorSceneAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorSceneAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motordiy.db"),
			("文件", "m.摩托车自定义.xlsx"),
			("表名", "MotorScene"),
			("语句", "select BinData from `MotorScene`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motordiy.db", "select BinData from `MotorScene`");
	}

	public static IReadOnlyList<MotorScene>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorScene> readOnlyList = (IReadOnlyList<MotorScene>)ConfigCommon.GetConfig("MotorSceneAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorScene> list = new List<MotorScene>();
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
			MotorScene rootAsMotorScene = MotorScene.GetRootAsMotorScene(new ByteBuffer(array));
			list.Add(rootAsMotorScene);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorSceneAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
