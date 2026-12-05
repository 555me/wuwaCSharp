using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGeographyHandBookByTabTypeAndType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_handbook.db";

	private const string FILE = "t.图鉴系统.xlsx";

	private const string TABLE = "GeographyHandBook";

	private const string COMMAND = "select BinData from `GeographyHandBook` where GeographyTabType=? and Type=?";

	private const string KEY_PREFIX = "GeographyHandBookByTabTypeAndType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGeographyHandBookByTabTypeAndType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_handbook.db"),
			("文件", "t.图鉴系统.xlsx"),
			("表名", "GeographyHandBook"),
			("语句", "select BinData from `GeographyHandBook` where GeographyTabType=? and Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_handbook.db", "select BinData from `GeographyHandBook` where GeographyTabType=? and Type=?");
	}

	public static IReadOnlyList<GeographyHandBook>? GetConfigList(int p0GeographyTabType, int p1Type, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GeographyHandBook> readOnlyList = (IReadOnlyList<GeographyHandBook>)ConfigCommon.GetConfig($"{"GeographyHandBookByTabTypeAndType"}#{p0GeographyTabType}#{p1Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GeographyTabType", (object)p0GeographyTabType));
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p1Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GeographyTabType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<GeographyHandBook> list = new List<GeographyHandBook>();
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
			GeographyHandBook rootAsGeographyHandBook = GeographyHandBook.GetRootAsGeographyHandBook(new ByteBuffer(array));
			list.Add(rootAsGeographyHandBook);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"GeographyHandBookByTabTypeAndType"}#{p0GeographyTabType}#{p1Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
