using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoMonopolyPropertyTypeByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangomonopoly.db";

	private const string FILE = "t.团子大富翁.xlsx";

	private const string TABLE = "DangoMonopolyPropertyType";

	private const string COMMAND = "select BinData from `DangoMonopolyPropertyType` where PropertyType=?";

	private const string KEY_PREFIX = "DangoMonopolyPropertyTypeByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoMonopolyPropertyTypeByType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangomonopoly.db"),
			("文件", "t.团子大富翁.xlsx"),
			("表名", "DangoMonopolyPropertyType"),
			("语句", "select BinData from `DangoMonopolyPropertyType` where PropertyType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangomonopoly.db", "select BinData from `DangoMonopolyPropertyType` where PropertyType=?");
	}

	public static DangoMonopolyPropertyType? GetConfig(int p0PropertyType, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DangoMonopolyPropertyTypeByType"}#{p0PropertyType}");
			if (configBuffer != null)
			{
				return DangoMonopolyPropertyType.GetRootAsDangoMonopolyPropertyType(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PropertyType", (object)p0PropertyType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PropertyType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DangoMonopolyPropertyType rootAsDangoMonopolyPropertyType = DangoMonopolyPropertyType.GetRootAsDangoMonopolyPropertyType(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DangoMonopolyPropertyTypeByType"}#{p0PropertyType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDangoMonopolyPropertyType;
	}
}
