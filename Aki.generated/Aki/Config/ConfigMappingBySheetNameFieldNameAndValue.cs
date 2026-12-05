using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMappingBySheetNameFieldNameAndValue : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mapping.db";

	private const string FILE = "s.数据枚举对应关系.xlsx";

	private const string TABLE = "Mapping";

	private const string COMMAND = "select BinData from `Mapping` where SheetName=? AND FieldName=? AND Value=?";

	private const string KEY_PREFIX = "MappingBySheetNameFieldNameAndValue";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMappingBySheetNameFieldNameAndValue()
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
			("语句", "select BinData from `Mapping` where SheetName=? AND FieldName=? AND Value=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mapping.db", "select BinData from `Mapping` where SheetName=? AND FieldName=? AND Value=?");
	}

	public static Mapping? GetConfig(string p0SheetName, string p1FieldName, int p2Value, bool useCache = true)
	{
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MappingBySheetNameFieldNameAndValue"}#{p0SheetName}#{p1FieldName}#{p2Value}");
			if (configBuffer != null)
			{
				return Mapping.GetRootAsMapping(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SheetName", (object)p0SheetName));
		((List<(string, object)>)(object)LogPair).Add(("FieldName", (object)p1FieldName));
		((List<(string, object)>)(object)LogPair).Add(("Value", (object)p2Value));
		if (!ConfigCommon.BindString(HandleId, 1, p0SheetName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1FieldName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2Value, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		Mapping rootAsMapping = Mapping.GetRootAsMapping(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MappingBySheetNameFieldNameAndValue"}#{p0SheetName}#{p1FieldName}#{p2Value}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMapping;
	}
}
