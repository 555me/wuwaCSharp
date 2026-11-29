using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLanguageDefineByLanguageType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_menu.db";

	private const string FILE = "s.设置系统.xlsx";

	private const string TABLE = "LanguageDefine";

	private const string COMMAND = "select BinData from `LanguageDefine` where LanguageType = ?";

	private const string KEY_PREFIX = "LanguageDefineByLanguageType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLanguageDefineByLanguageType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_menu.db"),
			("文件", "s.设置系统.xlsx"),
			("表名", "LanguageDefine"),
			("语句", "select BinData from `LanguageDefine` where LanguageType = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_menu.db", "select BinData from `LanguageDefine` where LanguageType = ?");
	}

	public static LanguageDefine? GetConfig(int p0LanguageType, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"LanguageDefineByLanguageType"}#{p0LanguageType}");
			if (configBuffer != null)
			{
				return LanguageDefine.GetRootAsLanguageDefine(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("LanguageType", (object)p0LanguageType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0LanguageType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		LanguageDefine rootAsLanguageDefine = LanguageDefine.GetRootAsLanguageDefine(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"LanguageDefineByLanguageType"}#{p0LanguageType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLanguageDefine;
	}
}
