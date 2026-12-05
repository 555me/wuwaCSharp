using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFuncMenuReplaceInstSubType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roulette.db";

	private const string FILE = "l.轮盘.xlsx";

	private const string TABLE = "FuncMenuReplace";

	private const string COMMAND = "select BinData from `FuncMenuReplace` where InstSubType=?";

	private const string KEY_PREFIX = "FuncMenuReplaceInstSubType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFuncMenuReplaceInstSubType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roulette.db"),
			("文件", "l.轮盘.xlsx"),
			("表名", "FuncMenuReplace"),
			("语句", "select BinData from `FuncMenuReplace` where InstSubType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roulette.db", "select BinData from `FuncMenuReplace` where InstSubType=?");
	}

	public static FuncMenuReplace? GetConfig(int p0InstSubType, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FuncMenuReplaceInstSubType"}#{p0InstSubType}");
			if (configBuffer != null)
			{
				return FuncMenuReplace.GetRootAsFuncMenuReplace(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InstSubType", (object)p0InstSubType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InstSubType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FuncMenuReplace rootAsFuncMenuReplace = FuncMenuReplace.GetRootAsFuncMenuReplace(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FuncMenuReplaceInstSubType"}#{p0InstSubType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFuncMenuReplace;
	}
}
