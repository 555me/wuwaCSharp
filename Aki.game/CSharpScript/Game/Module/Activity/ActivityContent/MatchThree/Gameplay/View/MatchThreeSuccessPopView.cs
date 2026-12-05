using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeSuccessPopView : UiViewBase
{
	private enum EComponent
	{
		PnlSuccess,
		PnlScore,
		TxtScore,
		TxtNewRecord,
		BtnExit,
		BtnRetry,
		PnlReward,
		PnlRewardLayout,
		RewardItemTemplate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeSuccessPopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeSuccessPopView matchThreeSuccessPopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				matchThreeSuccessPopView.Parameters = matchThreeSuccessPopView.OpenParam as MatchThreeSuccessPopParams;
				IReadOnlyList<TItem> readOnlyList = matchThreeSuccessPopView.Parameters?.Rewards;
				if (readOnlyList != null && readOnlyList.Count != 0)
				{
					UUIHorizontalLayout horizontalLayout = matchThreeSuccessPopView.GetHorizontalLayout(7);
					UUIItem? item = matchThreeSuccessPopView.GetItem(8);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					AUIBaseActor val2 = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
					if (horizontalLayout != null && val2 != null)
					{
						matchThreeSuccessPopView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)horizontalLayout, matchThreeSuccessPopView.CreateRewardItem, val2);
						UniTask val3 = matchThreeSuccessPopView.RewardLayout.RefreshByDataAsync(readOnlyList);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_012f;
					}
					Log.Instance.Error((ELogModule)346, (ELogAuthor)118, "[OnBeforeStartAsync] 创建通关奖励格失败：奖励布局或模板为空", new ReadOnlySpan<(string, object)>(("RewardCount", (object)readOnlyList.Count)));
				}
				goto end_IL_000e;
				IL_012f:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRetryAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeSuccessPopView _003C_003E4__this;

		private bool _003Csuccess_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeSuccessPopView matchThreeSuccessPopView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Csuccess_003E5__2 = false;
				}
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_008d;
					}
					Func<UniTask<bool>> func = matchThreeSuccessPopView.Parameters?.OnPrepareRetry;
					if (func != null)
					{
						val = func().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRetryAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
					goto end_IL_0019;
					IL_008d:
					bool result = val.GetResult();
					_003Csuccess_003E5__2 = result;
					end_IL_0019:;
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)346, (ELogAuthor)118, "[RetryAsync] 无尽关重新挑战异常", ex, default(ReadOnlySpan<(string, object)>));
				}
				if (!matchThreeSuccessPopView.IsDestroyOrDestroying)
				{
					if (!_003Csuccess_003E5__2)
					{
						matchThreeSuccessPopView.ClickInProgress = false;
					}
					else
					{
						matchThreeSuccessPopView.PendingRetryCallback = matchThreeSuccessPopView.Parameters?.OnRetryAfterClose;
						matchThreeSuccessPopView.CloseMe(matchThreeSuccessPopView.OnRetryCloseFinished);
					}
				}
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

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private MatchThreeSuccessPopParams? Parameters;

	private Action? PendingExitCallback;

	private Action? PendingRetryCallback;

	private bool ClickInProgress;

	public MatchThreeSuccessPopView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickExit));
		num++;
		span2[num] = (5, new Action(OnClickRetry));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Parameters?.IsEndless ?? false;
		bool uIActive = RewardLayout != null && RewardLayout.GetDisplayGridNum() > 0;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		UUIButtonComponent? button2 = GetButton(5);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag && (Parameters?.IsNewRecord ?? false));
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), EMatchThreeTextId.FinalScore.ToEnumString(), new _003C_003Ez__ReadOnlySingleElementList<object>(Parameters?.Score ?? 0));
	}

	protected override void OnBeforeDestroy()
	{
		RewardLayout = null;
		Parameters = null;
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickExit()
	{
		if (!ClickInProgress)
		{
			ClickInProgress = true;
			PendingExitCallback = Parameters?.OnExit;
			CloseMe(OnExitCloseFinished);
		}
	}

	private void OnExitCloseFinished(bool success)
	{
		if (!success)
		{
			ClickInProgress = false;
			return;
		}
		Action? pendingExitCallback = PendingExitCallback;
		PendingExitCallback = null;
		pendingExitCallback?.Invoke();
	}

	private void OnClickRetry()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!ClickInProgress && Parameters?.OnPrepareRetry != null)
		{
			ClickInProgress = true;
			UniTaskExtensions.Forget(RetryAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CRetryAsync_003Ed__15))]
	private UniTask RetryAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRetryAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRetryAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRetryCloseFinished(bool success)
	{
		if (!success)
		{
			PendingRetryCallback = null;
			ClickInProgress = false;
		}
		else
		{
			Action? pendingRetryCallback = PendingRetryCallback;
			PendingRetryCallback = null;
			pendingRetryCallback?.Invoke();
		}
	}
}
