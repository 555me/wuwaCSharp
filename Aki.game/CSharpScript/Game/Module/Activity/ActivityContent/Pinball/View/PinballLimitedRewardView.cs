using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballLimitedRewardView : UiTickViewBase
{
	private enum EComponents
	{
		ItemCaption,
		RewardItemScroll,
		RewardItem,
		BtnCommon,
		TxtTime,
		TextureIcon,
		TxName,
		TxMission,
		TxNum,
		BtnConfirmBase,
		SpBar,
		PanelBigRewardUndone,
		PanelBigRewardDone,
		BtnMonsterHead
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnBigRewardBtnClick_003Eb__18_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLimitedRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLimitedRewardView pinballLimitedRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				PinballTaskData pinballTaskData = null;
				List<PinballTaskData>.Enumerator enumerator = pinballLimitedRewardView.ActivityData.GetTimeLimitTaskList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						PinballTaskData current = enumerator.Current;
						if (current.TaskTab == EPinballTaskTab.BigReward)
						{
							pinballTaskData = current;
							break;
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (pinballTaskData != null && pinballTaskData.IsUnclaimed)
				{
					ConditionTask? data = pinballTaskData.Data;
					if (data != null)
					{
						_ = data.Id;
						if (true)
						{
							UniTask val2 = PinballController.Instance.RequestTaskReward(pinballLimitedRewardView.ActivityData, pinballTaskData.Data.Id);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnBigRewardBtnClick_003Eb__18_0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_00f6;
						}
					}
				}
				goto end_IL_000e;
				IL_00f6:
				val.GetResult();
				pinballLimitedRewardView.RefreshView();
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, pinballLimitedRewardView.ActivityData.Id);
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnTaskRewardBtnClick_003Eb__17_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLimitedRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLimitedRewardView pinballLimitedRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> claimableTimeLimitTaskIdListWithoutBigReward = pinballLimitedRewardView.ActivityData.GetClaimableTimeLimitTaskIdListWithoutBigReward();
					UniTask val = PinballController.Instance.RequestTaskRewardByTaskIds(pinballLimitedRewardView.ActivityData, claimableTimeLimitTaskIdListWithoutBigReward);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnTaskRewardBtnClick_003Eb__17_0_003Ed>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				pinballLimitedRewardView.RefreshView();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnTaskRewardBtnClick_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLimitedRewardView _003C_003E4__this;

		private void MoveNext()
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			PinballLimitedRewardView CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				UiAsyncTask task = new UiAsyncTask("PinballLimitedRewardView.RequestTaskReward", [AsyncStateMachine(typeof(_003C_003COnTaskRewardBtnClick_003Eb__17_0_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003COnTaskRewardBtnClick_003Eb__17_0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003COnTaskRewardBtnClick_003Eb__17_0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				});
				UniTaskExtensions.Forget(CS_0024_003C_003E8__locals2.RunAsyncTask(task));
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

	private PinballActivityData? ActivityData;

	private GenericScrollViewNew<PinballLimitedRewardTaskItem, PinballTaskData> TaskLayout;

	public PinballLimitedRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnBigRewardBtnClick));
		num++;
		span2[num] = (3, new Action(OnPreviewBtnClick));
		num++;
		span2[num] = (13, new Action(OnBigRewardItemTipsClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ActivityData = OpenParam as PinballActivityData;
		PopupCaptionItem popupCaptionItem = new PopupCaptionItem(GetItem(0));
		popupCaptionItem.SetCloseCallBack(OnCloseBtnClick);
		popupCaptionItem.SetHelpBtnActive(state: false);
		TaskLayout = new GenericScrollViewNew<PinballLimitedRewardTaskItem, PinballTaskData>(GetScrollViewWithScrollbar(1), CreateTaskItem);
		RefreshView(isPlayAnim: true);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnTick(float delta)
	{
		if (ActivityData == null)
		{
			CloseMe();
			return;
		}
		if (!ActivityData.CheckIfInRewardTime())
		{
			CloseMe();
			return;
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndRewardTime, localTextNew);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityData.Id)
		{
			RefreshView();
		}
	}

	private void RefreshView(bool isPlayAnim = false)
	{
		List<PinballTaskData> timeLimitTaskList = ActivityData.GetTimeLimitTaskList();
		List<PinballTaskData> list = new List<PinballTaskData>();
		foreach (PinballTaskData item in timeLimitTaskList)
		{
			if (item.TaskTab != EPinballTaskTab.BigReward)
			{
				list.Add(item);
			}
		}
		TaskLayout.RefreshByData(list, () =>
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
		}, isPlayAnim);
		RefreshProgress();
		RefreshBigRewardTask();
		RefreshBigRewardHeader();
	}

	private void RefreshBigRewardHeader()
	{
		int bigRewardFirstItemConfigId = GetBigRewardFirstItemConfigId();
		UUITexture texture = GetTexture(5);
		UUIText text = GetText(6);
		if (bigRewardFirstItemConfigId <= 0)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(bigRewardFirstItemConfigId);
		if (itemConfigData == null)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(text, itemConfigData.Name);
		if (!string.IsNullOrEmpty(itemConfigData.Icon) && texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(itemConfigData.Icon, texture);
		}
		else if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private int GetBigRewardFirstItemConfigId()
	{
		PinballTaskData pinballTaskData = null;
		List<PinballTaskData> list = ActivityData?.GetTimeLimitTaskList();
		if (list != null)
		{
			foreach (PinballTaskData item in list)
			{
				if (item.TaskTab == EPinballTaskTab.BigReward)
				{
					pinballTaskData = item;
					break;
				}
			}
		}
		int? num = (pinballTaskData?.RewardList?[0])?.ItemData?.ItemId;
		if (!num.HasValue || !(num > 0))
		{
			return 0;
		}
		return num.Value;
	}

	private void RefreshBigRewardTask()
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		List<PinballTaskData> timeLimitTaskList = ActivityData.GetTimeLimitTaskList();
		PinballTaskData pinballTaskData = null;
		foreach (PinballTaskData item2 in timeLimitTaskList)
		{
			if (item2.TaskTab == EPinballTaskTab.BigReward)
			{
				pinballTaskData = item2;
				break;
			}
		}
		UUIItem item = GetItem(12);
		UUIText text = GetText(11);
		if (pinballTaskData != null)
		{
			UUIText text2 = GetText(7);
			if (!string.IsNullOrEmpty(pinballTaskData.QuestNameTextKey))
			{
				LguiUtil.Instance.SetLocalTextNew(text2, pinballTaskData.QuestNameTextKey);
			}
			else if (text2 != null)
			{
				text2.SetText(pinballTaskData.QuestName, true);
			}
			UUIButtonComponent button = GetButton(9);
			if (item != null)
			{
				item.SetUIActive(pinballTaskData.IsFinished);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(pinballTaskData.IsDoing);
			}
			if (pinballTaskData.IsDoing)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "Pinball_Reward_Limited_bigaward");
			}
			if (button == null)
			{
				return;
			}
			int num;
			if (pinballTaskData.IsUnclaimed)
			{
				ConditionTask? data = pinballTaskData.Data;
				if (data == null)
				{
					num = 0;
				}
				else
				{
					_ = data.Id;
					num = 1;
				}
			}
			else
			{
				num = 0;
			}
			bool flag = (byte)num != 0;
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
			((UUISelectableComponent)button).SetSelfInteractive(flag);
			return;
		}
		UUIButtonComponent? button2 = GetButton(9);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshProgress()
	{
		PinballTaskData pinballTaskData = null;
		foreach (PinballTaskData timeLimitTask in ActivityData.GetTimeLimitTaskList())
		{
			if (timeLimitTask.TaskTab == EPinballTaskTab.BigReward)
			{
				pinballTaskData = timeLimitTask;
				break;
			}
		}
		int num = pinballTaskData?.Target ?? 0;
		int num2 = pinballTaskData?.Current ?? 0;
		int num3 = ((num > 0) ? Math.Min(num2, num) : num2);
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText($"{num3}/{num}", true);
		}
		float fillAmount = ((num > 0) ? ((float)num3 / (float)num) : 0f);
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
	}

	private PinballLimitedRewardTaskItem CreateTaskItem()
	{
		return new PinballLimitedRewardTaskItem
		{
			OnTaskRewardClick = OnTaskRewardBtnClick
		};
	}

	[AsyncStateMachine(typeof(_003COnTaskRewardBtnClick_003Ed__17))]
	private UniTask OnTaskRewardBtnClick(int taskId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnTaskRewardBtnClick_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnTaskRewardBtnClick_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBigRewardBtnClick()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("PinballLimitedRewardView.RequestBigReward", [AsyncStateMachine(typeof(_003C_003COnBigRewardBtnClick_003Eb__18_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnBigRewardBtnClick_003Eb__18_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnBigRewardBtnClick_003Eb__18_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnPreviewBtnClick()
	{
		int num = ActivityData?.GetTitleTipId() ?? 0;
		if (num > 0)
		{
			ItemController.Instance.OpenTitleTipsByItemId(num);
		}
	}

	private void OnBigRewardItemTipsClick()
	{
		int bigRewardFirstItemConfigId = GetBigRewardFirstItemConfigId();
		if (bigRewardFirstItemConfigId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(bigRewardFirstItemConfigId);
		}
	}
}
