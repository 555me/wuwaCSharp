using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class ResolutionToggle : LanguageToggleBase
{
	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
	}

	public void SetMainRawText(string text)
	{
		MainText.SetText(text, true);
	}

	protected override void OnStart()
	{
		base.OnStart();
		((UUIItem)GetText(2)).SetUIActive(false);
	}
}
