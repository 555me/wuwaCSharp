using System;

namespace CSharpScript.Game.Ui;

public class LguiEventSystemController : ControllerBase
{
	private static LguiEventSystemController? _Instance;

	public static LguiEventSystemController Instance => _Instance;

	protected override bool OnInit()
	{
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		return true;
	}

	private void AddEvents()
	{
		InputDistributeController.Instance.BindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "UI左键点击", "UI右键点击" }), OnClickedMouse);
		InputDistributeController.Instance.BindAxis("WheelAxis", OnInputWheelAxis);
	}

	private void RemoveEvents()
	{
		InputDistributeController.Instance.UnBindActions(new _003C_003Ez__ReadOnlyArray<string>(new string[2] { "UI左键点击", "UI右键点击" }), OnClickedMouse);
		InputDistributeController.Instance.UnBindAxis("WheelAxis", OnInputWheelAxis);
	}

	private void OnClickedMouse(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		LguiEventSystemManager.Instance.ClickedMouse(actionName, actionType);
	}

	private void OnInputWheelAxis(string axisName, float value, InputIdentification identification)
	{
		LguiEventSystemManager.Instance.InputWheelAxis(axisName, value);
	}

	public static LguiEventSystemController GetOrCreateInstance()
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
		_Instance = new LguiEventSystemController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LguiEventSystemController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
