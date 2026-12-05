using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorBrochureView : UiViewBase
{
	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<SpringManorBrochureItem, BrochureItemData>? ScrollList;

	private int ActivityId;

	private int ScrollToTargetIndex;

	private bool IsHideReward;

	public SpringManorBrochureView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
		CaptionItem = new PopupCaptionItem(GetItem(4));
		CaptionItem.SetHelpBtnActive(state: false);
		CaptionItem.SetCloseCallBack(() =>
		{
			UiManager.Instance.ResetToBattleView();
		});
		ScrollList = new GenericScrollViewNew<SpringManorBrochureItem, BrochureItemData>(GetScrollViewWithScrollbar(1), InitDeTermItem);
	}

	protected override void OnBeforeShow()
	{
		SpringManorBrochureViewOpenParam springManorBrochureViewOpenParam = OpenParam as SpringManorBrochureViewOpenParam;
		IsHideReward = springManorBrochureViewOpenParam?.IsHideReward ?? false;
		ActivityId = springManorBrochureViewOpenParam?.ActivityId ?? SpringManorModel.Instance.ActivityData.Id;
		CaptionItem?.SetTitleByTextIdAndArgNew("Brochure_ActivityName");
		CaptionItem?.SetHelpCallBack(OnClickMoreButton);
		RefreshBrochureItem();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBrochureBookItemStateUpdate, (Action)OnBrochureBookItemStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBrochureBookItemStateUpdate, (Action)OnBrochureBookItemStateUpdate);
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Content_In")
		{
			UUIItem val = ScrollList?.GetItemByIndex(ScrollToTargetIndex);
			if (val != null)
			{
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
				if (scrollViewWithScrollbar != null)
				{
					scrollViewWithScrollbar.ScrollTo(val, true);
				}
			}
		}
		else if (eventName == "Sequence_Brochure_Start_Unlock")
		{
			CheckAllItemPlayedSequence();
		}
	}

	private SpringManorBrochureItem InitDeTermItem()
	{
		SpringManorBrochureItem springManorBrochureItem = new SpringManorBrochureItem();
		springManorBrochureItem.SetToggleCallBack(ClickItem);
		springManorBrochureItem.SetClickGetButtonCallBack(ClickGetButton);
		return springManorBrochureItem;
	}

	private void OnClickMoreButton()
	{
		int helpId = ActivityModel.Instance.GetActivityById(ActivityId).GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void ClickGetButton(BrochureItemData? tabData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		int num = tabData?.ConfigId ?? 0;
		if (num > 0)
		{
			BookItemInfo bookItemDataById = SpringManorModel.Instance.ActivityData.GetBookItemDataById(num);
			if (bookItemDataById != null && (int)bookItemDataById.BookItemState == 1)
			{
				SpringManorController.Instance.RequestBrochureReward(ActivityId, EBrochureType.Brochure, num, isAllReward: true);
			}
		}
	}

	public void ClickItem(BrochureItemData? tabData)
	{
		SpringManorBrochureDetailViewOpenParam param = new SpringManorBrochureDetailViewOpenParam
		{
			ActivityId = ActivityId,
			StartIndex = (tabData?.Index ?? 0),
			IsHideReward = IsHideReward
		};
		UiManager.Instance.OpenView(EUiViewName.SpringManorBrochureDetailView, param);
	}

	private void OnBrochureBookItemStateUpdate()
	{
		RefreshBrochureItem();
	}

	private void RefreshBrochureItem()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		Nullable springManorBrochureByActivityAndType = SpringManorConfig.Instance.GetSpringManorBrochureByActivityAndType(ActivityId, EBrochureType.Brochure);
		if (!springManorBrochureByActivityAndType.HasValue)
		{
			return;
		}
		List<BrochureItemData> list = new List<BrochureItemData>();
		int num = 0;
		int num2 = -1;
		int num3 = -1;
		int num4 = 0;
		Brochure value;
		while (true)
		{
			int num5 = num4;
			value = springManorBrochureByActivityAndType.Value;
			if (num5 >= value.BookItemIdsLength)
			{
				break;
			}
			value = springManorBrochureByActivityAndType.Value;
			int num6 = value.BookItemIds(num4);
			if (SpringManorConfig.Instance.GetSpringManorBookItemById(num6).HasValue)
			{
				BrochureItemData brochureItemData = new BrochureItemData();
				if (IsHideReward)
				{
					brochureItemData.State = EBrochureState.Rewarded;
				}
				else
				{
					SpringManorData activityData = SpringManorModel.Instance.ActivityData;
					brochureItemData.State = activityData.GetBookItemStateById(num6);
				}
				if (brochureItemData.State == EBrochureState.Rewarded)
				{
					num++;
				}
				else if (num2 < 0 && brochureItemData.State == EBrochureState.Lock)
				{
					num2 = num4;
				}
				else if (num3 < 0 && brochureItemData.State == EBrochureState.Unlock)
				{
					num3 = num4;
				}
				brochureItemData.ConfigId = num6;
				brochureItemData.Index = num4;
				list.Add(brochureItemData);
			}
			num4++;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		object[] array = new object[2] { num, null };
		value = springManorBrochureByActivityAndType.Value;
		array[1] = value.BookItemIdsLength;
		instance.SetLocalTextNew(text, "Brochure_ProgressStatus", new _003C_003Ez__ReadOnlyArray<object>(array));
		ScrollToTargetIndex = ((num3 >= 0) ? num3 : ((num2 >= 0) ? num2 : 0));
		ScrollList?.RefreshByData(list);
	}

	private void CheckAllItemPlayedSequence()
	{
		foreach (SpringManorBrochureItem item in ScrollList?.GetScrollItemList() ?? new List<SpringManorBrochureItem>())
		{
			item.CheckPlayUnlockSequence();
		}
	}
}
