using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSimpleCombatDetailConfigBySimpleCombatIdAndSubTypeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_simplecombatdetailconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/s.SimpleCombat配置/*.csv*";

	private const string TABLE = "SimpleCombatDetailConfig";

	private const string COMMAND = "select BinData from `SimpleCombatDetailConfig` where SimpleCombatId=? and SubTypeId=?";

	private const string KEY_PREFIX = "SimpleCombatDetailConfigBySimpleCombatIdAndSubTypeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSimpleCombatDetailConfigBySimpleCombatIdAndSubTypeId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_simplecombatdetailconfig.db"),
			("文件", "k.可视化编辑/c.Csv/s.SimpleCombat配置/*.csv*"),
			("表名", "SimpleCombatDetailConfig"),
			("语句", "select BinData from `SimpleCombatDetailConfig` where SimpleCombatId=? and SubTypeId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_simplecombatdetailconfig.db", "select BinData from `SimpleCombatDetailConfig` where SimpleCombatId=? and SubTypeId=?");
	}

	public static SimpleCombatDetailConfig? GetConfig(int p0SimpleCombatId, int p1SubTypeId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SimpleCombatDetailConfigBySimpleCombatIdAndSubTypeId"}#{p0SimpleCombatId}#{p1SubTypeId}");
			if (configBuffer != null)
			{
				return SimpleCombatDetailConfig.GetRootAsSimpleCombatDetailConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SimpleCombatId", (object)p0SimpleCombatId));
		((List<(string, object)>)(object)LogPair).Add(("SubTypeId", (object)p1SubTypeId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SimpleCombatId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1SubTypeId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SimpleCombatDetailConfig rootAsSimpleCombatDetailConfig = SimpleCombatDetailConfig.GetRootAsSimpleCombatDetailConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SimpleCombatDetailConfigBySimpleCombatIdAndSubTypeId"}#{p0SimpleCombatId}#{p1SubTypeId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSimpleCombatDetailConfig;
	}
}
