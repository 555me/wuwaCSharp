using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigItemHandBookTypeById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_handbook.db";

	private const string FILE = "t.图鉴系统.xlsx";

	private const string TABLE = "ItemHandBookType";

	private const string COMMAND = "select BinData from `ItemHandBookType` where Id=?";

	private const string KEY_PREFIX = "ItemHandBookTypeById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigItemHandBookTypeById()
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
			("表名", "ItemHandBookType"),
			("语句", "select BinData from `ItemHandBookType` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_handbook.db", "select BinData from `ItemHandBookType` where Id=?");
	}

	public static ItemHandBookType? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ItemHandBookTypeById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ItemHandBookType.GetRootAsItemHandBookType(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ItemHandBookType rootAsItemHandBookType = ItemHandBookType.GetRootAsItemHandBookType(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ItemHandBookTypeById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsItemHandBookType;
	}
}
