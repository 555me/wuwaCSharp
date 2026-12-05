using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PayShopNewPlayerView : DiscountShopView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopNewPlayerView _003C_003E4__this;

		private bool _003CgiftResult_003E5__2;

		private bool _003CitemResult_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopNewPlayerView payShopNewPlayerView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				bool result;
				UniTask val3;
				switch (num)
				{
				default:
					val = PayGiftController.Instance.SendPayGiftInfoRequestAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplement_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0080;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016d;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01cd;
					}
					IL_016d:
					val2.GetResult();
					val = PayItemController.Instance.QueryPayItemInfoAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplement_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01cd;
					IL_0080:
					result = val.GetResult();
					_003CgiftResult_003E5__2 = result;
					val = PayItemController.Instance.SendPayItemInfoRequestAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplement_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00eb;
					IL_01cd:
					val.GetResult();
					break;
					IL_00eb:
					result = val.GetResult();
					_003CitemResult_003E5__3 = result;
					if (!PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
					{
						break;
					}
					val3 = PayGiftController.Instance.QueryPayGiftInfoAsync();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_016d;
				}
				payShopNewPlayerView.OnShowRequestInfo = _003CgiftResult_003E5__2 & _003CitemResult_003E5__3;
				payShopNewPlayerView.OnRefreshPayGiftList();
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

	private bool OnShowRequestInfo;

	private TabViewComponent<int>? SubViewComponent;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((7, typeof(UUIItem)));
	}

	protected override void AddEventListener()
	{
		base.AddEventListener();
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void RemoveEventListener()
	{
		base.RemoveEventListener();
		EventSystem.Instance.Remove<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override UUIItem GetScrollItem()
	{
		return GetItem(6);
	}

	protected override GridProxyAbstract<IPayShopUnionData> InitItem()
	{
		return new PayShopBigItem();
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		TryRefreshTabs();
		RefreshLoopScroll(CurrentSelectTabId);
	}

	private void OnRefreshPayGiftList()
	{
		if (!OnShowRequestInfo)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RefreshChargeView);
			Action value = () =>
			{
				RefreshLoopScroll(CurrentSelectTabId);
			};
			confirmBoxDataNew.FunctionMap.Add(1, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			RefreshLoopScroll(CurrentSelectTabId);
		}
		OnShowRequestInfo = false;
	}

	protected override void OnStart()
	{
		base.OnStart();
		SubViewComponent = new TabViewComponent<int>(GetItem(7));
		GetItem(7).SetUIActive(false);
		Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:NewPlayer 界面Start", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	protected override void RefreshLoopScroll(int tabId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDestroyOrDestroying)
		{
			if (tabId == 1)
			{
				((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(false);
				GetItem(8).SetUIActive(false);
				GetItem(7).SetUIActive(true);
				int selectedIndex = TabGroup.GetSelectedIndex();
				SubViewComponent?.ToggleCallBack(selectedIndex, EUiTabViewName.NewPlayerWeekCardView, TabGroup.GetTabItemByIndex(selectedIndex));
				Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShopNewPlayerView Reload(WeekCardView)", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				GetItem(7).SetUIActive(false);
				SubViewComponent?.SetCurrentTabViewState(bShow: false);
				base.RefreshLoopScroll(tabId);
				Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShopNewPlayerView Reload", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__11))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		GetItem(4).SetUIActive(true);
		TabGroup.SetActive(visibility: true);
	}

	protected override void OnBeforeDestroy()
	{
		if (SubViewComponent != null)
		{
			SubViewComponent.DestroyTabViewComponent();
			SubViewComponent = null;
		}
		base.OnBeforeDestroy();
	}
}
