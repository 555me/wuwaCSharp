using System;
using System.Collections.Generic;

[Model(0)]
public class InstanceGameplayModeModel : ModelBase
{
	public EDefaultCameraMode DefaultCameraMode;

	public HashSet<long> DisabledCreatureSet = new HashSet<long>();

	private static InstanceGameplayModeModel? _Instance;

	public static InstanceGameplayModeModel Instance => _Instance;

	protected override bool OnClear()
	{
		ClearAll();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ClearAll();
		return true;
	}

	private void ClearAll()
	{
		DisabledCreatureSet.Clear();
	}

	public static InstanceGameplayModeModel GetOrCreateInstance()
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
		_Instance = new InstanceGameplayModeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceGameplayModeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
