using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFurnitureBySourceTypeAndGetWayId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_furniture.db";

	private const string FILE = "j.家具DIY玩法.xlsx";

	private const string TABLE = "Furniture";

	private const string COMMAND = "select BinData from `Furniture` where SourceType=? AND GetWayId=?";

	private const string KEY_PREFIX = "FurnitureBySourceTypeAndGetWayId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFurnitureBySourceTypeAndGetWayId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_furniture.db"),
			("文件", "j.家具DIY玩法.xlsx"),
			("表名", "Furniture"),
			("语句", "select BinData from `Furniture` where SourceType=? AND GetWayId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_furniture.db", "select BinData from `Furniture` where SourceType=? AND GetWayId=?");
	}

	public static IReadOnlyList<Furniture>? GetConfigList(int p0SourceType, int p1GetWayId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Furniture> readOnlyList = (IReadOnlyList<Furniture>)ConfigCommon.GetConfig($"{"FurnitureBySourceTypeAndGetWayId"}#{p0SourceType}#{p1GetWayId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SourceType", (object)p0SourceType));
		((List<(string, object)>)(object)LogPair).Add(("GetWayId", (object)p1GetWayId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SourceType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1GetWayId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Furniture> list = new List<Furniture>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			Furniture rootAsFurniture = Furniture.GetRootAsFurniture(new ByteBuffer(array));
			list.Add(rootAsFurniture);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FurnitureBySourceTypeAndGetWayId"}#{p0SourceType}#{p1GetWayId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
