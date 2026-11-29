using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLevelCustomPrimitiveDataAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_levelcustomprimitivedata.db";

	private const string FILE = "UniverseEditor/LevelPlay/CustomPrimitiveData_*";

	private const string TABLE = "LevelCustomPrimitiveData";

	private const string COMMAND = "select BinData from `LevelCustomPrimitiveData`";

	private const string KEY_PREFIX = "LevelCustomPrimitiveDataAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLevelCustomPrimitiveDataAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_levelcustomprimitivedata.db"),
			("文件", "UniverseEditor/LevelPlay/CustomPrimitiveData_*"),
			("表名", "LevelCustomPrimitiveData"),
			("语句", "select BinData from `LevelCustomPrimitiveData`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_levelcustomprimitivedata.db", "select BinData from `LevelCustomPrimitiveData`");
	}

	public static IReadOnlyList<LevelCustomPrimitiveData>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LevelCustomPrimitiveData> readOnlyList = (IReadOnlyList<LevelCustomPrimitiveData>)ConfigCommon.GetConfig("LevelCustomPrimitiveDataAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<LevelCustomPrimitiveData> list = new List<LevelCustomPrimitiveData>();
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
			LevelCustomPrimitiveData rootAsLevelCustomPrimitiveData = LevelCustomPrimitiveData.GetRootAsLevelCustomPrimitiveData(new ByteBuffer(array));
			list.Add(rootAsLevelCustomPrimitiveData);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LevelCustomPrimitiveDataAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
