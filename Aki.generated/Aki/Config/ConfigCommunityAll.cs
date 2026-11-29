using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCommunityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_platformchannel.db";

	private const string FILE = "p.平台渠道.xlsx";

	private const string TABLE = "Community";

	private const string COMMAND = "select BinData from `Community` where PackageType!=?";

	private const string KEY_PREFIX = "CommunityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCommunityAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_platformchannel.db"),
			("文件", "p.平台渠道.xlsx"),
			("表名", "Community"),
			("语句", "select BinData from `Community` where PackageType!=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_platformchannel.db", "select BinData from `Community` where PackageType!=?");
	}

	public static IReadOnlyList<Community>? GetConfigList(int p0PackageType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Community> readOnlyList = (IReadOnlyList<Community>)ConfigCommon.GetConfig($"{"CommunityAll"}#{p0PackageType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PackageType", (object)p0PackageType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PackageType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Community> list = new List<Community>();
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
			Community rootAsCommunity = Community.GetRootAsCommunity(new ByteBuffer(array));
			list.Add(rootAsCommunity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"CommunityAll"}#{p0PackageType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
