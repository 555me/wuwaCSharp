using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSubViewEvent : RoverlikeActionSubViewBase
{
	private class EComponents
	{
		public const int TexRole = 0;

		public const int ItemEventChoice = 1;

		public const int BtnConfirm = 2;

		public const int EventScroll = 3;
	}

	private GenericScrollViewNew<RoverlikeEventChoiceItem, IRoverlikeEventChoiceData>? EventChoiceLayout;

	private int EventIncId;

	private List<int> ChoiceList = new List<int>();

	private int SelectedChoiceId = -1;

	public override ERoverActionSubViewType SubViewType => ERoverActionSubViewType.SelectEvent;

	public override string ResourceId => "UiItem_RoverlikeGameEvent";

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<RoverlikeEventChoiceItem> gridProxyCreateFunction = CreateEventChoiceItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		EventChoiceLayout = new GenericScrollViewNew<RoverlikeEventChoiceItem, IRoverlikeEventChoiceData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeDestroy()
	{
		ChoiceList.Clear();
		SelectedChoiceId = -1;
		EventIncId = 0;
	}

	private void OnBtnConfirmClick()
	{
		TryInteractAction(() =>
		{
			if (SelectedChoiceId >= 0)
			{
				RoverlikeController.Instance.RoverRogueEventSelectRequest(EventIncId, SelectedChoiceId, (bool isSuccess) =>
				{
					if (isSuccess)
					{
						RoverlikeController.Instance.FinishActionSubView(IncId);
					}
				});
			}
		});
	}

	private void OnEventChoiceItemSelect(IRoverlikeEventChoiceData data)
	{
		if (data.ConfigId != SelectedChoiceId)
		{
			SelectedChoiceId = data.ConfigId;
			RefreshEventChoiceSelection();
			RefreshButtonState();
		}
	}

	private RoverlikeEventChoiceItem CreateEventChoiceItem()
	{
		RoverlikeEventChoiceItem roverlikeEventChoiceItem = new RoverlikeEventChoiceItem();
		roverlikeEventChoiceItem.BindOnItemSelect(OnEventChoiceItemSelect);
		return roverlikeEventChoiceItem;
	}

	private void RefreshEventChoiceLayout()
	{
		if (ChoiceList.Count == 0)
		{
			return;
		}
		List<IRoverlikeEventChoiceData> list = new List<IRoverlikeEventChoiceData>();
		foreach (int choice in ChoiceList)
		{
			RoverlikeEventChoiceData item = new RoverlikeEventChoiceData
			{
				ConfigId = choice
			};
			list.Add(item);
		}
		EventChoiceLayout.RefreshByData(list, OnEventChoiceLayoutRefreshed, playGridAnim: true);
	}

	private void OnEventChoiceLayoutRefreshed()
	{
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoverlikeEvent");
	}

	private void RefreshEventChoiceSelection()
	{
		int num = ChoiceList.IndexOf(SelectedChoiceId);
		if (num >= 0)
		{
			EventChoiceLayout.SelectGridProxy(num);
		}
	}

	private void RefreshButtonState()
	{
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(SelectedChoiceId >= 0);
		}
	}

	public override void OnRefreshSubView()
	{
		if (OpenParam is IRoverlikeEventOpenParam roverlikeEventOpenParam && roverlikeEventOpenParam.ChoiceList.Count != 0)
		{
			EventIncId = roverlikeEventOpenParam.EventIncId;
			ChoiceList = roverlikeEventOpenParam.ChoiceList;
			SelectedChoiceId = -1;
			RefreshEventChoiceLayout();
			RefreshButtonState();
		}
	}
}
