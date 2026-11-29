using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFurnitureAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_furniture.db";

	private const string FILE = "j.家具DIY玩法.xlsx";

	private const string TABLE = "Furniture";

	private const string COMMAND = "select BinData from `Furniture`";

	private const string KEY_PREFIX = "FurnitureAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFurnitureAll()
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
			("语句", "select BinData from `Furniture`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_furniture.db", "select BinData from `Furniture`");
	}

	public static IReadOnlyList<Furniture>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Furniture> readOnlyList = (IReadOnlyList<Furniture>)ConfigCommon.GetConfig("FurnitureAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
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
			ConfigCommon.SaveConfig("FurnitureAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
