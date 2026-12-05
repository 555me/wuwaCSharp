using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomExpItemByItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantom.db";

	private const string FILE = "h.幻象.xlsx";

	private const string TABLE = "PhantomExpItem";

	private const string COMMAND = "select BinData from `PhantomExpItem` where ItemId=?";

	private const string KEY_PREFIX = "PhantomExpItemByItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomExpItemByItemId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantom.db"),
			("文件", "h.幻象.xlsx"),
			("表名", "PhantomExpItem"),
			("语句", "select BinData from `PhantomExpItem` where ItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantom.db", "select BinData from `PhantomExpItem` where ItemId=?");
	}

	public static PhantomExpItem? GetConfig(int p0ItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PhantomExpItemByItemId"}#{p0ItemId}");
			if (configBuffer != null)
			{
				return PhantomExpItem.GetRootAsPhantomExpItem(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ItemId", (object)p0ItemId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ItemId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PhantomExpItem rootAsPhantomExpItem = PhantomExpItem.GetRootAsPhantomExpItem(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PhantomExpItemByItemId"}#{p0ItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPhantomExpItem;
	}
}
