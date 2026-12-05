using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceSortWordSelectView : UiViewBase
{
	private static class EComponents
	{
		public const int SortScroller = 0;

		public const int SortItem = 1;

		public const int WordScroller = 2;

		public const int WordItem = 3;

		public const int CancelBtn = 4;

		public const int ConfirmBtn = 5;

		public const int ScrollerBar = 6;

		public const int TitleText = 7;
	}

	private const int WAITUPDATECOUNT = 1;

	private GenericScrollView<AdviceWordTypeItem>? AdviceWordTypeScroller;

	private GenericScrollView<AdviceWordItem>? AdviceWordScroller;

	private bool AdviceWordScrollerScrollToDirty;

	private int AdviceWordFlag;

	private bool AdviceWordTypeScrollerScrollToDirty;

	private int AdviceWordTypeFlag;

	public AdviceSortWordSelectView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(6, typeof(UUIScrollbarComponent)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickCancelBtn)),
			(5, new Action(OnClickConfirmBtn))
		};
	}

	protected override void OnStart()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		AdviceWordTypeScroller = new GenericScrollView<AdviceWordTypeItem>(GetScrollViewWithScrollbar(0), CreateSortItem);
		AdviceWordScroller = new GenericScrollView<AdviceWordItem>(GetScrollViewWithScrollbar(2), CreateWordItem);
		UUIItem tempOriginalItem = AdviceWordScroller.TempOriginalItem;
		if (tempOriginalItem != null)
		{
			AActor owner = ((UActorComponent)tempOriginalItem).GetOwner();
			if (owner != null)
			{
				UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
				UUIButtonComponent val = (UUIButtonComponent)(object)((componentByClass is UUIButtonComponent) ? componentByClass : null);
				if (val != null)
				{
					owner.K2_DestroyComponent((UActorComponent)(object)val);
				}
			}
		}
		AdviceModel.Instance.PreSelectSortTypeId = AdviceModel.Instance.CurrentSelectSortTypeId;
		AdviceModel.Instance.PreSelectSortWordId = AdviceModel.Instance.CurrentSelectSortWordId;
		RefreshAdviceSort();
		RefreshTitle();
	}

	private ILayoutItem<AdviceWordTypeItem> CreateSortItem(object data, UUIItem uiItem, int index)
	{
		AdviceWordTypeItem adviceWordTypeItem = new AdviceWordTypeItem(uiItem);
		adviceWordTypeItem.UpdateItem((int)data);
		return new LayoutItem<AdviceWordTypeItem>
		{
			Key = index,
			Value = adviceWordTypeItem
		};
	}

	private ILayoutItem<AdviceWordItem> CreateWordItem(object data, UUIItem uiItem, int index)
	{
		AdviceWordItem adviceWordItem = new AdviceWordItem(uiItem);
		adviceWordItem.UpdateItem((int)data);
		return new LayoutItem<AdviceWordItem>
		{
			Key = index,
			Value = adviceWordItem
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnClickAdviceSort, (Action)RefreshAdviceSortWord);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceSort, (Action)RefreshAdviceSortWord);
	}

	private void OnClickConfirmBtn()
	{
		AdviceModel instance = AdviceModel.Instance;
		instance.CurrentWordMap[instance.CurrentSelectWordIndex] = instance.PreSelectSortWordId;
		CloseMe();
		EventSystem.Instance.Emit(EEventName.OnSelectAdviceWord);
	}

	private void OnClickCancelBtn()
	{
		CloseMe();
	}

	private void RefreshTitle()
	{
		LguiUtil.Instance.SetLocalText(GetText(7), "AdviceSelectWord");
	}

	private void RefreshAdviceSort()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AdviceWordType> adviceWordTypeConfigs = AdviceConfig.Instance.GetAdviceWordTypeConfigs();
		List<int> list = new List<int>();
		if (adviceWordTypeConfigs != null)
		{
			foreach (AdviceWordType item in adviceWordTypeConfigs)
			{
				AdviceWordType current = item;
				list.Add(current.Id);
			}
		}
		AdviceWordTypeScroller.RefreshByData(list);
		RefreshAdviceSortWord();
		AdviceWordTypeFlag = 0;
		AdviceWordTypeScroller.UnBindLateUpdate();
		AdviceWordTypeScrollerScrollToDirty = true;
		AdviceWordTypeScroller.BindLateUpdate(AdviceWordTypeScrollerLateUpdate);
	}

	private void AdviceWordTypeScrollerLateUpdate(float deltaTime)
	{
		if (AdviceWordTypeScrollerScrollToDirty && AdviceWordTypeFlag >= 1)
		{
			AdviceWordTypeScrollerScrollToDirty = false;
			float wordTypeProgress = GetWordTypeProgress();
			((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).SetScrollProgress(wordTypeProgress);
			AdviceWordTypeScroller.UnBindLateUpdate();
		}
		AdviceWordTypeFlag++;
	}

	private float GetWordTypeProgress()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AdviceWordType> adviceWordTypeConfigs = AdviceConfig.Instance.GetAdviceWordTypeConfigs();
		int num = 0;
		if (adviceWordTypeConfigs != null)
		{
			for (int i = 0; i < adviceWordTypeConfigs.Count; i++)
			{
				AdviceWordType val = adviceWordTypeConfigs[i];
				if (val.Id == AdviceModel.Instance.PreSelectSortTypeId)
				{
					num = i;
					break;
				}
			}
			if (adviceWordTypeConfigs.Count > 1)
			{
				return (float)num / (float)(adviceWordTypeConfigs.Count - 1);
			}
			return 0f;
		}
		return 0f;
	}

	private void RefreshAdviceSortWord()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int preSelectSortTypeId = AdviceModel.Instance.PreSelectSortTypeId;
		IReadOnlyList<AdviceWord> adviceWordConfigsByType = AdviceConfig.Instance.GetAdviceWordConfigsByType(preSelectSortTypeId);
		List<int> list = new List<int>();
		if (adviceWordConfigsByType != null)
		{
			foreach (AdviceWord item in adviceWordConfigsByType)
			{
				AdviceWord current = item;
				list.Add(current.Id);
			}
		}
		AdviceWordScroller.RefreshByData(list);
		AdviceWordFlag = 0;
		AdviceWordScroller.UnBindLateUpdate();
		AdviceWordScrollerScrollToDirty = true;
		AdviceWordScroller.BindLateUpdate(AdviceWordScrollerLateUpdate);
	}

	private void AdviceWordScrollerLateUpdate(float deltaTime)
	{
		if (AdviceWordScrollerScrollToDirty && AdviceWordFlag >= 1)
		{
			AdviceWordScrollerScrollToDirty = false;
			float wordProgress = GetWordProgress();
			((UUIScrollViewComponent)GetScrollViewWithScrollbar(2)).SetScrollProgress(wordProgress);
		}
		if (AdviceWordFlag >= 2)
		{
			float wordProgress2 = GetWordProgress();
			UUIScrollbarComponent? scrollScrollbar = GetScrollScrollbar(6);
			if (scrollScrollbar != null)
			{
				scrollScrollbar.SetValue(wordProgress2, true);
			}
			AdviceWordScroller.UnBindLateUpdate();
		}
		AdviceWordFlag++;
	}

	private float GetWordProgress()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int preSelectSortTypeId = AdviceModel.Instance.PreSelectSortTypeId;
		IReadOnlyList<AdviceWord> adviceWordConfigsByType = AdviceConfig.Instance.GetAdviceWordConfigsByType(preSelectSortTypeId);
		int num = 0;
		if (adviceWordConfigsByType != null)
		{
			for (int i = 0; i < adviceWordConfigsByType.Count; i++)
			{
				AdviceWord val = adviceWordConfigsByType[i];
				if (val.Id == AdviceModel.Instance.PreSelectSortWordId)
				{
					num = i;
					break;
				}
			}
			if (adviceWordConfigsByType.Count > 1)
			{
				return (float)num / (float)(adviceWordConfigsByType.Count - 1);
			}
			return 0f;
		}
		return 0f;
	}

	protected override void OnBeforeDestroy()
	{
		AdviceWordTypeScroller?.ClearChildren();
		AdviceWordTypeScroller = null;
		AdviceWordScroller?.ClearChildren();
		AdviceWordScroller = null;
	}
}
