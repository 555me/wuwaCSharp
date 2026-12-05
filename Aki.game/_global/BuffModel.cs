using System;
using System.Collections.Generic;

[Model(0)]
public class BuffModel : ModelBase
{
	private readonly Dictionary<long, BuffDefinition> BuffDefMaps = new Dictionary<long, BuffDefinition>();

	private static BuffModel? _Instance;

	public int HandlePrefix { get; set; }

	public int LastHandle { get; set; } = 1;

	public static BuffModel Instance => _Instance;

	protected override bool OnClear()
	{
		BuffDefMaps.Clear();
		return true;
	}

	public void Add(long buffId, BuffDefinition buffDefinition)
	{
		BuffDefMaps[buffId] = buffDefinition;
	}

	public BuffDefinition? Get(long buffId)
	{
		return BuffDefMaps.GetValueOrDefault(buffId);
	}

	public void ClearAllDefs()
	{
		Log.Instance.Info((ELogModule)144, (ELogAuthor)103, "[热更][db_buff.db] 清空解析后缓存", new ReadOnlySpan<(string, object)>(("清空前条数", (object)BuffDefMaps.Count)));
		BuffDefMaps.Clear();
	}

	public static BuffModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BuffModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuffModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
