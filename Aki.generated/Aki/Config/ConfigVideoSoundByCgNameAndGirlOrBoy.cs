using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigVideoSoundByCgNameAndGirlOrBoy : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cgvedio.db";

	private const string FILE = "g.过场cg.xlsx";

	private const string TABLE = "VideoSound";

	private const string COMMAND = "select BinData from `VideoSound` where CgName=? AND GirlOrBoy=?";

	private const string KEY_PREFIX = "VideoSoundByCgNameAndGirlOrBoy";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigVideoSoundByCgNameAndGirlOrBoy()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_cgvedio.db"),
			("文件", "g.过场cg.xlsx"),
			("表名", "VideoSound"),
			("语句", "select BinData from `VideoSound` where CgName=? AND GirlOrBoy=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cgvedio.db", "select BinData from `VideoSound` where CgName=? AND GirlOrBoy=?");
	}

	public static IReadOnlyList<VideoSound>? GetConfigList(string p0CgName, int p1GirlOrBoy, bool useCache = true)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<VideoSound> readOnlyList = (IReadOnlyList<VideoSound>)ConfigCommon.GetConfig($"{"VideoSoundByCgNameAndGirlOrBoy"}#{p0CgName}#{p1GirlOrBoy}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CgName", (object)p0CgName));
		((List<(string, object)>)(object)LogPair).Add(("GirlOrBoy", (object)p1GirlOrBoy));
		if (!ConfigCommon.BindString(HandleId, 1, p0CgName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1GirlOrBoy, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<VideoSound> list = new List<VideoSound>();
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
			VideoSound rootAsVideoSound = VideoSound.GetRootAsVideoSound(new ByteBuffer(array));
			list.Add(rootAsVideoSound);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"VideoSoundByCgNameAndGirlOrBoy"}#{p0CgName}#{p1GirlOrBoy}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
