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

public class RewardMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int ContentItem = 1;

		public const int ShopButtonItem = 2;

		public const int TargetButtonItem = 3;

		public const int GrandItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaption_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardMainView rewardMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rewardMainView.Caption = new PopupCaptionItem(rewardMainView.GetItem(0));
					int tokenItemId = BusinessConfig.Instance.GetTokenItemId();
					UniTask val = rewardMainView.Caption.SetCurrencyItemList(new int[1] { tokenItemId });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__16>(ref val2, ref this);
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
				rewardMainView.Caption.SetCloseCallBack(rewardMainView.OnClose);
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
	private struct _003CInitGrandItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardMainView rewardMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rewardMainView.GrandItem = new RewardGrandItem();
					UniTask val = rewardMainView.GrandItem.CreateByActorAsync(((UActorComponent)rewardMainView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGrandItem_003Ed__17>(ref val2, ref this);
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
				rewardMainView.RefreshGrandItem();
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
	private struct _003CInitTabComponent_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardMainView rewardMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RewardMainTabItem rewardMainTabItem = new RewardMainTabItem();
					rewardMainView.TabItemList.Add(rewardMainTabItem);
					rewardMainTabItem.TabIndex = 0;
					rewardMainTabItem.SetSelectedCallBack(rewardMainView.ToggleCallBack);
					RewardMainTabItem rewardMainTabItem2 = new RewardMainTabItem();
					rewardMainView.TabItemList.Add(rewardMainTabItem2);
					rewardMainTabItem2.TabIndex = 1;
					rewardMainTabItem2.SetSelectedCallBack(rewardMainView.ToggleCallBack);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						rewardMainTabItem.CreateThenShowByActorAsync(((UActorComponent)rewardMainView.GetItem(3)).GetOwner()),
						rewardMainTabItem2.CreateThenShowByActorAsync(((UActorComponent)rewardMainView.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabComponent_003Ed__20>(ref val2, ref this);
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
				rewardMainView.RefreshTabItem();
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardMainView rewardMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rewardMainView.CanAccomplishTask = !(rewardMainView.OpenParam is bool flag) || flag;
					rewardMainView.InsControl.RegisterMainView(rewardMainView);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						UniTask<bool>.op_Implicit(PayShopController.Instance.SendRequestPayShopInfo()),
						rewardMainView.InsControl.InitMainView()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				rewardMainView.InsControl.RefreshTabList();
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

	private readonly RewardInstanceController InsControl = new RewardInstanceController();

	protected PopupCaptionItem Caption;

	protected RewardGrandItem GrandItem;

	protected List<RewardMainTabItem> TabItemList = new List<RewardMainTabItem>();

	protected TabViewComponent<UiDynamicTab> TabViewComponent;

	private bool CanAccomplishTask = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		ActivityMoonChasingController.Instance.CheckIsActivityClose();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TakenRewardTargetData, (Delegate)new Action<int>(TakenRewardTargetData));
		EventSystem.Instance.Add(EEventName.MoonChasingRefreshRewardRedDot, (Action)OnMoonChasingRefreshRewardRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TakenRewardTargetData, (Delegate)new Action<int>(TakenRewardTargetData));
		EventSystem.Instance.Remove(EEventName.MoonChasingRefreshRewardRedDot, (Action)OnMoonChasingRefreshRewardRedDot);
	}

	private void TakenRewardTargetData(int id)
	{
		TaskData specialTaskData = MoonChasingRewardModel.Instance.GetSpecialTaskData();
		if (id == specialTaskData.TaskId)
		{
			RefreshGrandItem();
		}
		else
		{
			RefreshTabItem();
		}
	}

	private void OnMoonChasingRefreshRewardRedDot()
	{
		RefreshTabItem();
	}

	private void OnClose()
	{
		CloseMe();
	}

	private void ToggleCallBack(int index)
	{
		InsControl.TabItemToggleClick(index);
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__16))]
	public UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitGrandItem_003Ed__17))]
	public UniTask InitGrandItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGrandItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGrandItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshGrandItem()
	{
		GrandItem.SetActive(visibility: false);
		TaskData specialTaskData = MoonChasingRewardModel.Instance.GetSpecialTaskData();
		GrandItem.Refresh(specialTaskData);
		GrandItem.SetActive(visibility: true);
	}

	private void RefreshTabItem()
	{
		bool allTaskDataRedDotState = MoonChasingRewardModel.Instance.GetAllTaskDataRedDotState(withSpecialReward: false);
		TabItemList[0].SetRedDotVisible(allTaskDataRedDotState);
		bool shopRedDotState = MoonChasingRewardModel.Instance.GetShopRedDotState();
		TabItemList[1].SetRedDotVisible(shopRedDotState);
	}

	[AsyncStateMachine(typeof(_003CInitTabComponent_003Ed__20))]
	public UniTask InitTabComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabComponent_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabComponent_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitTabViewComponent()
	{
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
	}

	public void SetTabState(int index, bool state, bool bFireEvent)
	{
		TabItemList[index].SetToggleState((EToggleState)(state ? 1 : 0), bFireEvent);
	}

	public void SwitchTabView(UiDynamicTab data, int index)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		TabViewComponent.ToggleCallBack(data, viewName, TabItemList[index], CanAccomplishTask);
		UUIItem rootItem = TabItemList[0].GetRootItem();
		UUIItem rootItem2 = TabItemList[1].GetRootItem();
		int hierarchyIndex = rootItem.GetHierarchyIndex();
		int hierarchyIndex2 = rootItem2.GetHierarchyIndex();
		if ((hierarchyIndex <= hierarchyIndex2 || index != 0) && (hierarchyIndex >= hierarchyIndex2 || index != 1))
		{
			rootItem.SetHierarchyIndex(hierarchyIndex2);
			rootItem2.SetHierarchyIndex(hierarchyIndex);
		}
	}
}
