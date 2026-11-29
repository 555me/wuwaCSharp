using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAvgSolarSchoolRoleAnimationById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_avgsolarschoolroleanimation.db";

	private const string FILE = "k.可视化编辑/c.Csv/a.Avg索拉学院角色动画/*.csv*";

	private const string TABLE = "AvgSolarSchoolRoleAnimation";

	private const string COMMAND = "select BinData from `AvgSolarSchoolRoleAnimation` where Id=?";

	private const string KEY_PREFIX = "AvgSolarSchoolRoleAnimationById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAvgSolarSchoolRoleAnimationById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_avgsolarschoolroleanimation.db"),
			("文件", "k.可视化编辑/c.Csv/a.Avg索拉学院角色动画/*.csv*"),
			("表名", "AvgSolarSchoolRoleAnimation"),
			("语句", "select BinData from `AvgSolarSchoolRoleAnimation` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_avgsolarschoolroleanimation.db", "select BinData from `AvgSolarSchoolRoleAnimation` where Id=?");
	}

	public static AvgSolarSchoolRoleAnimation? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AvgSolarSchoolRoleAnimationById"}#{p0Id}");
			if (configBuffer != null)
			{
				return AvgSolarSchoolRoleAnimation.GetRootAsAvgSolarSchoolRoleAnimation(configBuffer);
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
		AvgSolarSchoolRoleAnimation rootAsAvgSolarSchoolRoleAnimation = AvgSolarSchoolRoleAnimation.GetRootAsAvgSolarSchoolRoleAnimation(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AvgSolarSchoolRoleAnimationById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAvgSolarSchoolRoleAnimation;
	}
}
