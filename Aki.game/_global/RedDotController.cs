using System;
using UnrealEngine;

[Controller(0)]
public class RedDotController : ControllerBase
{
	private static RedDotController? _Instance;

	public static RedDotController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	public void BindRedDot(ERedDotName name, UUIItem? uiItem = null, Action<bool, int>? stateChangeCallback = null, int uId = 0)
	{
		RedDotModel.Instance.GetRedDot(name)?.BindUi(uId, uiItem, stateChangeCallback);
	}

	public void UnBindRedDot(ERedDotName name)
	{
		RedDotModel.Instance.GetRedDot(name)?.UnBindUi();
	}

	public void UnBindRedDotAndClearData(ERedDotName name)
	{
		RedDotModel.Instance.GetRedDot(name)?.UnBindUiAndClearData();
	}

	public void UnBindGivenUi(ERedDotName name, UUIItem uiItem = null, int uId = 0)
	{
		RedDotModel.Instance.GetRedDot(name)?.UnBindGivenUi(uId, uiItem);
	}

	public void UnBindGivenUiAndDeleteData(ERedDotName name, UUIItem uiItem = null, int uId = 0)
	{
		RedDotModel.Instance.GetRedDot(name)?.UnBindGivenUiAndDeleteData(uId, uiItem);
	}

	public static RedDotController GetOrCreateInstance()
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
		_Instance = new RedDotController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RedDotController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
