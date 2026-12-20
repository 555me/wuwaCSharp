using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWanderingTrailsContentByIdAndTier : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wanderingtrails.db";

	private const string FILE = "p.漂泊行迹.xlsx";

	private const string TABLE = "WanderingTrailsContent";

	private const string COMMAND = "select BinData from `WanderingTrailsContent` where Id=? AND Tier=?";

	private const string KEY_PREFIX = "WanderingTrailsContentByIdAndTier";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWanderingTrailsContentByIdAndTier()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wanderingtrails.db"),
			("文件", "p.漂泊行迹.xlsx"),
			("表名", "WanderingTrailsContent"),
			("语句", "select BinData from `WanderingTrailsContent` where Id=? AND Tier=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wanderingtrails.db", "select BinData from `WanderingTrailsContent` where Id=? AND Tier=?");
	}

	public static WanderingTrailsContent? GetConfig(int p0Id, int p1Tier, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"WanderingTrailsContentByIdAndTier"}#{p0Id}#{p1Tier}");
			if (configBuffer != null)
			{
				return WanderingTrailsContent.GetRootAsWanderingTrailsContent(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("Tier", (object)p1Tier));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Tier, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		WanderingTrailsContent rootAsWanderingTrailsContent = WanderingTrailsContent.GetRootAsWanderingTrailsContent(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"WanderingTrailsContentByIdAndTier"}#{p0Id}#{p1Tier}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsWanderingTrailsContent;
	}
}
