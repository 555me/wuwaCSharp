using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFormationMotionBySkinIdAndPosition : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_formation.db";

	private const string FILE = "b.编队.xlsx";

	private const string TABLE = "FormationMotion";

	private const string COMMAND = "select BinData from `FormationMotion` where SkinId=? And Position=?";

	private const string KEY_PREFIX = "FormationMotionBySkinIdAndPosition";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFormationMotionBySkinIdAndPosition()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_formation.db"),
			("文件", "b.编队.xlsx"),
			("表名", "FormationMotion"),
			("语句", "select BinData from `FormationMotion` where SkinId=? And Position=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_formation.db", "select BinData from `FormationMotion` where SkinId=? And Position=?");
	}

	public static IReadOnlyList<FormationMotion>? GetConfigList(int p0SkinId, int p1Position, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FormationMotion> readOnlyList = (IReadOnlyList<FormationMotion>)ConfigCommon.GetConfig($"{"FormationMotionBySkinIdAndPosition"}#{p0SkinId}#{p1Position}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SkinId", (object)p0SkinId));
		((List<(string, object)>)(object)LogPair).Add(("Position", (object)p1Position));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SkinId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Position, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FormationMotion> list = new List<FormationMotion>();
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
			FormationMotion rootAsFormationMotion = FormationMotion.GetRootAsFormationMotion(new ByteBuffer(array));
			list.Add(rootAsFormationMotion);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FormationMotionBySkinIdAndPosition"}#{p0SkinId}#{p1Position}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
