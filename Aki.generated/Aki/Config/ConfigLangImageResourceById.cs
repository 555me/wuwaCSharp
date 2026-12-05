using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLangImageResourceById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_langimage.db";

	private const string FILE = "d.多语言图片资源.xlsx";

	private const string TABLE = "LangImageResource";

	private const string COMMAND = "select BinData from `LangImageResource` where Id=?";

	private const string KEY_PREFIX = "LangImageResourceById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLangImageResourceById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_langimage.db"),
			("文件", "d.多语言图片资源.xlsx"),
			("表名", "LangImageResource"),
			("语句", "select BinData from `LangImageResource` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_langimage.db", "select BinData from `LangImageResource` where Id=?");
	}

	public static LangImageResource? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("LangImageResourceById#" + p0Id);
			if (configBuffer != null)
			{
				return LangImageResource.GetRootAsLangImageResource(configBuffer);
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
		LangImageResource rootAsLangImageResource = LangImageResource.GetRootAsLangImageResource(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("LangImageResourceById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLangImageResource;
	}
}
