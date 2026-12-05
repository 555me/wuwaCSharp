using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorAttrAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motor.db";

	private const string FILE = "m.摩托车.xlsx";

	private const string TABLE = "MotorAttr";

	private const string COMMAND = "select BinData from `MotorAttr`";

	private const string KEY_PREFIX = "MotorAttrAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorAttrAll()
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
			("表名", "MotorAttr"),
			("语句", "select BinData from `MotorAttr`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motor.db", "select BinData from `MotorAttr`");
	}

	public static IReadOnlyList<MotorAttr>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorAttr> readOnlyList = (IReadOnlyList<MotorAttr>)ConfigCommon.GetConfig("MotorAttrAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorAttr> list = new List<MotorAttr>();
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
			MotorAttr rootAsMotorAttr = MotorAttr.GetRootAsMotorAttr(new ByteBuffer(array));
			list.Add(rootAsMotorAttr);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorAttrAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
