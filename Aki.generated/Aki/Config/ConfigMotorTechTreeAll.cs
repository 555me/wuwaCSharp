using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorTechTreeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motor.db";

	private const string FILE = "m.摩托车.xlsx";

	private const string TABLE = "MotorTechTree";

	private const string COMMAND = "select BinData from `MotorTechTree`";

	private const string KEY_PREFIX = "MotorTechTreeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorTechTreeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motor.db"),
			("文件", "m.摩托车.xlsx"),
			("表名", "MotorTechTree"),
			("语句", "select BinData from `MotorTechTree`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motor.db", "select BinData from `MotorTechTree`");
	}

	public static IReadOnlyList<MotorTechTree>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorTechTree> readOnlyList = (IReadOnlyList<MotorTechTree>)ConfigCommon.GetConfig("MotorTechTreeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorTechTree> list = new List<MotorTechTree>();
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
			MotorTechTree rootAsMotorTechTree = MotorTechTree.GetRootAsMotorTechTree(new ByteBuffer(array));
			list.Add(rootAsMotorTechTree);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorTechTreeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
