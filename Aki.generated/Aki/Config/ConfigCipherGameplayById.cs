using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCipherGameplayById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ciphergameplay.db";

	private const string FILE = "k.可视化编辑/c.Csv/u.UI玩法/m.密码锁/*.csv*";

	private const string TABLE = "CipherGameplay";

	private const string COMMAND = "select BinData from `CipherGameplay` where Id=?";

	private const string KEY_PREFIX = "CipherGameplayById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCipherGameplayById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ciphergameplay.db"),
			("文件", "k.可视化编辑/c.Csv/u.UI玩法/m.密码锁/*.csv*"),
			("表名", "CipherGameplay"),
			("语句", "select BinData from `CipherGameplay` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ciphergameplay.db", "select BinData from `CipherGameplay` where Id=?");
	}

	public static CipherGameplay? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("CipherGameplayById#" + p0Id);
			if (configBuffer != null)
			{
				return CipherGameplay.GetRootAsCipherGameplay(configBuffer);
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
		CipherGameplay rootAsCipherGameplay = CipherGameplay.GetRootAsCipherGameplay(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("CipherGameplayById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCipherGameplay;
	}
}
