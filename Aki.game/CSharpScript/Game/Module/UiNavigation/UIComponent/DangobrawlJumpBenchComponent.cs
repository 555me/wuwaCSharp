using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlJumpBenchComponent : HotKeyComponent
{
	public DangobrawlJumpBenchComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UUIItem val = DangoBrawlModel.Instance.GetViewRegistry()?.GetBackpackView()?.GetBenchHitItem();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			UiNavigationNewController.Instance.SetNavigationMousePositionForView(val);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
