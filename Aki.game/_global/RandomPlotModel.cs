using System;
using System.Collections.Generic;

[Model(0)]
public class RandomPlotModel : ModelBase
{
	public Dictionary<int, RandomPlotItem> RandomPlotMap = new Dictionary<int, RandomPlotItem>();

	public Dictionary<int, int[]> InstanceTriggerGroupMap = new Dictionary<int, int[]>();

	public Dictionary<int, IRandomPlotCondition>? InstanceConditionMap;

	private static RandomPlotModel? _Instance;

	public static RandomPlotModel Instance => _Instance;

	public static RandomPlotModel GetOrCreateInstance()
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
		_Instance = new RandomPlotModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RandomPlotModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
