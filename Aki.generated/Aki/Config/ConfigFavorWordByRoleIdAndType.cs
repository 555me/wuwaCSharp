using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFavorWordByRoleIdAndType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_favor.db";

	private const string FILE = "h.好感度.xlsx";

	private const string TABLE = "FavorWord";

	private const string COMMAND = "select BinData from `FavorWord` where RoleId=? and Type=? Order By Sort";

	private const string KEY_PREFIX = "FavorWordByRoleIdAndType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFavorWordByRoleIdAndType()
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
			("表名", "FavorWord"),
			("语句", "select BinData from `FavorWord` where RoleId=? and Type=? Order By Sort")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_favor.db", "select BinData from `FavorWord` where RoleId=? and Type=? Order By Sort");
	}

	public static IReadOnlyList<FavorWord>? GetConfigList(int p0RoleId, int p1Type, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FavorWord> readOnlyList = (IReadOnlyList<FavorWord>)ConfigCommon.GetConfig($"{"FavorWordByRoleIdAndType"}#{p0RoleId}#{p1Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p1Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FavorWord> list = new List<FavorWord>();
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
			FavorWord rootAsFavorWord = FavorWord.GetRootAsFavorWord(new ByteBuffer(array));
			list.Add(rootAsFavorWord);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FavorWordByRoleIdAndType"}#{p0RoleId}#{p1Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
