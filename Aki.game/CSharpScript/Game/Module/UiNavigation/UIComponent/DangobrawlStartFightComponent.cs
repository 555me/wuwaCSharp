using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlStartFightComponent : DangobrawlHotKeyComponentBase
{
	public DangobrawlStartFightComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool ShouldShow()
	{
		return DangobrawlHotKeyComponentBase.Registry?.GetBackpackView()?.IsFightBtnInteractive() == true;
	}

	protected override void OnRelease(HotKeyMap config)
	{
		DangobrawlHotKeyComponentBase.Registry?.GetBackpackView()?.ClickFightBtn();
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlFightStateModify, (Delegate)new Action<EDangoBrawlFightState, EDangoBrawlFightState>(OnFightStateModify));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlFightStateModify, (Delegate)new Action<EDangoBrawlFightState, EDangoBrawlFightState>(OnFightStateModify));
		base.OnRemoveEventListener();
	}

	private void OnCostChanged()
	{
		RequestRefresh();
	}

	private void OnFightStateModify(EDangoBrawlFightState state, EDangoBrawlFightState preState)
	{
		RequestRefresh();
	}
}
