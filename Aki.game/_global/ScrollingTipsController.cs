using System;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

[Controller(0)]
public class ScrollingTipsController : UiControllerBase
{
	private static ScrollingTipsController? _Instance;

	public static ScrollingTipsController Instance => _Instance;

	public void ShowTipsById(string id, params object[] parameters)
	{
		TableTextArgNew mainTextObj = new TableTextArgNew(TextConfig.Instance.GetTextContentIdById(id));
		GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, mainTextObj, null, parameters);
	}

	public void ShowTipsByText(string text)
	{
		GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new string[1] { text });
	}

	public void ShowTipsByTextId(string textId, params object[] parameters)
	{
		TableTextArgNew mainTextObj = new TableTextArgNew(textId);
		GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, mainTextObj, null, parameters);
	}

	public static ScrollingTipsController GetOrCreateInstance()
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
		_Instance = new ScrollingTipsController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ScrollingTipsController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
