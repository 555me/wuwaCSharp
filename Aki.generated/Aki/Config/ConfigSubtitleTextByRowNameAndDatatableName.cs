using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSubtitleTextByRowNameAndDatatableName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_subtitle_text.db";

	private const string FILE = "k.可视化编辑/j.剧情/字幕*";

	private const string TABLE = "SubtitleText";

	private const string COMMAND = "select BinData from `SubtitleText` where RowName = ? AND DatatableName = ?";

	private const string KEY_PREFIX = "SubtitleTextByRowNameAndDatatableName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSubtitleTextByRowNameAndDatatableName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_subtitle_text.db"),
			("文件", "k.可视化编辑/j.剧情/字幕*"),
			("表名", "SubtitleText"),
			("语句", "select BinData from `SubtitleText` where RowName = ? AND DatatableName = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_subtitle_text.db", "select BinData from `SubtitleText` where RowName = ? AND DatatableName = ?");
	}

	public static SubtitleText? GetConfig(int p0RowName, string p1DatatableName, bool useCache = true)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SubtitleTextByRowNameAndDatatableName"}#{p0RowName}#{p1DatatableName}");
			if (configBuffer != null)
			{
				return SubtitleText.GetRootAsSubtitleText(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RowName", (object)p0RowName));
		((List<(string, object)>)(object)LogPair).Add(("DatatableName", (object)p1DatatableName));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RowName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1DatatableName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SubtitleText rootAsSubtitleText = SubtitleText.GetRootAsSubtitleText(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SubtitleTextByRowNameAndDatatableName"}#{p0RowName}#{p1DatatableName}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSubtitleText;
	}
}
