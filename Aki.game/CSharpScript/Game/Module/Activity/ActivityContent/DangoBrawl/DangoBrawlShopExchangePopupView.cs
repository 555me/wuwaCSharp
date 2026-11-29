using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlShopExchangePopupView : GameplayExchangePopView
{
	private const int LimitTextIndex = 10;

	private const int LeftTimeItemIndex = 15;

	private const int LeftTimeTextIndex = 16;

	private const string LimitTextColor = "FED12E";

	public DangoBrawlShopExchangePopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override NumberSelectComponent CreateNumberSelectComponent(UUIItem item)
	{
		return new DangoBrawlShopNumSelectComponent(item);
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.SetTitleByTextIdAndArg("DangoBrawlBattleUIText_037");
		base.OnBeforeShow();
		RefreshLimitTextExtra();
	}

	private void RefreshLimitTextExtra()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (ViewProxy != null)
		{
			UUIItem? item = GetItem(15);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIText? text = GetText(16);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(ViewProxy.LeftTimeItemVisible && ViewProxy.LeftTimeTextVisible);
			}
			UUIText text2 = GetText(10);
			bool limitTextItemVisible = ViewProxy.LimitTextItemVisible;
			((UUIItem)text2).SetUIActive(limitTextItemVisible);
			if (limitTextItemVisible)
			{
				GameplayShopUtil.SetText(text2, ViewProxy.LimitTextData);
				((UUIItem)text2).SetColor(FColor.FromHex("FED12E"));
			}
		}
	}
}
