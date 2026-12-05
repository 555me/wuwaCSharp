using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFurnitureDiyTagAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_furniture.db";

	private const string FILE = "j.家具DIY玩法.xlsx";

	private const string TABLE = "FurnitureDiyTag";

	private const string COMMAND = "select BinData from `FurnitureDiyTag`";

	private const string KEY_PREFIX = "FurnitureDiyTagAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFurnitureDiyTagAll()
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
			("表名", "FurnitureDiyTag"),
			("语句", "select BinData from `FurnitureDiyTag`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_furniture.db", "select BinData from `FurnitureDiyTag`");
	}

	public static IReadOnlyList<FurnitureDiyTag>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FurnitureDiyTag> readOnlyList = (IReadOnlyList<FurnitureDiyTag>)ConfigCommon.GetConfig("FurnitureDiyTagAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FurnitureDiyTag> list = new List<FurnitureDiyTag>();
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
			FurnitureDiyTag rootAsFurnitureDiyTag = FurnitureDiyTag.GetRootAsFurnitureDiyTag(new ByteBuffer(array));
			list.Add(rootAsFurnitureDiyTag);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FurnitureDiyTagAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
