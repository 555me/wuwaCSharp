using System;

[Model(0)]
public class DangoGlobalModel : ModelBase
{
	public DangoGlobalConfig? Config;

	private static DangoGlobalModel? _Instance;

	public static DangoGlobalModel Instance => _Instance;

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
		Config = null;
	}

	public static DangoGlobalModel GetOrCreateInstance()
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
		_Instance = new DangoGlobalModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DangoGlobalModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
