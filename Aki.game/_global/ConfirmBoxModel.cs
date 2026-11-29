using System;
using System.Collections.Generic;

[Model(0)]
public class ConfirmBoxModel : ModelBase
{
	public readonly HashSet<EConfirmBoxConfigId> NotShowAgainSet = new HashSet<EConfirmBoxConfigId>();

	private static ConfirmBoxModel? _Instance;

	public static ConfirmBoxModel Instance => _Instance;

	protected override bool OnClear()
	{
		NotShowAgainSet.Clear();
		return true;
	}

	public static ConfirmBoxModel GetOrCreateInstance()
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
		_Instance = new ConfirmBoxModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ConfirmBoxModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
