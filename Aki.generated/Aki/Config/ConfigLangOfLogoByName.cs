using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLangOfLogoByName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_langoflogo.db";

	private const string FILE = "l.Logo多语言表.xlsx";

	private const string TABLE = "LangOfLogo";

	private const string COMMAND = "select BinData from `LangOfLogo` where Name=?";

	private const string KEY_PREFIX = "LangOfLogoByName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLangOfLogoByName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_langoflogo.db"),
			("文件", "l.Logo多语言表.xlsx"),
			("表名", "LangOfLogo"),
			("语句", "select BinData from `LangOfLogo` where Name=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_langoflogo.db", "select BinData from `LangOfLogo` where Name=?");
	}

	public static LangOfLogo? GetConfig(string p0Name, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("LangOfLogoByName#" + p0Name);
			if (configBuffer != null)
			{
				return LangOfLogo.GetRootAsLangOfLogo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Name", (object)p0Name));
		if (!ConfigCommon.BindString(HandleId, 1, p0Name, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		LangOfLogo rootAsLangOfLogo = LangOfLogo.GetRootAsLangOfLogo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("LangOfLogoByName#" + p0Name, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLangOfLogo;
	}
}
