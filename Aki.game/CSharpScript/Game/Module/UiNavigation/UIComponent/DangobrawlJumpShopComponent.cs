using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlJumpShopComponent : DangobrawlHotKeyComponentBase
{
	public DangobrawlJumpShopComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool ShouldShow()
	{
		UUIItem val = DangobrawlHotKeyComponentBase.Registry?.GetBackpackView()?.GetShopHitItem();
		if (val != null)
		{
			return ((UnrealObject)val).IsValid();
		}
		return false;
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UUIItem val = DangobrawlHotKeyComponentBase.Registry?.GetBackpackView()?.GetShopHitItem();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			UiNavigationNewController.Instance.SetNavigationMousePositionForView(val);
		}
	}
}
