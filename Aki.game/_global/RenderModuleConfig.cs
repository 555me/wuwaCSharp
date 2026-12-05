using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RenderModuleConfig : ConfigBase
{
	public Dictionary<int, LevelCustomPrimitiveData>? LevelCustomPrimitiveData;

	private static RenderModuleConfig? _Instance;

	public static RenderModuleConfig Instance => _Instance;

	protected override bool OnInit()
	{
		InitLevelCustomPrimitiveData();
		return true;
	}

	protected override bool OnClear()
	{
		LevelCustomPrimitiveData?.Clear();
		LevelCustomPrimitiveData = null;
		return true;
	}

	private void InitLevelCustomPrimitiveData()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		LevelCustomPrimitiveData = new Dictionary<int, LevelCustomPrimitiveData>();
		IReadOnlyList<LevelCustomPrimitiveData> configList = ConfigLevelCustomPrimitiveDataAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (LevelCustomPrimitiveData item in configList)
		{
			LevelCustomPrimitiveData current = item;
			LevelCustomPrimitiveData[current.PbDataId] = current;
		}
	}

	public static RenderModuleConfig GetOrCreateInstance()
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
		_Instance = new RenderModuleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RenderModuleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
