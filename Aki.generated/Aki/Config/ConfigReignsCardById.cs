using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigReignsCardById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_reignscard.db";

	private const string FILE = "k.可视化编辑/c.Csv/w.王权玩法结果卡片/*.csv*";

	private const string TABLE = "ReignsCard";

	private const string COMMAND = "select BinData from `ReignsCard` where Id=?";

	private const string KEY_PREFIX = "ReignsCardById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigReignsCardById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_reignscard.db"),
			("文件", "k.可视化编辑/c.Csv/w.王权玩法结果卡片/*.csv*"),
			("表名", "ReignsCard"),
			("语句", "select BinData from `ReignsCard` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_reignscard.db", "select BinData from `ReignsCard` where Id=?");
	}

	public static ReignsCard? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ReignsCardById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ReignsCard.GetRootAsReignsCard(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ReignsCard rootAsReignsCard = ReignsCard.GetRootAsReignsCard(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ReignsCardById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsReignsCard;
	}
}
