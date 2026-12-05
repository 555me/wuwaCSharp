using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdivceSelectItem : UiPanelBase
{
	private static class EComponents
	{
		public const int Scroller = 0;

		public const int Content = 1;

		public const int BtnItem = 2;

		public const int LineItem = 3;
	}

	public const string SPRITEONE = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnOne.SP_AdviceBtnOne";

	public const string SPRITETWO = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnTwo.SP_AdviceBtnTwo";

	public const string SPRITETHREE = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnThree.SP_AdviceBtnThree";

	public const string SPRITEEXPRESSION = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnbiaoqing.SP_AdviceBtnbiaoqing";

	public const string SPRITECHANGE = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnHuan.SP_AdviceBtnHuan";

	public const string SPRITEADD = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnJia.SP_AdviceBtnJia";

	public const string SPRITEDECREASE = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnJian.SP_AdviceBtnJian";

	private readonly List<AdviceSelectBtnContentItem> AdviceSelectBtnContentItem = new List<AdviceSelectBtnContentItem>();

	private readonly List<AdviceSelectLineContentItem> AdviceSelectLineContentItem = new List<AdviceSelectLineContentItem>();

	public AdivceSelectItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void RefreshView(AdviceSelectItemData[] dataList)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ResetView();
		int num = 0;
		int num2 = 0;
		foreach (AdviceSelectItemData adviceSelectItemData in dataList)
		{
			if (adviceSelectItemData.GetIndex() != EAdviceSelectItemEnum.CutLine)
			{
				AdviceSelectBtnContentItem adviceSelectBtnItem = GetAdviceSelectBtnItem(num);
				adviceSelectBtnItem.GetRootItem().SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).ContentUIItem), false);
				adviceSelectBtnItem.RefreshView(adviceSelectItemData);
				num++;
			}
			else
			{
				GetLineItem(num2).GetRootItem().SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).ContentUIItem), false);
				num2++;
			}
		}
	}

	private void ResetView()
	{
		foreach (AdviceSelectBtnContentItem item in AdviceSelectBtnContentItem)
		{
			item.GetRootItem().SetUIActive(false);
			item.GetRootItem().SetUIParent(RootItem, false);
		}
		foreach (AdviceSelectLineContentItem item2 in AdviceSelectLineContentItem)
		{
			item2.GetRootItem().SetUIActive(false);
			item2.GetRootItem().SetUIParent(RootItem, false);
		}
	}

	private AdviceSelectBtnContentItem GetAdviceSelectBtnItem(int index)
	{
		if (AdviceSelectBtnContentItem.Count > index)
		{
			AdviceSelectBtnContentItem[index].GetRootItem().SetUIActive(true);
			return AdviceSelectBtnContentItem[index];
		}
		UUIItem val = LguiUtil.Instance.CopyItem(GetItem(2), null);
		val.SetUIActive(true);
		AdviceSelectBtnContentItem adviceSelectBtnContentItem = new AdviceSelectBtnContentItem(val);
		AdviceSelectBtnContentItem.Add(adviceSelectBtnContentItem);
		return adviceSelectBtnContentItem;
	}

	private AdviceSelectLineContentItem GetLineItem(int index)
	{
		if (AdviceSelectLineContentItem.Count > index)
		{
			AdviceSelectLineContentItem[index].GetRootItem().SetUIActive(true);
			return AdviceSelectLineContentItem[index];
		}
		UUIItem val = LguiUtil.Instance.CopyItem(GetItem(3), null);
		val.SetUIActive(true);
		AdviceSelectLineContentItem adviceSelectLineContentItem = new AdviceSelectLineContentItem(val);
		AdviceSelectLineContentItem.Add(adviceSelectLineContentItem);
		return adviceSelectLineContentItem;
	}
}
