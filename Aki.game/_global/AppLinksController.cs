using System;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher;

[Controller(0)]
public class AppLinksController : ControllerBase
{
	private static AppLinksController? _Instance;

	public static AppLinksController Instance => _Instance;

	protected override bool OnInit()
	{
		RegisterDeepValueHandle();
		return ((ControllerBase)this).OnInit();
	}

	protected override bool OnClear()
	{
		UnregisterDeepValueHandle();
		return ((ControllerBase)this).OnClear();
	}

	private void RegisterDeepValueHandle()
	{
		AppLinks.Instance.SetDeepValueHandle($"{10009}", (Action<string, string>)OpenGachaView);
		AppLinks.Instance.SetDeepValueHandle($"{10053}", (Action<string, string>)OpenActivityView);
	}

	private void UnregisterDeepValueHandle()
	{
		AppLinks.Instance.RemoveDeepValueHandle($"{10009}");
		AppLinks.Instance.RemoveDeepValueHandle($"{10053}");
	}

	private bool CanOpenView()
	{
		if (GameModeModel.Instance.WorldDone && !GameModeModel.Instance.Loading && UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			return true;
		}
		return false;
	}

	private void OpenGachaView(string deepValue, string source)
	{
		if (CanOpenView())
		{
			FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Gacha);
		}
	}

	private void OpenActivityView(string deepValue, string source)
	{
		if (CanOpenView())
		{
			FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Activity);
		}
	}

	public static AppLinksController GetOrCreateInstance()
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
		_Instance = new AppLinksController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AppLinksController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
