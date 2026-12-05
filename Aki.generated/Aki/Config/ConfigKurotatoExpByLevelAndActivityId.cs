using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoExpByLevelAndActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_局内.xlsx";

	private const string TABLE = "KurotatoExp";

	private const string COMMAND = "select BinData from `KurotatoExp` where RoleLevel=? AND ActivityId=?";

	private const string KEY_PREFIX = "KurotatoExpByLevelAndActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoExpByLevelAndActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_kurotato.db"),
			("文件", "t.土豆兄弟_局内.xlsx"),
			("表名", "KurotatoExp"),
			("语句", "select BinData from `KurotatoExp` where RoleLevel=? AND ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoExp` where RoleLevel=? AND ActivityId=?");
	}

	public static KurotatoExp? GetConfig(int p0RoleLevel, int p1ActivityId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"KurotatoExpByLevelAndActivityId"}#{p0RoleLevel}#{p1ActivityId}");
			if (configBuffer != null)
			{
				return KurotatoExp.GetRootAsKurotatoExp(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleLevel", (object)p0RoleLevel));
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p1ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleLevel, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1ActivityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		KurotatoExp rootAsKurotatoExp = KurotatoExp.GetRootAsKurotatoExp(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"KurotatoExpByLevelAndActivityId"}#{p0RoleLevel}#{p1ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsKurotatoExp;
	}

	public static IReadOnlyList<KurotatoExp>? GetConfigList(int p0RoleLevel, int p1ActivityId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KurotatoExp> readOnlyList = (IReadOnlyList<KurotatoExp>)ConfigCommon.GetConfig($"{"KurotatoExpByLevelAndActivityId"}#{p0RoleLevel}#{p1ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleLevel", (object)p0RoleLevel));
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p1ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleLevel, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<KurotatoExp> list = new List<KurotatoExp>();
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
			KurotatoExp rootAsKurotatoExp = KurotatoExp.GetRootAsKurotatoExp(new ByteBuffer(array));
			list.Add(rootAsKurotatoExp);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"KurotatoExpByLevelAndActivityId"}#{p0RoleLevel}#{p1ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
