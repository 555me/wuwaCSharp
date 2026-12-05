using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymBossCard : UiPanelBase
{
	private const int SHOW_GAP = 4;

	private CircleAttachView<int, LordGymBossCardItem> CircleExhibitionView;

	private GenericLayout<LordGymPageDot, int> PageDotLayout;

	private UUIItem? LeftBtn;

	private UUIItem? RightBtn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIGridLayout))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(MoveToLeft)),
			(5, new Action(MoveToRight))
		};
	}

	protected override void OnStart()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		LeftBtn = (val.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault()) : null);
		UUIButtonComponent? button2 = GetButton(5);
		val = ((button2 != null) ? new Nullable(((ULGUIBehaviour)button2).RootUIComp) : ((Nullable)null));
		RightBtn = (val.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault()) : null);
		UUIItem? item = GetItem(0);
		CircleExhibitionView = new CircleAttachView<int, LordGymBossCardItem>((item != null) ? ((UActorComponent)item).GetOwner() : null);
		CircleAttachView<int, LordGymBossCardItem> circleExhibitionView = CircleExhibitionView;
		UUIItem? item2 = GetItem(1);
		circleExhibitionView.CreateItems((item2 != null) ? ((UActorComponent)item2).GetOwner() : null, 4f, InitGrid);
		CircleExhibitionView.SetDragBeginCallback(HideSwitchBtn);
		CircleExhibitionView.SetPageLimitState(state: true);
		CircleExhibitionView.SetMoveMultiFactor(50f);
		PageDotLayout = new GenericLayout<LordGymPageDot, int>((UUILayoutBase)(object)GetGridLayout(8), InitPageDot);
	}

	private void HideSwitchBtn()
	{
		UUIItem? rightBtn = RightBtn;
		if (rightBtn != null)
		{
			rightBtn.SetUIActive(false);
		}
		UUIItem? leftBtn = LeftBtn;
		if (leftBtn != null)
		{
			leftBtn.SetUIActive(false);
		}
	}

	public void Refresh(List<int> ids)
	{
		if (CircleExhibitionView == null || PageDotLayout == null)
		{
			return;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(ids.Count > 1);
		}
		CircleExhibitionView.ReloadView(ids.Count, ids.ToArray());
		if (ids.Count > 1)
		{
			CircleExhibitionView.EnableDragEvent();
			int index = PageDotLayout.GetSelectedGridIndex();
			PageDotLayout.RefreshByData(ids, () =>
			{
				PageDotLayout?.SelectGridProxy((index >= 0) ? index : 0, fireEvent: true);
			});
		}
		else
		{
			CircleExhibitionView.DisableDragEvent();
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private LordGymPageDot InitPageDot()
	{
		return new LordGymPageDot();
	}

	private LordGymBossCardItem InitGrid(AActor actor, int index, int showNum)
	{
		LordGymBossCardItem lordGymBossCardItem = new LordGymBossCardItem(actor);
		lordGymBossCardItem.BindOnSelected(OnItemSelected);
		return lordGymBossCardItem;
	}

	private void OnItemSelected(int index)
	{
		PageDotLayout?.SelectGridProxy(index, fireEvent: true);
		UUIItem? rightBtn = RightBtn;
		if (rightBtn != null)
		{
			rightBtn.SetUIActive(true);
		}
		UUIItem? leftBtn = LeftBtn;
		if (leftBtn != null)
		{
			leftBtn.SetUIActive(true);
		}
	}

	private void MoveToLeft()
	{
		CircleExhibitionView?.MoveToNextItem(-1);
	}

	private void MoveToRight()
	{
		CircleExhibitionView?.MoveToNextItem(1);
	}
}
