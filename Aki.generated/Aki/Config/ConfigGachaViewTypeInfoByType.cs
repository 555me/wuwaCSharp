using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGachaViewTypeInfoByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gacha.db";

	private const string FILE = "c.抽卡.xlsx";

	private const string TABLE = "GachaViewTypeInfo";

	private const string COMMAND = "select BinData from `GachaViewTypeInfo` where Type=?";

	private const string KEY_PREFIX = "GachaViewTypeInfoByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGachaViewTypeInfoByType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gacha.db"),
			("文件", "c.抽卡.xlsx"),
			("表名", "GachaViewTypeInfo"),
			("语句", "select BinData from `GachaViewTypeInfo` where Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gacha.db", "select BinData from `GachaViewTypeInfo` where Type=?");
	}

	public static GachaViewTypeInfo? GetConfig(int p0Type, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GachaViewTypeInfoByType"}#{p0Type}");
			if (configBuffer != null)
			{
				return GachaViewTypeInfo.GetRootAsGachaViewTypeInfo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p0Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Type, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GachaViewTypeInfo rootAsGachaViewTypeInfo = GachaViewTypeInfo.GetRootAsGachaViewTypeInfo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GachaViewTypeInfoByType"}#{p0Type}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGachaViewTypeInfo;
	}
}
