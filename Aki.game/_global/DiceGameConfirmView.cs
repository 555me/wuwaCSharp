using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameConfirmView : UiTickViewBase
{
	private class EComponents
	{
		public const int BtnMask = 0;

		public const int PnlContent = 1;

		public const int BtnPopupBack = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCancelAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameConfirmView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameConfirmView diceGameConfirmView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				}
				if (diceGameConfirmView.OpenParam is DiceGameRenameData)
				{
					if (!diceGameConfirmView.Confirmed)
					{
						val = diceGameConfirmView.CloseMeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCancelAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_0085;
					}
				}
				else if (!diceGameConfirmView.Confirmed && diceGameConfirmView.OpenParam is DiceGameConfirmData diceGameConfirmData)
				{
					UniTask val3 = diceGameConfirmView.CloseThenInvokeAsync(diceGameConfirmData.Cancel);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCancelAsync_003Ed__14>(ref val2, ref this);
						return;
					}
					goto IL_010c;
				}
				goto end_IL_000e;
				IL_010c:
				val2.GetResult();
				goto end_IL_000e;
				IL_0085:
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
	private struct _003CCloseThenInvokeAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameConfirmView _003C_003E4__this;

		public Action callback;

		private int _003Cgeneration_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameConfirmView diceGameConfirmView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					diceGameConfirmView.Confirmed = true;
					_003Cgeneration_003E5__2 = DiceGameMatchController.Instance.GetMatchVersion();
					val = diceGameConfirmView.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseThenInvokeAsync_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					diceGameConfirmView.Confirmed = false;
				}
				else if (_003Cgeneration_003E5__2 == DiceGameMatchController.Instance.GetMatchVersion())
				{
					callback?.Invoke();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConfirmAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameConfirmView _003C_003E4__this;

		private DiceGameRenameData _003Crename_003E5__2;

		private DiceGameConfirmPanel _003Ccontent_003E5__3;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameConfirmView diceGameConfirmView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0079;
				}
				Awaiter val;
				if (num == 2)
				{
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026e;
				}
				object openParam = diceGameConfirmView.OpenParam;
				_003Crename_003E5__2 = openParam as DiceGameRenameData;
				if ((object)_003Crename_003E5__2 != null)
				{
					_003Ccontent_003E5__3 = diceGameConfirmView.Content;
					if (!diceGameConfirmView.Confirmed && _003Ccontent_003E5__3 != null && _003Ccontent_003E5__3.CanSubmitRename)
					{
						diceGameConfirmView.Confirmed = true;
						_003Ccontent_003E5__3.SetSubmitting(pending: true);
						goto IL_0079;
					}
				}
				else if (!diceGameConfirmView.Confirmed && diceGameConfirmView.OpenParam is DiceGameConfirmData diceGameConfirmData)
				{
					DiceGameConfirmPanel? content = diceGameConfirmView.Content;
					if (content != null && content.IsNotShowAgainChecked)
					{
						DiceGameModel.Instance.NotShowAgainConfirmIds.Add(diceGameConfirmData.NotShowAgainId);
					}
					UniTask val2 = diceGameConfirmView.CloseThenInvokeAsync(diceGameConfirmData.Confirm);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CConfirmAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_026e;
				}
				goto end_IL_000e;
				IL_026e:
				val.GetResult();
				goto end_IL_000e;
				IL_0079:
				try
				{
					Awaiter<bool> val3;
					Awaiter<ErrorCode> val4;
					if (num != 0)
					{
						if (num == 1)
						{
							val3 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_017e;
						}
						val4 = _003Crename_003E5__2.Confirm(_003Ccontent_003E5__3.InputName).GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003CConfirmAsync_003Ed__13>(ref val4, ref this);
							return;
						}
					}
					else
					{
						val4 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					ErrorCode result = val4.GetResult();
					if (!diceGameConfirmView.IsDestroyOrDestroying && diceGameConfirmView.IsShowOrShowing && diceGameConfirmView.OpenParam == _003Crename_003E5__2)
					{
						if ((int)result == 0)
						{
							val3 = diceGameConfirmView.CloseMeAsync().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CConfirmAsync_003Ed__13>(ref val3, ref this);
								return;
							}
							goto IL_017e;
						}
						_003Ccontent_003E5__3.ShowRenameError(result);
					}
					goto end_IL_0079;
					IL_017e:
					val3.GetResult();
					end_IL_0079:;
				}
				finally
				{
					if (num < 0 && !diceGameConfirmView.IsDestroyOrDestroying && diceGameConfirmView.OpenParam == _003Crename_003E5__2)
					{
						diceGameConfirmView.Confirmed = false;
						_003Ccontent_003E5__3.SetSubmitting(pending: false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crename_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crename_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameConfirmView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameConfirmView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals8.Content = new DiceGameConfirmPanel();
					UniTask val = CS_0024_003C_003E8__locals8.Content.CreateThenShowByResourceIdAsync("UiItem_DicePopupTipS", CS_0024_003C_003E8__locals8.GetItem(1));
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
				if (!CS_0024_003C_003E8__locals8.IsDestroyOrDestroying)
				{
					CS_0024_003C_003E8__locals8.Content.OnConfirm = () =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(CS_0024_003C_003E8__locals8.ConfirmAsync());
					};
					CS_0024_003C_003E8__locals8.Content.OnCancel = CS_0024_003C_003E8__locals8.OnCancelClicked;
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

	private DiceGameConfirmPanel? Content;

	private bool Confirmed;

	public DiceGameConfirmView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnDismissClicked));
		num++;
		span2[num] = (2, new Action(OnDismissClicked));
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

	protected override void OnBeforeShow()
	{
		Confirmed = false;
		if (OpenParam is DiceGameConfirmData data)
		{
			Content?.Refresh(data);
		}
		else if (OpenParam is DiceGameRenameData data2)
		{
			Content?.RefreshRename(data2);
		}
	}

	protected override void OnAfterShow()
	{
		Content?.OnHostShown();
	}

	protected override void OnTick(float delta)
	{
		Content?.OnHostTick(delta);
	}

	protected override void OnBeforeHide()
	{
		Content?.OnHostHidden();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		Content?.OnHostDestroy();
	}

	private void OnCancelClicked()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CancelAsync());
	}

	private void OnDismissClicked()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is DiceGameConfirmData { DismissInvokesCancel: false })
		{
			if (!Confirmed)
			{
				CloseMe();
			}
		}
		else
		{
			UniTaskExtensions.Forget(CancelAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CConfirmAsync_003Ed__13))]
	private UniTask ConfirmAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CConfirmAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConfirmAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCancelAsync_003Ed__14))]
	private UniTask CancelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCancelAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCancelAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseThenInvokeAsync_003Ed__15))]
	private UniTask CloseThenInvokeAsync(Action? callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseThenInvokeAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseThenInvokeAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
