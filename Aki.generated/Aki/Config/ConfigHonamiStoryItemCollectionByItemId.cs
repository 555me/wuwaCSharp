using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryItemCollectionByItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语局外.xlsx";

	private const string TABLE = "HonamiStoryItemCollection";

	private const string COMMAND = "select BinData from `HonamiStoryItemCollection` where ItemId=?";

	private const string KEY_PREFIX = "HonamiStoryItemCollectionByItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryItemCollectionByItemId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波奇妙物语局外.xlsx"),
			("表名", "HonamiStoryItemCollection"),
			("语句", "select BinData from `HonamiStoryItemCollection` where ItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryItemCollection` where ItemId=?");
	}

	public static HonamiStoryItemCollection? GetConfig(int p0ItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"HonamiStoryItemCollectionByItemId"}#{p0ItemId}");
			if (configBuffer != null)
			{
				return HonamiStoryItemCollection.GetRootAsHonamiStoryItemCollection(configBuffer);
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
		HonamiStoryItemCollection rootAsHonamiStoryItemCollection = HonamiStoryItemCollection.GetRootAsHonamiStoryItemCollection(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"HonamiStoryItemCollectionByItemId"}#{p0ItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsHonamiStoryItemCollection;
	}
}
