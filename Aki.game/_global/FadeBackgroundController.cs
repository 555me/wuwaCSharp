using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

[Controller(0)]
public class FadeBackgroundController : ControllerBase
{
	private static FadeBackgroundController? _Instance;

	public static FadeBackgroundController Instance => _Instance;

	public void OpenFadeBackground(IFadeBackgroundType fadeBackground)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if ((int)fadeBackground.Type != 2)
		{
			Log.Instance.Error((ELogModule)218, (ELogAuthor)46, "[黑幕]不支持的FadeBackground类型", new ReadOnlySpan<(string, object)>(("type", (object)fadeBackground.Type)));
			return;
		}
		IFadeBackgroundUiPrefab val = (IFadeBackgroundUiPrefab)fadeBackground;
		if ((int)((IFadeBackgroundUiPrefabType)val.PrefabType).Type != 0)
		{
			Log.Instance.Error((ELogModule)218, (ELogAuthor)46, "[黑幕]不支持的FadeBackground预制体类型", new ReadOnlySpan<(string, object)>(("type", (object)((IFadeBackgroundUiPrefabType)val.PrefabType).Type)));
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.BlackScreenTextView))
		{
			UiManager.Instance.CloseView(EUiViewName.BlackScreenTextView);
		}
		UiManager.Instance.OpenView(EUiViewName.BlackScreenTextView, val.PrefabType);
	}

	public void CloseFadeBackground()
	{
		UiManager.Instance.CloseView(EUiViewName.BlackScreenTextView);
	}

	protected override bool OnClear()
	{
		CloseFadeBackground();
		return true;
	}

	public static FadeBackgroundController GetOrCreateInstance()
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
		_Instance = new FadeBackgroundController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FadeBackgroundController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
