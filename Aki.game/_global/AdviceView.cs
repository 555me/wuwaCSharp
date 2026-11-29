using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceView : UiViewBase
{
	private static class EComponents
	{
		public const int ScorllerItem = 0;

		public const int Scroller = 1;

		public const int NullObject = 2;

		public const int ProgressText = 3;
	}

	private const int WAITUPDATECOUNT = 1;

	private GenericScrollView<AdviceItem>? ScrollView;

	private List<AdviceData>? AdviceDataArray;

	private bool ScrollToDirty;

	private int WaitingLateUpdateFlag;

	public AdviceView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollView<AdviceItem>(GetScrollViewWithScrollbar(1), InitItem);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnDeleteAdviceSuccess, (Action)RefreshScrollerView);
		EventSystem.Instance.Add(EEventName.OnCreateAdviceSuccess, (Action)RefreshScrollerView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDeleteAdviceSuccess, (Action)RefreshScrollerView);
		EventSystem.Instance.Remove(EEventName.OnCreateAdviceSuccess, (Action)RefreshScrollerView);
	}

	private void RefreshScrollerView()
	{
		RefreshScorller();
		RefreshShowItem();
		RefreshProgressText();
	}

	private ILayoutItem<AdviceItem> InitItem(object data, UUIItem uiItem, int index)
	{
		AdviceItem adviceItem = new AdviceItem(uiItem);
		adviceItem.Update((AdviceData)data);
		return new LayoutItem<AdviceItem>
		{
			Key = index,
			Value = adviceItem
		};
	}

	protected override void OnAfterShow()
	{
		RefreshScorller();
		RefreshShowItem();
		RefreshProgressText();
	}

	private void RefreshScorller()
	{
		AdviceData[] adviceArray = AdviceModel.Instance.GetAdviceArray();
		AdviceDataArray = new List<AdviceData>();
		if (adviceArray != null)
		{
			List<AdviceData> list = new List<AdviceData>();
			for (int num = adviceArray.Length - 1; num >= 0; num--)
			{
				list.Add(adviceArray[num]);
			}
			AdviceDataArray = list;
		}
		ScrollView.RefreshByData(AdviceDataArray);
		ScrollView.UnBindLateUpdate();
		ScrollToDirty = true;
		WaitingLateUpdateFlag = 0;
		ScrollView.BindLateUpdate(LateUpdate);
	}

	private void RefreshProgressText()
	{
		AdviceData[] adviceArray = AdviceModel.Instance.GetAdviceArray();
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("AdviceCreateLimit").GetValueOrDefault();
		LguiUtil.Instance.SetLocalText(GetText(3), "ReputationNormalValue", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			adviceArray?.Length ?? 0,
			valueOrDefault
		}));
	}

	private void LateUpdate(float deltaTime)
	{
		if (ScrollToDirty && WaitingLateUpdateFlag >= 1)
		{
			ScrollToDirty = false;
			float progress = GetProgress(AdviceDataArray.ToArray());
			((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).SetScrollProgress(progress);
			ScrollView.UnBindLateUpdate();
		}
		WaitingLateUpdateFlag++;
	}

	private float GetProgress(AdviceData[] dataArray)
	{
		int num = 0;
		long? adviceViewShowId = AdviceModel.Instance.AdviceViewShowId;
		for (int i = 0; i < dataArray.Length; i++)
		{
			if (adviceViewShowId.HasValue && dataArray[i].GetAdviceBigId() == adviceViewShowId)
			{
				num = i;
				break;
			}
		}
		if (dataArray.Length > 1)
		{
			return (float)num / (float)(dataArray.Length - 1);
		}
		return 0f;
	}

	private void RefreshShowItem()
	{
		AdviceData[] adviceArray = AdviceModel.Instance.GetAdviceArray();
		bool flag = adviceArray == null || adviceArray.Length == 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)scrollViewWithScrollbar).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(!flag);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView?.ClearChildren();
	}
}
