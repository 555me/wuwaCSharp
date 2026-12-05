using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceShopTabView : UiTabViewBase
{
	private class EComponentDefine
	{
		public const int LoopShop = 0;

		public const int ShopItem = 1;
	}

	protected int ActivityId;

	private LoopScrollView<PhantomArenaEntranceShopItem, IPayShopUnionData>? ScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ActivityId = (int)ExtraParams;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		ScrollView = new LoopScrollView<PhantomArenaEntranceShopItem, IPayShopUnionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView = null;
	}

	protected override void OnBeforeShow()
	{
		OnRefreshGoods();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, EventRefreshGoods);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(EventRefreshGoods));
	}

	protected PhantomArenaEntranceShopItem InitItem()
	{
		return new PhantomArenaEntranceShopItem();
	}

	protected void EventRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		OnRefreshGoods();
	}

	protected void OnRefreshGoods()
	{
		PhantomArenaModel.Instance.OnShopViewOpen(ActivityId);
		List<object> shopList = PhantomArenaModel.Instance.GetShopList(ActivityId);
		ScrollView?.RefreshByData(shopList.ConvertAll((object shop) => (IPayShopUnionData)shop), keepContentPosition: false, null, playGridAnim: true);
	}
}
