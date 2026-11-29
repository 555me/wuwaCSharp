using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAkiMapSourceByMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_instance_dungeon.db";

	private const string FILE = "f.副本.xlsx";

	private const string TABLE = "AkiMapSource";

	private const string COMMAND = "select BinData from `AkiMapSource` where MapId=?";

	private const string KEY_PREFIX = "AkiMapSourceByMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAkiMapSourceByMapId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_instance_dungeon.db"),
			("文件", "f.副本.xlsx"),
			("表名", "AkiMapSource"),
			("语句", "select BinData from `AkiMapSource` where MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_instance_dungeon.db", "select BinData from `AkiMapSource` where MapId=?");
	}

	public static AkiMapSource? GetConfig(int p0MapId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AkiMapSourceByMapId"}#{p0MapId}");
			if (configBuffer != null)
			{
				return AkiMapSource.GetRootAsAkiMapSource(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p0MapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AkiMapSource rootAsAkiMapSource = AkiMapSource.GetRootAsAkiMapSource(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AkiMapSourceByMapId"}#{p0MapId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAkiMapSource;
	}
}
