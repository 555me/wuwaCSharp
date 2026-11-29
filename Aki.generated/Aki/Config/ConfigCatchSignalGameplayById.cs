using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCatchSignalGameplayById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_catchsignalgameplay.db";

	private const string FILE = "k.可视化编辑/c.Csv/m.捕获信号玩法配置/*.csv*";

	private const string TABLE = "CatchSignalGameplay";

	private const string COMMAND = "select BinData from `CatchSignalGameplay` where Id=?";

	private const string KEY_PREFIX = "CatchSignalGameplayById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCatchSignalGameplayById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_catchsignalgameplay.db"),
			("文件", "k.可视化编辑/c.Csv/m.捕获信号玩法配置/*.csv*"),
			("表名", "CatchSignalGameplay"),
			("语句", "select BinData from `CatchSignalGameplay` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_catchsignalgameplay.db", "select BinData from `CatchSignalGameplay` where Id=?");
	}

	public static CatchSignalGameplay? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("CatchSignalGameplayById#" + p0Id);
			if (configBuffer != null)
			{
				return CatchSignalGameplay.GetRootAsCatchSignalGameplay(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		CatchSignalGameplay rootAsCatchSignalGameplay = CatchSignalGameplay.GetRootAsCatchSignalGameplay(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("CatchSignalGameplayById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCatchSignalGameplay;
	}
}
