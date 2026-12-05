using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigUiPlayItemById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_uiplayitem.db";

	private const string FILE = "u.UI玩法道具.xlsx";

	private const string TABLE = "UiPlayItem";

	private const string COMMAND = "select BinData from `UiPlayItem` where Id=?";

	private const string KEY_PREFIX = "UiPlayItemById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigUiPlayItemById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_uiplayitem.db"),
			("文件", "u.UI玩法道具.xlsx"),
			("表名", "UiPlayItem"),
			("语句", "select BinData from `UiPlayItem` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_uiplayitem.db", "select BinData from `UiPlayItem` where Id=?");
	}

	public static UiPlayItem? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"UiPlayItemById"}#{p0Id}");
			if (configBuffer != null)
			{
				return UiPlayItem.GetRootAsUiPlayItem(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		UiPlayItem rootAsUiPlayItem = UiPlayItem.GetRootAsUiPlayItem(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"UiPlayItemById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsUiPlayItem;
	}
}
