using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffSubView : ActivitySubViewBase
{
	private static class EComponents
	{
		public const int CommonActionInfo = 0;

		public const int BtnShop = 1;

		public const int TxtNum = 2;

		public const int BtnShopRedDot = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SheriffSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SheriffSubView sheriffSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					sheriffSubView.CommonInfoPanel.SetData(sheriffSubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[1] { sheriffSubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)sheriffSubView.GetItem(0)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private readonly ActivitySubViewGeneralInfo CommonInfoPanel = new ActivitySubViewGeneralInfo();

	private SheriffActivityData? SheriffActivityDataInternal => ActivityBaseData as SheriffActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnShopClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshShopBtn();
		RefreshActivityInfo();
		RefreshCommonInfoRedDot();
	}

	protected override void OnRefreshView()
	{
		RefreshShopBtn();
		RefreshActivityInfo();
		RefreshCommonInfoRedDot();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add(EEventName.OnSheriffShopRedDotRefresh, (Action)RefreshShopBtn);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove(EEventName.OnSheriffShopRedDotRefresh, (Action)RefreshShopBtn);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshActivityRedDot);
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		RefreshShopBtn();
	}

	private void OnRefreshActivityRedDot(int uid)
	{
		if (uid == ActivityBaseData?.Id)
		{
			RefreshCommonInfoRedDot();
		}
	}

	private void RefreshCommonInfoRedDot()
	{
		CommonInfoPanel.SetFunctionRedDotVisible(ActivityBaseData is SheriffActivityData sheriffActivityData && sheriffActivityData.IsUnlockRedDotActive());
	}

	private void RefreshShopBtn()
	{
		var (num, num2, _) = SheriffModel.Instance.GetShopGoodsPriceInfo();
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "Sheriff_Shop_2", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
		GetItem(3).SetUIActive(SheriffModel.Instance.CheckShopRedDot());
	}

	private void RefreshActivityInfo()
	{
		CommonInfoPanel.SetClickFunc(OnConfirmBtnClick);
		CommonInfoPanel.SetBtnText("Activity_110600001_Go");
	}

	private void OnBtnShopClick()
	{
		SheriffModel.Instance.ClearShopRedDot();
		UiManager.Instance.OpenView(EUiViewName.SheriffShopView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
			}
		});
	}

	private void OnConfirmBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			SheriffController.Instance.OpenSheriffMap();
		});
	}
}
