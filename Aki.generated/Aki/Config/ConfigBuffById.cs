using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBuffById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_buff.db";

	private const string FILE = "b.Buff.xlsx";

	private const string TABLE = "Buff";

	private const string COMMAND = "select BinData from `Buff` where Id=?";

	private const string KEY_PREFIX = "BuffById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBuffById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_buff.db"),
			("文件", "b.Buff.xlsx"),
			("表名", "Buff"),
			("语句", "select BinData from `Buff` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_buff.db", "select BinData from `Buff` where Id=?");
	}

	public static Buff? GetConfig(long p0Id, bool useCache = true)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BuffById"}#{p0Id}");
			if (configBuffer != null)
			{
				return Buff.GetRootAsBuff(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindFloat64(HandleId, 1, (double)p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		Buff rootAsBuff = Buff.GetRootAsBuff(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BuffById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBuff;
	}
}
