using System;
using CSharpScript.Game.Ui;

[Controller(0)]
public class CommonSuccessController : UiControllerBase
{
	private static CommonSuccessController? _Instance;

	public static CommonSuccessController Instance => _Instance;

	public static void OpenCommonSuccessView(CommonSuccessData? data = null, Action? finishCallback = null)
	{
		CommonSuccessData param = data ?? new CommonSuccessData();
		UiManager.Instance.OpenView(EUiViewName.CommonSuccessView, param, (bool success, int viewId) =>
		{
			finishCallback?.Invoke();
		});
	}

	public static CommonSuccessController GetOrCreateInstance()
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
		_Instance = new CommonSuccessController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonSuccessController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
