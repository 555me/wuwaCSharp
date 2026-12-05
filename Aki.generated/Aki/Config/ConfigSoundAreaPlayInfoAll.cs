using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSoundAreaPlayInfoAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_soundareaplayinfo.db";

	private const string FILE = "w.无音区玩法信息.xlsx";

	private const string TABLE = "SoundAreaPlayInfo";

	private const string COMMAND = "select BinData from `SoundAreaPlayInfo`";

	private const string KEY_PREFIX = "SoundAreaPlayInfoAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSoundAreaPlayInfoAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_soundareaplayinfo.db"),
			("文件", "w.无音区玩法信息.xlsx"),
			("表名", "SoundAreaPlayInfo"),
			("语句", "select BinData from `SoundAreaPlayInfo`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_soundareaplayinfo.db", "select BinData from `SoundAreaPlayInfo`");
	}

	public static IReadOnlyList<SoundAreaPlayInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SoundAreaPlayInfo> readOnlyList = (IReadOnlyList<SoundAreaPlayInfo>)ConfigCommon.GetConfig("SoundAreaPlayInfoAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SoundAreaPlayInfo> list = new List<SoundAreaPlayInfo>();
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
			SoundAreaPlayInfo rootAsSoundAreaPlayInfo = SoundAreaPlayInfo.GetRootAsSoundAreaPlayInfo(new ByteBuffer(array));
			list.Add(rootAsSoundAreaPlayInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SoundAreaPlayInfoAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
