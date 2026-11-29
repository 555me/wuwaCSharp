using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlViewManager
{
	public static bool TryBlockIfHolding(int? uid = null)
	{
		DangoBrawlTouchController touchController = DangoBrawlModel.Instance.GetTouchController();
		if (touchController == null)
		{
			return false;
		}
		if (!touchController.GetInteractionFsm().IsBlocking())
		{
			return false;
		}
		if (uid.HasValue && uid.Value == touchController.FsmSourceUid)
		{
			return false;
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips006");
		return true;
	}

	public static bool TryBlockIfThreeChoose(bool showTips = true)
	{
		if (!ActivityDangoBrawlController.Instance.IsThreeChooseBlocking())
		{
			return false;
		}
		if (showTips)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips001");
		}
		return true;
	}

	public static bool TryBlockIfLayerMode(bool showTips = true)
	{
		DangoBrawlTouchController touchController = DangoBrawlModel.Instance.GetTouchController();
		if (touchController == null)
		{
			return false;
		}
		if (!touchController.IsLayerMode)
		{
			return false;
		}
		if (showTips)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips007");
		}
		return true;
	}

	public static bool TryBlockIfCombineUniqueWeapon(DangoBrawlCombineRowData data, bool showTips = true)
	{
		ActivityDangoBrawlData myActivityData = ActivityDangoBrawlController.Instance.MyActivityData;
		if (myActivityData == null)
		{
			return false;
		}
		bool flag = DangoBrawlCombineUtil.IsBlockedByUniqueWeapon(myActivityData, data);
		if (flag & showTips)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips008");
		}
		return flag;
	}

	public static bool TryBlockIfOverWeight(bool showTips = true)
	{
		ActivityDangoBrawlData myActivityData = ActivityDangoBrawlController.Instance.MyActivityData;
		if (myActivityData == null)
		{
			return false;
		}
		int num = DangoBrawlModel.Instance.GetDataController()?.GetViewCost() ?? 0;
		int num2 = myActivityData.FightersServerData.GetSelfFighter()?.Cost ?? 0;
		bool flag = num > num2;
		if (flag & showTips)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips002");
		}
		return flag;
	}

	public static bool TryBlockIfNoEnoughtCoin(int price, bool showTips = true)
	{
		ActivityDangoBrawlData myActivityData = ActivityDangoBrawlController.Instance.MyActivityData;
		if (myActivityData == null)
		{
			return false;
		}
		bool flag = price > myActivityData.ShopCoin;
		if (flag & showTips)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips003");
			return true;
		}
		return flag;
	}

	public static bool TryBlockHoverEffect()
	{
		return DangoBrawlModel.Instance.GetTouchController()?.IsDragging ?? false;
	}
}
