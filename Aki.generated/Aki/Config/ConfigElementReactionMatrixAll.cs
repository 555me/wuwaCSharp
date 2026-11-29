using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigElementReactionMatrixAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_element_info.db";

	private const string FILE = "y.元素属性.xlsx";

	private const string TABLE = "ElementReactionMatrix";

	private const string COMMAND = "select BinData from `ElementReactionMatrix`";

	private const string KEY_PREFIX = "ElementReactionMatrixAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigElementReactionMatrixAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_element_info.db"),
			("文件", "y.元素属性.xlsx"),
			("表名", "ElementReactionMatrix"),
			("语句", "select BinData from `ElementReactionMatrix`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_element_info.db", "select BinData from `ElementReactionMatrix`");
	}

	public static IReadOnlyList<ElementReactionMatrix>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ElementReactionMatrix> readOnlyList = (IReadOnlyList<ElementReactionMatrix>)ConfigCommon.GetConfig("ElementReactionMatrixAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ElementReactionMatrix> list = new List<ElementReactionMatrix>();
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
			ElementReactionMatrix rootAsElementReactionMatrix = ElementReactionMatrix.GetRootAsElementReactionMatrix(new ByteBuffer(array));
			list.Add(rootAsElementReactionMatrix);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ElementReactionMatrixAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
