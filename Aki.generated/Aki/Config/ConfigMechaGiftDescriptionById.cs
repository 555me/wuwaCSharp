using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaGiftDescriptionById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲商业化.xlsx";

	private const string TABLE = "MechaGiftDescription";

	private const string COMMAND = "select BinData from `MechaGiftDescription` where Id=?";

	private const string KEY_PREFIX = "MechaGiftDescriptionById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaGiftDescriptionById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲商业化.xlsx"),
			("表名", "MechaGiftDescription"),
			("语句", "select BinData from `MechaGiftDescription` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaGiftDescription` where Id=?");
	}

	public static MechaGiftDescription? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MechaGiftDescriptionById"}#{p0Id}");
			if (configBuffer != null)
			{
				return MechaGiftDescription.GetRootAsMechaGiftDescription(configBuffer);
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
		MechaGiftDescription rootAsMechaGiftDescription = MechaGiftDescription.GetRootAsMechaGiftDescription(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MechaGiftDescriptionById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMechaGiftDescription;
	}

	public static IReadOnlyList<MechaGiftDescription>? GetConfigList(int p0Id, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaGiftDescription> readOnlyList = (IReadOnlyList<MechaGiftDescription>)ConfigCommon.GetConfig($"{"MechaGiftDescriptionById"}#{p0Id}");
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
		List<MechaGiftDescription> list = new List<MechaGiftDescription>();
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
			MechaGiftDescription rootAsMechaGiftDescription = MechaGiftDescription.GetRootAsMechaGiftDescription(new ByteBuffer(array));
			list.Add(rootAsMechaGiftDescription);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MechaGiftDescriptionById"}#{p0Id}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
