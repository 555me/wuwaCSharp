using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityInstanceEntranceView : UiTickViewBase
{
	private enum EComponent
	{
		DynScrollView,
		ScrollItem,
		UiItemEntrance,
		TextureInstanceBG,
		TopItem,
		ContentItem,
		CaptionItem,
		TimeAndCountItem,
		LeftRewardItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityInstanceEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityInstanceEntranceView activityInstanceEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01da;
					}
					activityInstanceEntranceView.ViewData = activityInstanceEntranceView.OpenParam as ActivityInstanceEntranceData;
					activityInstanceEntranceView.InstanceDungeonCaptionItem = new PopupCaptionItem(activityInstanceEntranceView.GetItem(6));
					val2 = activityInstanceEntranceView.InstanceDungeonCaptionItem.CreateCaptionStateItem(activityInstanceEntranceView.OnClickCaptionStateBtn);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				activityInstanceEntranceView.RefreshCaptionStateItemByData(activityInstanceEntranceView.ViewData.GetActivityEntranceSelectItemData()?.GetCurrentSelectData());
				activityInstanceEntranceView.RefreshCaptionItemByData(activityInstanceEntranceView.ViewData.GetActivityEntranceCaptionItemData());
				List<UniTask> list = new List<UniTask>();
				activityInstanceEntranceView.ActivityInstanceEntranceInfoItem = new ActivityInstanceEntranceInfoItem();
				list.Add(activityInstanceEntranceView.ActivityInstanceEntranceInfoItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_RightInfo", activityInstanceEntranceView.GetItem(5)));
				activityInstanceEntranceView.InstanceDetectDynamicItem = new ActivityInstanceEntranceDynItem();
				activityInstanceEntranceView.InstanceLoopScroll = new DynamicScrollView<ActivityInstanceEntranceScrollItem, ActivityInstanceEntranceDynItem, ActivityEntranceItemData>(activityInstanceEntranceView.GetUIDynScrollViewComponent(0), activityInstanceEntranceView.GetItem(1), activityInstanceEntranceView.InstanceDetectDynamicItem, activityInstanceEntranceView.CreateInstanceGrid);
				list.Add(activityInstanceEntranceView.InstanceLoopScroll.Init());
				if (activityInstanceEntranceView.ViewData.GetActivityEntrancePointData() != null)
				{
					activityInstanceEntranceView.ActivityInstanceEntranceScoreItem = new ActivityInstanceEntranceScoreItem();
					list.Add(activityInstanceEntranceView.ActivityInstanceEntranceScoreItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsLScoreB", activityInstanceEntranceView.GetItem(8)));
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_01da;
				IL_01da:
				val.GetResult();
				activityInstanceEntranceView.ActivityInstanceEntranceInfoItem.RefreshView(activityInstanceEntranceView.ViewData);
				activityInstanceEntranceView.RefreshScoreItem(activityInstanceEntranceView.ViewData.GetActivityEntrancePointData());
				activityInstanceEntranceView.UpdateInstanceBg(activityInstanceEntranceView.ViewData);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ActivityInstanceEntranceData? ViewData;

	private ActivityInstanceEntranceInfoItem? ActivityInstanceEntranceInfoItem;

	private PopupCaptionItem? InstanceDungeonCaptionItem;

	private ActivityInstanceEntranceScoreItem? ActivityInstanceEntranceScoreItem;

	private int CurrentSelectMainUiIndex;

	private ActivityInstanceEntranceDynItem? InstanceDetectDynamicItem;

	private DynamicScrollView<ActivityInstanceEntranceScrollItem, ActivityInstanceEntranceDynItem, ActivityEntranceItemData>? InstanceLoopScroll;

	public ActivityInstanceEntranceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ActivityInstanceEntranceScrollItem CreateInstanceGrid(ActivityEntranceItemData data, UUIItem uiItem, int index)
	{
		return new ActivityInstanceEntranceScrollItem();
	}

	protected override void OnStart()
	{
		UiViewSequence.AddSequenceFinishEvent("Close01", FinishCloseSequenceEvent);
	}

	private void FinishCloseSequenceEvent(string _)
	{
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshActivityEntranceScroller, OnSelectActivityEntranceScrollItem);
		EventSystem.Instance.Add<int>(EEventName.RefreshActivityEntranceItemContent, OnRefreshActivityEntranceItemContent);
		EventSystem.Instance.Add(EEventName.OnRefreshInstancedRecommendLevel, (Action)OnRefreshInstancedRecommendLevel);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshActivityEntranceScroller, OnSelectActivityEntranceScrollItem);
		EventSystem.Instance.Remove<int>(EEventName.RefreshActivityEntranceItemContent, OnRefreshActivityEntranceItemContent);
		EventSystem.Instance.Remove(EEventName.OnRefreshInstancedRecommendLevel, (Action)OnRefreshInstancedRecommendLevel);
	}

	private void OnRefreshInstancedRecommendLevel()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ActivityInstanceEntranceInfoItem? activityInstanceEntranceInfoItem = ActivityInstanceEntranceInfoItem;
		if (activityInstanceEntranceInfoItem != null)
		{
			UniTaskExtensions.Forget(activityInstanceEntranceInfoItem.RefreshDropDownItem(ViewData));
		}
		ActivityInstanceEntranceInfoItem? activityInstanceEntranceInfoItem2 = ActivityInstanceEntranceInfoItem;
		if (activityInstanceEntranceInfoItem2 != null)
		{
			UniTaskExtensions.Forget(activityInstanceEntranceInfoItem2.RefreshRecommendLevelItem(ViewData));
		}
	}

	private void OnRefreshActivityEntranceItemContent(int uiIndex)
	{
		CurrentSelectMainUiIndex = uiIndex;
		UpdateScrollView();
		CheckAndShowDungeonArchiveExpireTips();
		ActivityInstanceEntranceInfoItem?.RefreshView(ViewData);
		UiViewSequence.PlaySequence("Xz");
	}

	private void OnSelectActivityEntranceScrollItem(int uiIndex)
	{
		CurrentSelectMainUiIndex = uiIndex;
		RefreshScrollView();
		ActivityInstanceEntranceInfoItem?.RefreshView(ViewData);
		UpdateInstanceBg(ViewData);
		UiViewSequence.PlaySequence("Xz");
	}

	private void OnClickCaptionStateBtn()
	{
		HelpController.Instance.OpenHelpById(242);
	}

	protected override void OnBeforeShow()
	{
		RefreshScrollView();
	}

	protected override void OnAfterShow()
	{
		CheckAndShowDungeonArchiveExpireTips();
	}

	private void CheckAndShowDungeonArchiveExpireTips()
	{
		int dungeonId = (ViewData.GetActivityEntranceSelectItemData()?.GetCurrentSelectData())?.GetInstanceDungeonId() ?? 0;
		InstanceDungeonController.Instance.CheckAndShowDungeonArchiveExpireTips(dungeonId);
	}

	private void RefreshCaptionItemByData(ActivityEntranceCaptionItemData? captionData)
	{
		InstanceDungeonCaptionItem.SetCloseCallBack(OnClickBtnClose);
		if (captionData == null)
		{
			InstanceDungeonCaptionItem?.SetUiActive(visibility: false);
			return;
		}
		InstanceDungeonCaptionItem?.SetUiActive(visibility: true);
		InstanceDungeonCaptionItem?.SetTitleByTextIdAndArgNew(captionData.GetName());
		string titleSpritePath = captionData.GetTitleSpritePath();
		if (!string.IsNullOrEmpty(titleSpritePath))
		{
			InstanceDungeonCaptionItem.SetTitleIconVisible(bVisible: true);
			InstanceDungeonCaptionItem.SetTitleIcon(titleSpritePath);
		}
		else
		{
			InstanceDungeonCaptionItem.SetTitleIconVisible(bVisible: false);
		}
		int helpId = captionData.GetHelpId();
		InstanceDungeonCaptionItem.SetHelpBtnActive(helpId != 0);
		InstanceDungeonCaptionItem.SetHelpCallBack(() =>
		{
			int helpId2 = ViewData.GetActivityEntranceCaptionItemData().GetHelpId();
			HelpController.Instance.OpenHelpById(helpId2);
		});
	}

	private void RefreshCaptionStateItemByData(ActivityEntranceItemData? entranceItemData)
	{
		int dungeonId = entranceItemData?.GetInstanceDungeonId() ?? 0;
		bool flag = InstanceDungeonEntranceModel.Instance.IsDungeonArchiveActivate(dungeonId);
		InstanceDungeonCaptionItem.SetCaptionStateActive(flag && entranceItemData != null);
		InstanceDungeonCaptionItem.SetCaptionChangeColor(useChangeColor: false);
		if (flag)
		{
			if (InstanceDungeonEntranceModel.Instance.HasDungeonArchive(dungeonId))
			{
				InstanceDungeonCaptionItem.SetCaptionStateTip("instance_HaveRecord");
				InstanceDungeonCaptionItem.SetCaptionChangeColor(useChangeColor: true);
			}
			else if (InstanceDungeonEntranceModel.Instance.IsDungeonSupportAndWithoutArchive(dungeonId))
			{
				InstanceDungeonCaptionItem.SetCaptionStateTip("instance_Record_leave");
			}
		}
	}

	private void UpdateInstanceBg(ActivityInstanceEntranceData? data)
	{
		if (data == null || data.GetActivityEntranceSelectItemData() == null)
		{
			UUITexture? texture = GetTexture(3);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		string text = data.GetActivityEntranceSelectItemData().GetCurrentSelectData()?.GetBgPath();
		if (string.IsNullOrEmpty(text))
		{
			UUITexture? texture2 = GetTexture(3);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
		else
		{
			SetTextureByPath(text, GetTexture(3));
		}
	}

	private void RefreshScoreItem(ActivityEntrancePointData? data)
	{
		if (data != null)
		{
			ActivityInstanceEntranceScoreItem?.SetActive(visibility: true);
			ActivityInstanceEntranceScoreItem?.RefreshView(data);
		}
	}

	private void OnClickBtnClose()
	{
		UiViewSequence.PlaySequencePurely("Close01", blockClick: true);
	}

	private void RefreshScrollView()
	{
		IReadOnlyList<ActivityEntranceItemData> showDataBySelectElement = ViewData.GetActivityEntranceSelectItemData().GetShowDataBySelectElement(CurrentSelectMainUiIndex, 0);
		foreach (ActivityEntranceItemData item in showDataBySelectElement)
		{
			if (item.GetSelectState())
			{
				item.GetSelectCallBack()?.Invoke(item.GetSelectDataIndex());
			}
		}
		InstanceLoopScroll.RefreshByData(showDataBySelectElement);
	}

	private void UpdateScrollView()
	{
		IReadOnlyList<ActivityEntranceItemData> showDataBySelectElement = ViewData.GetActivityEntranceSelectItemData().GetShowDataBySelectElement(CurrentSelectMainUiIndex, 0);
		for (int i = 0; i < InstanceLoopScroll.GetScrollItemCount(); i++)
		{
			(InstanceLoopScroll?.GetScrollItemFromIndex(i))?.Update(showDataBySelectElement[i], i);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (InstanceLoopScroll != null)
		{
			InstanceLoopScroll.ClearChildren();
			InstanceLoopScroll = null;
		}
	}
}
