using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattleComponentBase : HotKeyComponent
{
	private PhantomArenaBattleProxy? ProxyInternal;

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

	public PhantomArenaBattleComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (Proxy == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (Proxy.IsInPanelInteract)
		{
			if (Proxy.IsMainInVisible)
			{
				OnRefreshSelfHotKeyStateIsMainInVisible();
			}
			else
			{
				SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			}
		}
		else
		{
			OnRefreshSelfHotKeyStateImplement();
		}
	}

	protected virtual void OnRefreshSelfHotKeyStateImplement()
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected virtual void OnRefreshSelfHotKeyStateIsMainInVisible()
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
	}
}
