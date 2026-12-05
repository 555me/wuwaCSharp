using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGenderTextByMaleText : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gender_text.db";

	private const string FILE = "k.可视化编辑/c.Csv/x.性别通配符表/*.csv*";

	private const string TABLE = "GenderText";

	private const string COMMAND = "select BinData from `GenderText` where MaleText=?";

	private const string KEY_PREFIX = "GenderTextByMaleText";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGenderTextByMaleText()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gender_text.db"),
			("文件", "k.可视化编辑/c.Csv/x.性别通配符表/*.csv*"),
			("表名", "GenderText"),
			("语句", "select BinData from `GenderText` where MaleText=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gender_text.db", "select BinData from `GenderText` where MaleText=?");
	}

	public static GenderText? GetConfig(string p0MaleText, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("GenderTextByMaleText#" + p0MaleText);
			if (configBuffer != null)
			{
				return GenderText.GetRootAsGenderText(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MaleText", (object)p0MaleText));
		if (!ConfigCommon.BindString(HandleId, 1, p0MaleText, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GenderText rootAsGenderText = GenderText.GetRootAsGenderText(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("GenderTextByMaleText#" + p0MaleText, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGenderText;
	}
}
