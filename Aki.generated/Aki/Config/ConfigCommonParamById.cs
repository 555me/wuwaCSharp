using System;
using System.Collections.Generic;
using Aki.Common.Proxy;

namespace Aki.Config;

public class ConfigCommonParamById : IConfigQuery, IStaticVariableResetter
{
	private const string FILE = "c.参数.xlsx";

	private const string DB = "db_common_param.db";

	private const string TABLE = "CommonParam";

	private const string COMMAND = "select BinData from `CommonParam` where KeyName = ?";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	private static Dictionary<string, int>? IntCache;

	private static Dictionary<string, float>? FloatCache;

	private static Dictionary<string, long>? Long54Cache;

	private static Dictionary<string, bool>? boolCache;

	private static Dictionary<string, string>? stringCache;

	private static Dictionary<string, int[]>? IntListCache;

	private static Dictionary<string, float[]>? FloatListCache;

	private static Dictionary<string, long[]>? Long54ListCache;

	private static Dictionary<string, string[]>? StringListCache;

	static ConfigCommonParamById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_common_param.db"),
			("文件", "c.参数.xlsx"),
			("表名", "CommonParam"),
			("语句", "select BinData from `CommonParam` where KeyName = ?")
		});
		IntCache = new Dictionary<string, int>();
		FloatCache = new Dictionary<string, float>();
		Long54Cache = new Dictionary<string, long>();
		boolCache = new Dictionary<string, bool>();
		stringCache = new Dictionary<string, string>();
		IntListCache = new Dictionary<string, int[]>();
		FloatListCache = new Dictionary<string, float[]>();
		Long54ListCache = new Dictionary<string, long[]>();
		StringListCache = new Dictionary<string, string[]>();
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
		IntCache = null;
		FloatCache = null;
		Long54Cache = null;
		boolCache = null;
		stringCache = null;
		IntListCache = null;
		FloatListCache = null;
		Long54ListCache = null;
		StringListCache = null;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_common_param.db", "select BinData from `CommonParam` where KeyName = ?");
	}

	private static (bool, byte[]?) GetDataView(string id)
	{
		int handleId = HandleId;
		LogList<(string, object)> val = new LogList<(string, object)>();
		((List<(string, object)>)(object)val).Add(("command", (object)"select BinData from `CommonParam` where KeyName = ?"));
		if (!ConfigCommon.CheckStatement(handleId, val))
		{
			return (false, null);
		}
		if (!ConfigCommon.BindString(HandleId, 1, id, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, new LogList<(string, object)>());
			return (false, null);
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		if (ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, new LogList<(string, object)>());
			return (false, null);
		}
		var (item, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		ConfigCommon.Reset(HandleId, new LogList<(string, object)>());
		return (item, NoLinq.ToArray<byte>((IEnumerable<byte>)array));
	}

	public static int? GetIntConfig(string id)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (IntCache.TryGetValue(id, out var value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<int> val = DeserializeConfig.Instance.ParseInt(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		IntCache[id] = val.Value;
		return val.Value;
	}

	public static float? GetFloatConfig(string id)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (FloatCache.TryGetValue(id, out var value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<float> val = DeserializeConfig.Instance.ParseFloat(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		FloatCache[id] = val.Value;
		return val.Value;
	}

	public static long? GetLong54Config(string id)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (Long54Cache.TryGetValue(id, out var value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<long> val = DeserializeConfig.Instance.ParseBigInt(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		Long54Cache[id] = val.Value;
		return val.Value;
	}

	public static bool? GetBoolConfig(string id)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (boolCache.TryGetValue(id, out var value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<bool> val = DeserializeConfig.Instance.ParseBoolean(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		boolCache[id] = val.Value;
		return val.Value;
	}

	public static string? GetStringConfig(string id)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (stringCache.TryGetValue(id, out string value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<string> val = DeserializeConfig.Instance.ParseString(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		stringCache[id] = val.Value;
		return val.Value;
	}

	public static IReadOnlyList<int>? GetIntArrayConfig(string id)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (IntListCache.TryGetValue(id, out int[] value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<int> val = DeserializeConfig.Instance.ParseInt(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		int position = val.Position;
		value = new int[val.Value];
		for (int i = 0; i < val.Value; i++)
		{
			DeserializeConfigResult<int> val2 = DeserializeConfig.Instance.ParseInt(array, position, (LogList<(string, object)>)(object)LogPair);
			if (!val2.Success)
			{
				return null;
			}
			position = val2.Position;
			value[i] = val2.Value;
		}
		IntListCache[id] = value;
		return value;
	}

	public static IReadOnlyList<float>? GetFloatArrayConfig(string id)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (FloatListCache.TryGetValue(id, out float[] value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<int> val = DeserializeConfig.Instance.ParseInt(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		int position = val.Position;
		value = new float[val.Value];
		for (int i = 0; i < val.Value; i++)
		{
			DeserializeConfigResult<float> val2 = DeserializeConfig.Instance.ParseFloat(array, position, (LogList<(string, object)>)(object)LogPair);
			if (!val2.Success)
			{
				return null;
			}
			position = val2.Position;
			value[i] = val2.Value;
		}
		FloatListCache[id] = value;
		return value;
	}

	public static IReadOnlyList<long>? GetLong54ArrayConfig(string id)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (Long54ListCache.TryGetValue(id, out long[] value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<int> val = DeserializeConfig.Instance.ParseInt(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		value = new long[val.Value];
		int position = val.Position;
		for (int i = 0; i < val.Value; i++)
		{
			DeserializeConfigResult<long> val2 = DeserializeConfig.Instance.ParseBigInt(array, position, (LogList<(string, object)>)(object)LogPair);
			if (!val2.Success)
			{
				return null;
			}
			position = val2.Position;
			value[i] = val2.Value;
		}
		Long54ListCache[id] = value;
		return value;
	}

	public static IReadOnlyList<string>? GetStringArrayConfig(string id)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (StringListCache.TryGetValue(id, out string[] value))
		{
			return value;
		}
		var (flag, array) = GetDataView(id);
		if (!flag)
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)id));
		DeserializeConfigResult<int> val = DeserializeConfig.Instance.ParseInt(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			return null;
		}
		int position = val.Position;
		value = new string[val.Value];
		for (int i = 0; i < val.Value; i++)
		{
			DeserializeConfigResult<string> val2 = DeserializeConfig.Instance.ParseString(array, position, (LogList<(string, object)>)(object)LogPair);
			if (!val2.Success)
			{
				return null;
			}
			position = val2.Position;
			value[i] = val2.Value;
		}
		StringListCache[id] = value;
		return value;
	}
}
