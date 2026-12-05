namespace CSharpScript.Game.Module.UiNavigation;

public class LongTimeToTriggerInScrollComponent : LongTimeToTriggerComponent
{
	public LongTimeToTriggerInScrollComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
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
