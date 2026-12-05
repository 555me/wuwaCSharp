using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoPropertyByPropertyVarName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_局内.xlsx";

	private const string TABLE = "KurotatoProperty";

	private const string COMMAND = "select BinData from `KurotatoProperty` where KSCBasePropertyVarName=?";

	private const string KEY_PREFIX = "KurotatoPropertyByPropertyVarName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoPropertyByPropertyVarName()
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
			("表名", "KurotatoProperty"),
			("语句", "select BinData from `KurotatoProperty` where KSCBasePropertyVarName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoProperty` where KSCBasePropertyVarName=?");
	}

	public static KurotatoProperty? GetConfig(string p0KSCBasePropertyVarName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("KurotatoPropertyByPropertyVarName#" + p0KSCBasePropertyVarName);
			if (configBuffer != null)
			{
				return KurotatoProperty.GetRootAsKurotatoProperty(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("KSCBasePropertyVarName", (object)p0KSCBasePropertyVarName));
		if (!ConfigCommon.BindString(HandleId, 1, p0KSCBasePropertyVarName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		KurotatoProperty rootAsKurotatoProperty = KurotatoProperty.GetRootAsKurotatoProperty(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("KurotatoPropertyByPropertyVarName#" + p0KSCBasePropertyVarName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsKurotatoProperty;
	}
}
