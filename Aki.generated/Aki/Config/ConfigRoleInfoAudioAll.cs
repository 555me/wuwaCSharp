using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleInfoAudioAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_audio.db";

	private const string FILE = "y.音频_角色音频.xlsx";

	private const string TABLE = "RoleInfoAudio";

	private const string COMMAND = "select BinData from `RoleInfoAudio`";

	private const string KEY_PREFIX = "RoleInfoAudioAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleInfoAudioAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_audio.db"),
			("文件", "y.音频_角色音频.xlsx"),
			("表名", "RoleInfoAudio"),
			("语句", "select BinData from `RoleInfoAudio`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_audio.db", "select BinData from `RoleInfoAudio`");
	}

	public static IReadOnlyList<RoleInfoAudio>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleInfoAudio> readOnlyList = (IReadOnlyList<RoleInfoAudio>)ConfigCommon.GetConfig("RoleInfoAudioAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleInfoAudio> list = new List<RoleInfoAudio>();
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
			RoleInfoAudio rootAsRoleInfoAudio = RoleInfoAudio.GetRootAsRoleInfoAudio(new ByteBuffer(array));
			list.Add(rootAsRoleInfoAudio);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleInfoAudioAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
