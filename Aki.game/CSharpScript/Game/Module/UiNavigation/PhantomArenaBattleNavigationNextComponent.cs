using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattleNavigationNextComponent : NavigationGroupNextComponent
{
	protected PhantomArenaBattleDetailsViewProxy? Proxy;

	public PhantomArenaBattleNavigationNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInit()
	{
		base.OnInit();
		Proxy = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleDetailsView)?.OpenParam as PhantomArenaBattleDetailsViewProxy;
	}

	protected override void JumpToNextGroupListener()
	{
		base.JumpToNextGroupListener();
		if (Proxy != null)
		{
			Proxy.SetIsInGamepadNavigation(isInGamepadNavigation: true);
		}
	}

	protected override void OnRelease(HotKeyMap config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.OnRelease(config);
		if (Proxy != null)
		{
			Proxy.SetIsInGamepadNavigation(isInGamepadNavigation: true);
		}
	}
}
