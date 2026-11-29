using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEncircleMapByMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_encircle.db";

	private const string FILE = "j.界面围剿.xlsx";

	private const string TABLE = "EncircleMap";

	private const string COMMAND = "select BinData from `EncircleMap` where MapId=?";

	private const string KEY_PREFIX = "EncircleMapByMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEncircleMapByMapId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_encircle.db"),
			("文件", "j.界面围剿.xlsx"),
			("表名", "EncircleMap"),
			("语句", "select BinData from `EncircleMap` where MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_encircle.db", "select BinData from `EncircleMap` where MapId=?");
	}

	public static IReadOnlyList<EncircleMap>? GetConfigList(int p0MapID, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EncircleMap> readOnlyList = (IReadOnlyList<EncircleMap>)ConfigCommon.GetConfig($"{"EncircleMapByMapId"}#{p0MapID}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapID", (object)p0MapID));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapID, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<EncircleMap> list = new List<EncircleMap>();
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
			EncircleMap rootAsEncircleMap = EncircleMap.GetRootAsEncircleMap(new ByteBuffer(array));
			list.Add(rootAsEncircleMap);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"EncircleMapByMapId"}#{p0MapID}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
