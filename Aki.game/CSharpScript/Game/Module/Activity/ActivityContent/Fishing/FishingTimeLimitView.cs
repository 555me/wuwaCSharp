using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTimeLimitView(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int ContentItem = 1;

		public const int ToggleReward = 2;

		public const int ToggleShop = 3;

		public const int TxtTime = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaption_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingTimeLimitView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingTimeLimitView CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals6.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals6.GetItem(0));
					UniTask val = CS_0024_003C_003E8__locals6.CaptionItem.SetCurrencyItemList(new int[1] { CS_0024_003C_003E8__locals6.ActivityDataBase.MilestoneRewardItemId });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__12>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals6.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals6.CloseMe();
				});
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
	private struct _003CInitTabComponent_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingTimeLimitView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingTimeLimitView fishingTimeLimitView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FishingRewardMainTabItem fishingRewardMainTabItem = new FishingRewardMainTabItem();
					FishingRewardMainTabItem[] tabItemList = fishingTimeLimitView.TabItemList;
					int num2 = 0;
					FishingRewardMainTabItem[] array = new FishingRewardMainTabItem[1 + tabItemList.Length];
					ReadOnlySpan<FishingRewardMainTabItem> readOnlySpan = new ReadOnlySpan<FishingRewardMainTabItem>(tabItemList);
					readOnlySpan.CopyTo(new Span<FishingRewardMainTabItem>(array).Slice(num2, readOnlySpan.Length));
					num2 += readOnlySpan.Length;
					array[num2] = fishingRewardMainTabItem;
					fishingTimeLimitView.TabItemList = array;
					fishingRewardMainTabItem.TabIndex = 0;
					fishingRewardMainTabItem.SetSelectedCallBack(fishingTimeLimitView.ToggleCallBack);
					FishingRewardMainTabItem fishingRewardMainTabItem2 = new FishingRewardMainTabItem();
					array = fishingTimeLimitView.TabItemList;
					num2 = 0;
					tabItemList = new FishingRewardMainTabItem[1 + array.Length];
					readOnlySpan = new ReadOnlySpan<FishingRewardMainTabItem>(array);
					readOnlySpan.CopyTo(new Span<FishingRewardMainTabItem>(tabItemList).Slice(num2, readOnlySpan.Length));
					num2 += readOnlySpan.Length;
					tabItemList[num2] = fishingRewardMainTabItem2;
					fishingTimeLimitView.TabItemList = tabItemList;
					fishingRewardMainTabItem2.TabIndex = 1;
					fishingRewardMainTabItem2.SetSelectedCallBack(fishingTimeLimitView.ToggleCallBack);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						fishingRewardMainTabItem.CreateThenShowByActorAsync(((UActorComponent)fishingTimeLimitView.GetItem(2)).GetOwner()),
						fishingRewardMainTabItem2.CreateThenShowByActorAsync(((UActorComponent)fishingTimeLimitView.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabComponent_003Ed__13>(ref val2, ref this);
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
				fishingTimeLimitView.RefreshTabItem();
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingTimeLimitView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingTimeLimitView fishingTimeLimitView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				fishingTimeLimitView.ActivityDataBase = ActivityFishingController.GetCurrentActivityData();
				if (fishingTimeLimitView.ActivityDataBase != null)
				{
					List<UniTask> list = new List<UniTask>
					{
						fishingTimeLimitView.InitCaption(),
						fishingTimeLimitView.InitTabComponent(),
						UniTask<bool>.op_Implicit(PayShopController.Instance.SendRequestPayShopInfo())
					};
					fishingTimeLimitView.InitTabViewComponent();
					fishingTimeLimitView.InitTabList();
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00bf:
				val.GetResult();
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

	protected PopupCaptionItem CaptionItem;

	protected FishingRewardMainTabItem[] TabItemList = Array.Empty<FishingRewardMainTabItem>();

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected ActivityFishingData ActivityDataBase;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private bool LimitTimeRewardOn = true;

	private string RemainTimeText = "";

	private int CurrentTabIndex;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__12))]
	private UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTabComponent_003Ed__13))]
	private UniTask InitTabComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabComponent_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabComponent_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTabViewComponent()
	{
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
	}

	protected override void OnStart()
	{
		RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		RefreshTime();
	}

	protected override void OnBeforeShow()
	{
		RefreshTabItem();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FishingTimeLimitRewardListRefresh, (Action)RefreshTabItem);
		EventSystem.Instance.Add(EEventName.FishingTimeLimitRewardProgressRefresh, (Action)RefreshTabItem);
		EventSystem.Instance.Add(EEventName.FishingTimeLimitShopRefresh, (Action)RefreshTabItem);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FishingTimeLimitRewardListRefresh, (Action)RefreshTabItem);
		EventSystem.Instance.Remove(EEventName.FishingTimeLimitRewardProgressRefresh, (Action)RefreshTabItem);
		EventSystem.Instance.Remove(EEventName.FishingTimeLimitShopRefresh, (Action)RefreshTabItem);
	}

	private void InitTabList()
	{
		TabDataList = ActivityDataBase.GetRewardTabList();
		SetTabState(0, state: true, bFireEvent: true);
	}

	private void RefreshTabItem()
	{
		bool timeLimitRewardRedDotState = ActivityDataBase.GetTimeLimitRewardRedDotState();
		bool limitTimeShopRedDotState = ActivityDataBase.GetLimitTimeShopRedDotState();
		TabItemList[0].SetRedDotVisible(timeLimitRewardRedDotState);
		TabItemList[1].SetRedDotVisible(limitTimeShopRedDotState);
	}

	private void SetTabState(int index, bool state, bool bFireEvent)
	{
		TabItemList[index].SetToggleState((EToggleState)(state ? 1 : 0), bFireEvent);
	}

	private void ToggleCallBack(int index)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (index != CurrentTabIndex)
		{
			SetTabState(CurrentTabIndex, state: false, bFireEvent: true);
		}
		CurrentTabIndex = index;
		UiDynamicTab data = TabDataList[index];
		SwitchTabView(data, index);
	}

	private void SwitchTabView(UiDynamicTab data, int index)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		TabViewComponent.ToggleCallBack(data, viewName, TabItemList[index], ActivityDataBase);
		string icon = data.Icon;
		if (icon != null)
		{
			CaptionItem.SetTitleIcon(icon);
		}
		string tabName = data.TabName;
		if (tabName != null)
		{
			CaptionItem.SetTitleByTextIdAndArgNew(tabName);
		}
	}

	protected override void OnTick(float delta)
	{
		if (LimitTimeRewardOn)
		{
			RefreshTime();
		}
	}

	private void RefreshTime()
	{
		long limitTimeEndTime = ActivityDataBase.GetLimitTimeEndTime();
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((double)limitTimeEndTime - serverTime < 0.0)
		{
			LimitTimeRewardOn = false;
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
		else
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(limitTimeEndTime, RemainTimeText);
			GetText(4).SetText(remainTimeText, true);
		}
	}
}
