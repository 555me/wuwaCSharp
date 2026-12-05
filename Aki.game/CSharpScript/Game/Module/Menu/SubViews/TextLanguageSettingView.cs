using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class TextLanguageSettingView : LanguageSettingViewBase<TextLanguageToggle>
{
	public TextLanguageSettingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override TextLanguageToggle? CreateToggle(UUIItem uiItem, int index, bool isToggled)
	{
		TextLanguageToggle textLanguageToggle = new TextLanguageToggle();
		textLanguageToggle.Initialize(uiItem, index, isToggled);
		return textLanguageToggle;
	}

	protected override void OnRefreshView(TextLanguageToggle newToggle)
	{
		string mainText = MenuDataIns.OptionsNameList[newToggle.GetIndex()];
		newToggle.SetMainText(mainText);
	}

	protected override void OnSelected(TextLanguageToggle newToggle, EToggleState newToggleState)
	{
		newToggle.SetSpriteActive(isShow: true);
	}
}
