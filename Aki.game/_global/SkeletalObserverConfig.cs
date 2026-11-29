using System;
using AkiClient.Game.Aki.Data.Entity.Struct;

[Config(0)]
public class SkeletalObserverConfig : ConfigBase
{
	private static SkeletalObserverConfig? _Instance;

	public static SkeletalObserverConfig Instance => _Instance;

	public SModelConfig? GetMeshConfig(int meshId)
	{
		return DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, meshId.ToString());
	}

	public static SkeletalObserverConfig GetOrCreateInstance()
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
		_Instance = new SkeletalObserverConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkeletalObserverConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
