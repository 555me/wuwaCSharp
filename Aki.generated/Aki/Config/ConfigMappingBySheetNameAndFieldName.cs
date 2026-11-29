using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMappingBySheetNameAndFieldName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mapping.db";

	private const string FILE = "s.数据枚举对应关系.xlsx";

	private const string TABLE = "Mapping";

	private const string COMMAND = "select BinData from `Mapping` where SheetName=? AND FieldName=?";

	private const string KEY_PREFIX = "MappingBySheetNameAndFieldName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMappingBySheetNameAndFieldName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mapping.db"),
			("文件", "s.数据枚举对应关系.xlsx"),
			("表名", "Mapping"),
			("语句", "select BinData from `Mapping` where SheetName=? AND FieldName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mapping.db", "select BinData from `Mapping` where SheetName=? AND FieldName=?");
	}

	public static IReadOnlyList<Mapping>? GetConfigList(string p0SheetName, string p1FieldName, bool useCache = true)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Mapping> readOnlyList = (IReadOnlyList<Mapping>)ConfigCommon.GetConfig($"{"MappingBySheetNameAndFieldName"}#{p0SheetName}#{p1FieldName}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SheetName", (object)p0SheetName));
		((List<(string, object)>)(object)LogPair).Add(("FieldName", (object)p1FieldName));
		if (!ConfigCommon.BindString(HandleId, 1, p0SheetName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1FieldName, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Mapping> list = new List<Mapping>();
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
			Mapping rootAsMapping = Mapping.GetRootAsMapping(new ByteBuffer(array));
			list.Add(rootAsMapping);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MappingBySheetNameAndFieldName"}#{p0SheetName}#{p1FieldName}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
