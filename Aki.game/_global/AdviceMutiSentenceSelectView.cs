using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceMutiSentenceSelectView : UiViewBase
{
	private static class EComponents
	{
		public const int SortScroller = 0;

		public const int SortItem = 1;

		public const int WordScroller = 2;

		public const int WordItem = 3;

		public const int ConfirmBtn = 4;

		public const int CancelBtn = 5;

		public const int ScrollerBar = 6;

		public const int TitleText = 7;
	}

	private const int WAITUPDATECOUNT = 1;

	private GenericScrollView<AdviceSentenceSelectItem>? AdviceSentenceSelectScroller;

	private GenericScrollView<AdviceSentenceSelectItemContent>? AdviceWordScroller;

	private bool AdviceWordScrollerScrollToDirty;

	private int AdviceWordFlag;

	private bool AdviceSentenceSelectScrollerScrollToDirty;

	private int AdviceWordTypeFlag;

	public AdviceMutiSentenceSelectView(UiViewInfo info)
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
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIScrollbarComponent)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickCancelBtn)),
			(4, new Action(OnClickConfirmBtn))
		};
	}

	protected override void OnStart()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		AdviceSentenceSelectScroller = new GenericScrollView<AdviceSentenceSelectItem>(GetScrollViewWithScrollbar(0), CreateSortItem);
		AdviceWordScroller = new GenericScrollView<AdviceSentenceSelectItemContent>(GetScrollViewWithScrollbar(2), CreateWordItem);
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
		AdviceModel.Instance.CurrentSentenceSelectIndex = 0;
		AdviceModel.Instance.CurrentPreSentenceWordMap.Clear();
		foreach (KeyValuePair<int, int> item in AdviceModel.Instance.CurrentSentenceWordMap)
		{
			AdviceModel.Instance.CurrentPreSentenceWordMap[item.Key] = item.Value;
		}
		RefreshAdviceSort();
		RefreshTitle();
	}

	private ILayoutItem<AdviceSentenceSelectItem> CreateSortItem(object data, UUIItem uiItem, int index)
	{
		AdviceSentenceSelectItem adviceSentenceSelectItem = new AdviceSentenceSelectItem(uiItem);
		adviceSentenceSelectItem.UpdateItem((int)data);
		return new LayoutItem<AdviceSentenceSelectItem>
		{
			Key = index,
			Value = adviceSentenceSelectItem
		};
	}

	private ILayoutItem<AdviceSentenceSelectItemContent> CreateWordItem(object data, UUIItem uiItem, int index)
	{
		AdviceSentenceSelectItemContent adviceSentenceSelectItemContent = new AdviceSentenceSelectItemContent(uiItem);
		adviceSentenceSelectItemContent.UpdateItem((int)data);
		return new LayoutItem<AdviceSentenceSelectItemContent>
		{
			Key = index,
			Value = adviceSentenceSelectItemContent
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnClickAdviceSort, (Action)RefreshAdviceSort);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceSort, (Action)RefreshAdviceSort);
	}

	private void OnClickConfirmBtn()
	{
		foreach (KeyValuePair<int, int> item in AdviceModel.Instance.CurrentPreSentenceWordMap)
		{
			AdviceModel.Instance.CurrentSentenceWordMap.TryGetValue(item.Key, out var value);
			if (value != item.Value)
			{
				AdviceModel.Instance.OnChangeSentence(item.Key);
			}
		}
		foreach (KeyValuePair<int, int> item2 in AdviceModel.Instance.CurrentPreSentenceWordMap)
		{
			AdviceModel.Instance.CurrentSentenceWordMap[item2.Key] = item2.Value;
		}
		CloseMe();
		EventSystem.Instance.Emit(EEventName.OnChangeAdviceWord);
	}

	private void OnClickCancelBtn()
	{
		CloseMe();
	}

	private void RefreshTitle()
	{
		LguiUtil.Instance.SetLocalText(GetText(7), "AdvicePutSentence");
	}

	private void RefreshAdviceSort()
	{
		List<int> data = new List<int> { 0, 1 };
		AdviceSentenceSelectScroller.RefreshByData(data);
		RefreshAdviceSortWord();
		AdviceWordTypeFlag = 0;
		AdviceSentenceSelectScroller.UnBindLateUpdate();
		AdviceSentenceSelectScrollerScrollToDirty = true;
		AdviceSentenceSelectScroller.BindLateUpdate(AdviceSentenceSelectScrollerLateUpdate);
	}

	private void AdviceSentenceSelectScrollerLateUpdate(float deltaTime)
	{
		if (AdviceSentenceSelectScrollerScrollToDirty && AdviceWordTypeFlag >= 1)
		{
			AdviceSentenceSelectScrollerScrollToDirty = false;
			float wordTypeProgress = GetWordTypeProgress();
			((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).SetScrollProgress(wordTypeProgress);
			AdviceSentenceSelectScroller.UnBindLateUpdate();
		}
		AdviceWordTypeFlag++;
	}

	private float GetWordTypeProgress()
	{
		return AdviceModel.Instance.CurrentSentenceSelectIndex;
	}

	private void RefreshAdviceSortWord()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		IReadOnlyList<AdviceSentence> adviceSentenceConfigs = AdviceConfig.Instance.GetAdviceSentenceConfigs();
		if (adviceSentenceConfigs != null)
		{
			foreach (AdviceSentence item in adviceSentenceConfigs)
			{
				AdviceSentence current = item;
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		AdviceModel.Instance.CurrentPreSentenceWordMap.TryGetValue(AdviceModel.Instance.CurrentSentenceSelectIndex, out var value);
		IReadOnlyList<AdviceSentence> adviceSentenceConfigs = AdviceConfig.Instance.GetAdviceSentenceConfigs();
		int num = 0;
		if (adviceSentenceConfigs != null)
		{
			for (int i = 0; i < adviceSentenceConfigs.Count; i++)
			{
				AdviceSentence val = adviceSentenceConfigs[i];
				if (val.Id == value)
				{
					num = i;
					break;
				}
			}
			if (adviceSentenceConfigs.Count > 1)
			{
				return (float)num / (float)(adviceSentenceConfigs.Count - 1);
			}
			return 0f;
		}
		return 0f;
	}

	protected override void OnBeforeDestroy()
	{
		AdviceSentenceSelectScroller?.ClearChildren();
		AdviceSentenceSelectScroller = null;
		AdviceWordScroller?.ClearChildren();
		AdviceWordScroller = null;
	}
}
