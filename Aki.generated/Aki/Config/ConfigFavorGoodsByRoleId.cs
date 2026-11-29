using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFavorGoodsByRoleId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_favor.db";

	private const string FILE = "h.好感度.xlsx";

	private const string TABLE = "FavorGoods";

	private const string COMMAND = "select BinData from `FavorGoods` where RoleId=? Order By Sort";

	private const string KEY_PREFIX = "FavorGoodsByRoleId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFavorGoodsByRoleId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_favor.db"),
			("文件", "h.好感度.xlsx"),
			("表名", "FavorGoods"),
			("语句", "select BinData from `FavorGoods` where RoleId=? Order By Sort")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_favor.db", "select BinData from `FavorGoods` where RoleId=? Order By Sort");
	}

	public static IReadOnlyList<FavorGoods>? GetConfigList(int p0RoleId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FavorGoods> readOnlyList = (IReadOnlyList<FavorGoods>)ConfigCommon.GetConfig($"{"FavorGoodsByRoleId"}#{p0RoleId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FavorGoods> list = new List<FavorGoods>();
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
			FavorGoods rootAsFavorGoods = FavorGoods.GetRootAsFavorGoods(new ByteBuffer(array));
			list.Add(rootAsFavorGoods);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FavorGoodsByRoleId"}#{p0RoleId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
