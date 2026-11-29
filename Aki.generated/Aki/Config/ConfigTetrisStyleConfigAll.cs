using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTetrisStyleConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tetrisstyleconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/e.俄罗斯方块样式表/*.csv*";

	private const string TABLE = "TetrisStyleConfig";

	private const string COMMAND = "select BinData from `TetrisStyleConfig`";

	private const string KEY_PREFIX = "TetrisStyleConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTetrisStyleConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tetrisstyleconfig.db"),
			("文件", "k.可视化编辑/c.Csv/e.俄罗斯方块样式表/*.csv*"),
			("表名", "TetrisStyleConfig"),
			("语句", "select BinData from `TetrisStyleConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tetrisstyleconfig.db", "select BinData from `TetrisStyleConfig`");
	}

	public static IReadOnlyList<TetrisStyleConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TetrisStyleConfig> readOnlyList = (IReadOnlyList<TetrisStyleConfig>)ConfigCommon.GetConfig("TetrisStyleConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TetrisStyleConfig> list = new List<TetrisStyleConfig>();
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
			TetrisStyleConfig rootAsTetrisStyleConfig = TetrisStyleConfig.GetRootAsTetrisStyleConfig(new ByteBuffer(array));
			list.Add(rootAsTetrisStyleConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TetrisStyleConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
