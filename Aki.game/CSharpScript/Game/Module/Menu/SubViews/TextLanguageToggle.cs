using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class TextLanguageToggle : LanguageToggleBase
{
	protected override void OnStart()
	{
		base.OnStart();
		((UUIItem)GetText(2)).SetUIActive(false);
	}

	public void SetSpriteActive(bool isShow)
	{
	}
}
