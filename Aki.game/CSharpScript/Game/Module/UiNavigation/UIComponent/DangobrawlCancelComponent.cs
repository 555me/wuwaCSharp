using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlCancelComponent : DangobrawlHotKeyComponentBase
{
	public DangobrawlCancelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool ShouldShow()
	{
		bool flag = DangobrawlHotKeyComponentBase.InputPlatform == EInputPlatform.Gamepad;
		bool flag2 = DangobrawlHotKeyComponentBase.IsDragging || DangobrawlHotKeyComponentBase.IsHolding || DangobrawlHotKeyComponentBase.IsSticky;
		return flag & flag2;
	}

	protected override void OnRelease(HotKeyMap config)
	{
		DangobrawlHotKeyComponentBase.Touch?.CancelInteractionIfAny();
	}
}
