using System;
using CSharpScript.Game.Ui;

[Controller(0)]
public class SignalDecodeController : ControllerBase
{
	private static SignalDecodeController? _Instance;

	public static SignalDecodeController Instance => _Instance;

	public void Open(string id)
	{
		SignalDecodeModel.Instance.GameplayStart(id);
		UiManager.Instance.OpenView(EUiViewName.SignalDecodeView);
	}

	public static SignalDecodeController GetOrCreateInstance()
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
		_Instance = new SignalDecodeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SignalDecodeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
