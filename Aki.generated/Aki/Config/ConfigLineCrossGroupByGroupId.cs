using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLineCrossGroupByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_linecross.db";

	private const string FILE = "s.十字连线.xlsx";

	private const string TABLE = "LineCrossGroup";

	private const string COMMAND = "select BinData from `LineCrossGroup` where GroupId=?";

	private const string KEY_PREFIX = "LineCrossGroupByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLineCrossGroupByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_linecross.db"),
			("文件", "s.十字连线.xlsx"),
			("表名", "LineCrossGroup"),
			("语句", "select BinData from `LineCrossGroup` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_linecross.db", "select BinData from `LineCrossGroup` where GroupId=?");
	}

	public static LineCrossGroup? GetConfig(int p0GroupId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"LineCrossGroupByGroupId"}#{p0GroupId}");
			if (configBuffer != null)
			{
				return LineCrossGroup.GetRootAsLineCrossGroup(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		LineCrossGroup rootAsLineCrossGroup = LineCrossGroup.GetRootAsLineCrossGroup(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"LineCrossGroupByGroupId"}#{p0GroupId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLineCrossGroup;
	}
}
