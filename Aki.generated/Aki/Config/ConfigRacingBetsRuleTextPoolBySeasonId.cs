using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRacingBetsRuleTextPoolBySeasonId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_racingbets.db";

	private const string FILE = "q.全服赌马.xlsx";

	private const string TABLE = "RacingBetsRuleTextPool";

	private const string COMMAND = "select BinData from `RacingBetsRuleTextPool` where SeasonId=?";

	private const string KEY_PREFIX = "RacingBetsRuleTextPoolBySeasonId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRacingBetsRuleTextPoolBySeasonId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_racingbets.db"),
			("文件", "q.全服赌马.xlsx"),
			("表名", "RacingBetsRuleTextPool"),
			("语句", "select BinData from `RacingBetsRuleTextPool` where SeasonId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_racingbets.db", "select BinData from `RacingBetsRuleTextPool` where SeasonId=?");
	}

	public static IReadOnlyList<RacingBetsRuleTextPool>? GetConfigList(int p0SeasonId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RacingBetsRuleTextPool> readOnlyList = (IReadOnlyList<RacingBetsRuleTextPool>)ConfigCommon.GetConfig($"{"RacingBetsRuleTextPoolBySeasonId"}#{p0SeasonId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SeasonId", (object)p0SeasonId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SeasonId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RacingBetsRuleTextPool> list = new List<RacingBetsRuleTextPool>();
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
			RacingBetsRuleTextPool rootAsRacingBetsRuleTextPool = RacingBetsRuleTextPool.GetRootAsRacingBetsRuleTextPool(new ByteBuffer(array));
			list.Add(rootAsRacingBetsRuleTextPool);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RacingBetsRuleTextPoolBySeasonId"}#{p0SeasonId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
