using UnrealEngine;

namespace CSharpScript.Game.Ui.PhoneMessage.View;

public class PhoneSystemChatProxy
{
	private PhoneMsgPanelViewBig View;

	public void RegisterView(PhoneMsgPanelViewBig view)
	{
		View = view;
	}

	public void SetChatSelectPanelBlackMarkEnable(bool isEnable)
	{
		View.SetChatSelectPanelBlackMarkEnable(isEnable);
	}

	public void OnGamepadFocusPartner(UUISelectableComponent component)
	{
		View.OnGamepadFocusPartner(component);
	}
}
