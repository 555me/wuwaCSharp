using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTetrisShapeConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tetrisshapeconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/e.俄罗斯方块形状表/*.csv*";

	private const string TABLE = "TetrisShapeConfig";

	private const string COMMAND = "select BinData from `TetrisShapeConfig` where Id=?";

	private const string KEY_PREFIX = "TetrisShapeConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTetrisShapeConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tetrisshapeconfig.db"),
			("文件", "k.可视化编辑/c.Csv/e.俄罗斯方块形状表/*.csv*"),
			("表名", "TetrisShapeConfig"),
			("语句", "select BinData from `TetrisShapeConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tetrisshapeconfig.db", "select BinData from `TetrisShapeConfig` where Id=?");
	}

	public static TetrisShapeConfig? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TetrisShapeConfigById"}#{p0Id}");
			if (configBuffer != null)
			{
				return TetrisShapeConfig.GetRootAsTetrisShapeConfig(configBuffer);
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
		TetrisShapeConfig rootAsTetrisShapeConfig = TetrisShapeConfig.GetRootAsTetrisShapeConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TetrisShapeConfigById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTetrisShapeConfig;
	}
}
