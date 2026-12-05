using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPrefabRichTextDataById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ui_prefabrichtextdata.db";

	private const string FILE = "u.UiTextCollect/w.文本库富文本信息.csv";

	private const string TABLE = "PrefabRichTextData";

	private const string COMMAND = "select BinData from `PrefabRichTextData` where Id=?";

	private const string KEY_PREFIX = "PrefabRichTextDataById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPrefabRichTextDataById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ui_prefabrichtextdata.db"),
			("文件", "u.UiTextCollect/w.文本库富文本信息.csv"),
			("表名", "PrefabRichTextData"),
			("语句", "select BinData from `PrefabRichTextData` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ui_prefabrichtextdata.db", "select BinData from `PrefabRichTextData` where Id=?");
	}

	public static PrefabRichTextData? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("PrefabRichTextDataById#" + p0Id);
			if (configBuffer != null)
			{
				return PrefabRichTextData.GetRootAsPrefabRichTextData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PrefabRichTextData rootAsPrefabRichTextData = PrefabRichTextData.GetRootAsPrefabRichTextData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("PrefabRichTextDataById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPrefabRichTextData;
	}
}
