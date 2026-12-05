using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattleCardRecycleComponent : LongTimeToTriggerComponent
{
	protected PhantomArenaBattleProxy? ProxyInternal;

	protected PhantomArenaBattleProxy? Proxy
	{
		get
		{
			if (ProxyInternal == null)
			{
				ProxyInternal = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleView)?.OpenParam as PhantomArenaBattleProxy;
			}
			return ProxyInternal;
		}
	}

	public PhantomArenaBattleCardRecycleComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void ClickButton(string tag)
	{
		if (Proxy != null)
		{
			Proxy.GamepadLogic.TriggerRecycleCard();
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (Proxy == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (!Proxy.GamepadLogic.IsInCardSelectState)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (Proxy.IsInPanelInteract && !Proxy.IsMainInVisible)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}
}
