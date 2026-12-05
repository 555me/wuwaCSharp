using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoFightActivityGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fightphotograph.db";

	private const string FILE = "p.拍照战斗活动.xlsx";

	private const string TABLE = "PhotoFightActivityGroup";

	private const string COMMAND = "select BinData from `PhotoFightActivityGroup`";

	private const string KEY_PREFIX = "PhotoFightActivityGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoFightActivityGroupAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_fightphotograph.db"),
			("文件", "p.拍照战斗活动.xlsx"),
			("表名", "PhotoFightActivityGroup"),
			("语句", "select BinData from `PhotoFightActivityGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fightphotograph.db", "select BinData from `PhotoFightActivityGroup`");
	}

	public static IReadOnlyList<PhotoFightActivityGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoFightActivityGroup> readOnlyList = (IReadOnlyList<PhotoFightActivityGroup>)ConfigCommon.GetConfig("PhotoFightActivityGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhotoFightActivityGroup> list = new List<PhotoFightActivityGroup>();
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
			PhotoFightActivityGroup rootAsPhotoFightActivityGroup = PhotoFightActivityGroup.GetRootAsPhotoFightActivityGroup(new ByteBuffer(array));
			list.Add(rootAsPhotoFightActivityGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhotoFightActivityGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
