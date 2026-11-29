using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class ClickBtnInScrollReleaseComponent : HotKeyComponent
{
	public ClickBtnInScrollReleaseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		ClickButton(config.BindButtonTag);
	}

	private void ClickButton(string tag)
	{
		if (tag == "tag1")
		{
			UiNavigationNewController.Instance.HotKeyCloseView();
			return;
		}
		UiNavigationNewController.Instance.ClickButton(tag);
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!string.IsNullOrEmpty(bindButtonTag))
		{
			TsUiNavigationBehaviorListener activeListenerByTag = viewHandle.GetActiveListenerByTag(bindButtonTag);
			if (activeListenerByTag == null)
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			}
			else if (!activeListenerByTag.IsInNormalScrollDisplayByGridActor())
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			}
			else
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, activeListenerByTag.IsListenerActive());
			}
		}
	}
}
