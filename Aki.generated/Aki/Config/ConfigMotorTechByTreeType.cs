using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorTechByTreeType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motor.db";

	private const string FILE = "m.摩托车.xlsx";

	private const string TABLE = "MotorTech";

	private const string COMMAND = "select BinData from `MotorTech` where TreeType=?";

	private const string KEY_PREFIX = "MotorTechByTreeType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorTechByTreeType()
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
			("表名", "MotorTech"),
			("语句", "select BinData from `MotorTech` where TreeType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motor.db", "select BinData from `MotorTech` where TreeType=?");
	}

	public static IReadOnlyList<MotorTech>? GetConfigList(int p0TreeType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorTech> readOnlyList = (IReadOnlyList<MotorTech>)ConfigCommon.GetConfig($"{"MotorTechByTreeType"}#{p0TreeType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TreeType", (object)p0TreeType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TreeType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MotorTech> list = new List<MotorTech>();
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
			MotorTech rootAsMotorTech = MotorTech.GetRootAsMotorTech(new ByteBuffer(array));
			list.Add(rootAsMotorTech);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MotorTechByTreeType"}#{p0TreeType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
