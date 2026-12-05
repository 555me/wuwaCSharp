using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTetrisStyleConfigByName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tetrisstyleconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/e.俄罗斯方块样式表/*.csv*";

	private const string TABLE = "TetrisStyleConfig";

	private const string COMMAND = "select BinData from `TetrisStyleConfig` where Name=?";

	private const string KEY_PREFIX = "TetrisStyleConfigByName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTetrisStyleConfigByName()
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
			("语句", "select BinData from `TetrisStyleConfig` where Name=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tetrisstyleconfig.db", "select BinData from `TetrisStyleConfig` where Name=?");
	}

	public static TetrisStyleConfig? GetConfig(string p0Name, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("TetrisStyleConfigByName#" + p0Name);
			if (configBuffer != null)
			{
				return TetrisStyleConfig.GetRootAsTetrisStyleConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Name", (object)p0Name));
		if (!ConfigCommon.BindString(HandleId, 1, p0Name, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TetrisStyleConfig rootAsTetrisStyleConfig = TetrisStyleConfig.GetRootAsTetrisStyleConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("TetrisStyleConfigByName#" + p0Name, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTetrisStyleConfig;
	}
}
