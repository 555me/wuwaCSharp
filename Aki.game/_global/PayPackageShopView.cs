using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PayPackageShopView : DiscountShopView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayPackageShopView _003C_003E4__this;

		private (bool, bool) _003Cresult_003E5__2;

		private Awaiter<(bool, bool)> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayPackageShopView payPackageShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<(bool, bool)> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012a;
					}
					val2 = UniTask.WhenAll<bool, bool>(PayGiftController.Instance.SendPayGiftInfoRequestAsync(), PayItemController.Instance.SendPayItemInfoRequestAsync()).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003COnBeforeShowAsyncImplement_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(bool, bool) result = val2.GetResult();
				_003Cresult_003E5__2 = result;
				if (PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
				{
					UniTask val3 = UniTask.WhenAll(new UniTask[2]
					{
						PayGiftController.Instance.QueryPayGiftInfoAsync(),
						UniTask<bool>.op_Implicit(PayItemController.Instance.QueryPayItemInfoAsync())
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_012a;
				}
				goto IL_0131;
				IL_012a:
				val.GetResult();
				goto IL_0131;
				IL_0131:
				payPackageShopView.OnShowRequestInfo = _003Cresult_003E5__2.Item1 && _003Cresult_003E5__2.Item2;
				payPackageShopView.OnRefreshPayGiftList();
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

	protected override void AddEventListener()
	{
		base.AddEventListener();
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void RemoveEventListener()
	{
		base.RemoveEventListener();
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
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

	protected override void RefreshLoopScroll(int tabId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDestroyOrDestroying)
		{
			PayShopGoodsList = new List<IPayShopUnionData>(PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.GiftBag, tabId));
			LoopScrollView.ReloadProxyData(GetProxyData, PayShopGoodsList.Count, cacheData: false);
			((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(PayShopGoodsList.Count > 0);
			GetItem(8).SetUIActive(PayShopGoodsList.Count <= 0);
			CheckIfNeedShowPlayStationStoreIcon();
			Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayPackageShopView Reload", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void UpdateTabs(int selectIndex, bool bScrollTo = false)
	{
		List<int> tabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ViewName", GetViewName());
		buffer[1] = ("Data", tabIdList);
		instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:TabView 页签数据", (ReadOnlySpan<(string, object)>)buffer);
		int length = (CurTabNum = tabIdList.Count);
		TabGroup.ResetLastSelectTab();
		Action callBack = () =>
		{
			foreach (KeyValuePair<int, PayShopSwitchItem> item in TabGroup.GetTabItemMap())
			{
				int key = item.Key;
				PayShopSwitchItem value = item.Value;
				value.UpdateView((PayShopDefine.EPayShopTabType)CurrentShopId, tabIdList[key]);
				value.BindRedDot(ERedDotName.PayShopTab, tabIdList[key]);
			}
			TabGroup.SelectToggleByIndex(selectIndex, bIgnored: true);
			if (bScrollTo)
			{
				LateScrollToTab(selectIndex);
			}
		};
		TabGroup.RefreshTabItemByLength(length, callBack);
		Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:TabView 选择页签", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__9))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		GetItem(4).SetUIActive(true);
		TabGroup.SetActive(visibility: true);
	}
}
