using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlOpenCombineTipsComponent : DangobrawlHotKeyComponentBase
{
	public DangobrawlOpenCombineTipsComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool ShouldShow()
	{
		int hoveredConfigId = GetHoveredConfigId();
		bool flag = hoveredConfigId > 0 && DangoBrawlCombineUtil.HasCombineInfo(hoveredConfigId);
		return (DangobrawlHotKeyComponentBase.CurrentSelection == null) & flag;
	}

	protected override void OnRelease(HotKeyMap config)
	{
		DangoBrawlSelection currentHovered = DangobrawlHotKeyComponentBase.CurrentHovered;
		if (currentHovered != null && currentHovered.Id > 0)
		{
			int hoveredConfigId = GetHoveredConfigId();
			if (hoveredConfigId > 0 && DangoBrawlCombineUtil.HasCombineInfo(hoveredConfigId))
			{
				bool flag = currentHovered.Source != EDragSourceKind.Shop;
				UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
				{
					FocusConfigId = hoveredConfigId,
					AllowCombine = flag,
					FocusUid = (flag ? currentHovered.Id : 0),
					UseActData = true,
					ShowIntoSelf = true,
					ShowSelfIntoOther = true
				});
			}
		}
	}

	private static int GetHoveredConfigId()
	{
		DangoBrawlSelection currentHovered = DangobrawlHotKeyComponentBase.CurrentHovered;
		if (currentHovered == null || currentHovered.Id <= 0)
		{
			return -1;
		}
		ActivityDangoBrawlData activityDangoBrawlData = ActivityDangoBrawlController.Instance?.MyActivityData;
		if (activityDangoBrawlData == null)
		{
			return -1;
		}
		return currentHovered.Source switch
		{
			EDragSourceKind.Bag => activityDangoBrawlData.BagpackData?.GetItem(currentHovered.Id)?.MyConfigId ?? (-1), 
			EDragSourceKind.Bench => activityDangoBrawlData.BenchData?.GetItem(currentHovered.Id)?.MyConfigId ?? (-1), 
			EDragSourceKind.Shop => GetShopHoveredConfigId(activityDangoBrawlData, currentHovered.Id), 
			_ => -1, 
		};
	}

	private static int GetShopHoveredConfigId(ActivityDangoBrawlData actData, int uid)
	{
		int shopGoodsSlotIndex = actData.GetShopGoodsSlotIndex(uid);
		RepeatedField<DangoBrawlShopSlotInfo> shopSlots = actData.ShopSlots;
		if (shopGoodsSlotIndex < 0 || shopGoodsSlotIndex >= shopSlots.Count)
		{
			return -1;
		}
		DangoBrawlBaseItemInfo item = shopSlots[shopGoodsSlotIndex].Item;
		if (item == null)
		{
			return -1;
		}
		return item.ConfigId;
	}
}
