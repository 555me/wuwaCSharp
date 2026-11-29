using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEncircleChallengeById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_encircle.db";

	private const string FILE = "j.界面围剿.xlsx";

	private const string TABLE = "EncircleChallenge";

	private const string COMMAND = "select BinData from `EncircleChallenge` where Id=?";

	private const string KEY_PREFIX = "EncircleChallengeById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEncircleChallengeById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_encircle.db"),
			("文件", "j.界面围剿.xlsx"),
			("表名", "EncircleChallenge"),
			("语句", "select BinData from `EncircleChallenge` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_encircle.db", "select BinData from `EncircleChallenge` where Id=?");
	}

	public static EncircleChallenge? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"EncircleChallengeById"}#{p0Id}");
			if (configBuffer != null)
			{
				return EncircleChallenge.GetRootAsEncircleChallenge(configBuffer);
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
		EncircleChallenge rootAsEncircleChallenge = EncircleChallenge.GetRootAsEncircleChallenge(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"EncircleChallengeById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEncircleChallenge;
	}

	public static IReadOnlyList<EncircleChallenge>? GetConfigList(int p0Id, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EncircleChallenge> readOnlyList = (IReadOnlyList<EncircleChallenge>)ConfigCommon.GetConfig($"{"EncircleChallengeById"}#{p0Id}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<EncircleChallenge> list = new List<EncircleChallenge>();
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
			EncircleChallenge rootAsEncircleChallenge = EncircleChallenge.GetRootAsEncircleChallenge(new ByteBuffer(array));
			list.Add(rootAsEncircleChallenge);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"EncircleChallengeById"}#{p0Id}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
