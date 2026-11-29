using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceWordSelectView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponents
	{
		public const int WordScroller = 0;

		public const int WordItem = 1;

		public const int ConfirmBtn = 2;

		public const int CancelBtn = 3;

		public const int TitleText = 4;
	}

	private const int WAITUPDATECOUNT = 1;

	private GenericScrollView<AdviceWordSelectItem>? ScrollView;

	private bool ScrollToDirty;

	private int WaitingLateUpdateFlag;

	private List<int> CurrentIds = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickCancelBtn)),
			(2, new Action(OnClickConfirmBtn))
		};
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollView<AdviceWordSelectItem>(GetScrollViewWithScrollbar(0), InitItem);
	}

	private ILayoutItem<AdviceWordSelectItem> InitItem(object wordIndex, UUIItem uiItem, int index)
	{
		AdviceWordSelectItem adviceWordSelectItem = new AdviceWordSelectItem(uiItem);
		adviceWordSelectItem.Update((int)wordIndex, AdviceModel.Instance.CurrentChangeWordType);
		return new LayoutItem<AdviceWordSelectItem>
		{
			Key = index,
			Value = adviceWordSelectItem
		};
	}

	private void OnClickConfirmBtn()
	{
		if (AdviceModel.Instance.CurrentChangeWordType == EChangeWordType.Sentence)
		{
			int currentPreSelectWordId = AdviceModel.Instance.CurrentPreSelectWordId;
			int currentPreSelectSentenceIndex = AdviceModel.Instance.CurrentPreSelectSentenceIndex;
			AdviceModel.Instance.CurrentSentenceWordMap[currentPreSelectSentenceIndex] = currentPreSelectWordId;
			AdviceModel.Instance.OnChangeSentence(currentPreSelectSentenceIndex);
		}
		else
		{
			AdviceModel.Instance.CurrentConjunctionId = AdviceModel.Instance.CurrentPreSelectWordId;
		}
		EventSystem.Instance.Emit(EEventName.OnChangeAdviceWord);
		CloseMe();
	}

	private void OnClickCancelBtn()
	{
		CloseMe();
	}

	protected override void OnAfterShow()
	{
		AdviceModel.Instance.CurrentPreSelectWordId = AdviceModel.Instance.CurrentSelectWordId;
		RefreshScroller();
		RefreshTitle();
	}

	private void RefreshTitle()
	{
		if (AdviceModel.Instance.CurrentChangeWordType == EChangeWordType.Sentence)
		{
			LguiUtil.Instance.SetLocalText(GetText(4), "AdvicePutSentence");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(4), "AdvicePutWord");
		}
	}

	private void RefreshScroller()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		EChangeWordType currentChangeWordType = AdviceModel.Instance.CurrentChangeWordType;
		List<int> list = new List<int>();
		if (currentChangeWordType == EChangeWordType.Sentence)
		{
			IReadOnlyList<AdviceSentence> adviceSentenceConfigs = AdviceConfig.Instance.GetAdviceSentenceConfigs();
			if (adviceSentenceConfigs != null)
			{
				foreach (AdviceSentence item in adviceSentenceConfigs)
				{
					AdviceSentence current = item;
					list.Add(current.Id);
				}
			}
		}
		else
		{
			IReadOnlyList<AdviceConjunction> adviceConjunctionConfigs = AdviceConfig.Instance.GetAdviceConjunctionConfigs();
			if (adviceConjunctionConfigs != null)
			{
				foreach (AdviceConjunction item2 in adviceConjunctionConfigs)
				{
					AdviceConjunction current2 = item2;
					list.Add(current2.Id);
				}
			}
		}
		CurrentIds = list;
		ScrollView.RefreshByData(CurrentIds);
		ScrollView.UnBindLateUpdate();
		ScrollToDirty = true;
		WaitingLateUpdateFlag = 0;
		ScrollView.BindLateUpdate(LateUpdate);
	}

	private void LateUpdate(float deltaTime)
	{
		if (ScrollToDirty && WaitingLateUpdateFlag >= 1)
		{
			ScrollToDirty = false;
			float progress = GetProgress(CurrentIds.ToArray());
			((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).SetScrollProgress(progress);
			ScrollView.UnBindLateUpdate();
		}
		WaitingLateUpdateFlag++;
	}

	private float GetProgress(int[] numbers)
	{
		int num = 0;
		for (int i = 0; i < numbers.Length; i++)
		{
			if (AdviceModel.Instance.CurrentSelectWordId == numbers[i])
			{
				num = i;
				break;
			}
		}
		if (numbers.Length > 1)
		{
			return (float)num / (float)(numbers.Length - 1);
		}
		return 0f;
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView?.ClearChildren();
	}
}
