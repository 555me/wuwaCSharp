using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSurvivorsWeaponLvByWeaponId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_survivors.db";

	private const string FILE = "x.幸存者_局内.xlsx";

	private const string TABLE = "SurvivorsWeaponLv";

	private const string COMMAND = "select BinData from `SurvivorsWeaponLv` where WeaponId=?";

	private const string KEY_PREFIX = "SurvivorsWeaponLvByWeaponId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSurvivorsWeaponLvByWeaponId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_survivors.db"),
			("文件", "x.幸存者_局内.xlsx"),
			("表名", "SurvivorsWeaponLv"),
			("语句", "select BinData from `SurvivorsWeaponLv` where WeaponId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_survivors.db", "select BinData from `SurvivorsWeaponLv` where WeaponId=?");
	}

	public static IReadOnlyList<SurvivorsWeaponLv>? GetConfigList(int p0WeaponId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SurvivorsWeaponLv> readOnlyList = (IReadOnlyList<SurvivorsWeaponLv>)ConfigCommon.GetConfig($"{"SurvivorsWeaponLvByWeaponId"}#{p0WeaponId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("WeaponId", (object)p0WeaponId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0WeaponId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SurvivorsWeaponLv> list = new List<SurvivorsWeaponLv>();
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
			SurvivorsWeaponLv rootAsSurvivorsWeaponLv = SurvivorsWeaponLv.GetRootAsSurvivorsWeaponLv(new ByteBuffer(array));
			list.Add(rootAsSurvivorsWeaponLv);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SurvivorsWeaponLvByWeaponId"}#{p0WeaponId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
