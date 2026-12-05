using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorLoadProjectAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motordiy.db";

	private const string FILE = "m.摩托车自定义.xlsx";

	private const string TABLE = "MotorLoadProject";

	private const string COMMAND = "select BinData from `MotorLoadProject`";

	private const string KEY_PREFIX = "MotorLoadProjectAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorLoadProjectAll()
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
			("表名", "MotorLoadProject"),
			("语句", "select BinData from `MotorLoadProject`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motordiy.db", "select BinData from `MotorLoadProject`");
	}

	public static IReadOnlyList<MotorLoadProject>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorLoadProject> readOnlyList = (IReadOnlyList<MotorLoadProject>)ConfigCommon.GetConfig("MotorLoadProjectAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorLoadProject> list = new List<MotorLoadProject>();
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
			MotorLoadProject rootAsMotorLoadProject = MotorLoadProject.GetRootAsMotorLoadProject(new ByteBuffer(array));
			list.Add(rootAsMotorLoadProject);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorLoadProjectAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
