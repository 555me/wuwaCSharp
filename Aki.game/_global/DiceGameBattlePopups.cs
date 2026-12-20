using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal static class DiceGameBattlePopups
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public EUiViewName name;

		public int? viewId;

		public bool didClose;

		public UniTaskCompletionSource closed;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPresentationAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName name;

		public CancellationToken token;

		public object data;

		private _003C_003Ec__DisplayClass1_0 _003C_003E8__1;

		public int? holdMs;

		private UiManager _003Cui_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private bool _003C_003E7__wrap4;

		private int _003Cid_003E5__6;

		private CancellationTokenSource _003Chold_003E5__7;

		private Awaiter<int?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<int> _003C_003Eu__3;

		private Awaiter<bool> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0497: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected Obj, but got Unknown
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0455: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0471: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result4 = default;
			try
			{
				Awaiter<bool> val;
				if ((uint)num > 3u)
				{
					if (num == 4)
					{
						val = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04a6;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass1_0();
					_003C_003E8__1.name = name;
					token.ThrowIfCancellationRequested();
					_003Cui_003E5__2 = UiManager.Instance;
					_003C_003E8__1.closed = new UniTaskCompletionSource();
					_003C_003E8__1.viewId = null;
					_003C_003E8__1.didClose = false;
					EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnClosed);
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap3 = 0;
				}
				try
				{
					Awaiter<int?> val3;
					Awaiter val2;
					int valueOrDefault = default;
					int? result;
					switch (num)
					{
					default:
						val3 = _003Cui_003E5__2.OpenViewAsync(_003C_003E8__1.name, data).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPlayPresentationAsync_003Ed__1>(ref val3, ref this);
							return;
						}
						goto IL_0132;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0132;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0228;
					case 2:
					case 3:
						{
							try
							{
								Awaiter<int> val5;
								if (num != 2)
								{
									if (num == 3)
									{
										val = _003C_003Eu__4;
										_003C_003Eu__4 = default;
										num = (_003C_003E1__state = -1);
										goto IL_0397;
									}
									val5 = UniTask.WhenAny(new UniTask[2]
									{
										DiceGameMatchModel.Instance.WaitPresentationAsync(valueOrDefault, _003Chold_003E5__7.Token),
										_003C_003E8__1.closed.Task
									}).GetAwaiter();
									if (!val5.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__3 = val5;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayPresentationAsync_003Ed__1>(ref val5, ref this);
										return;
									}
								}
								else
								{
									val5 = _003C_003Eu__3;
									_003C_003Eu__3 = default;
									num = (_003C_003E1__state = -1);
								}
								int result2 = val5.GetResult();
								_003Chold_003E5__7.Cancel();
								token.ThrowIfCancellationRequested();
								if ((result2 != 0) | _003C_003E8__1.didClose)
								{
									_003C_003E7__wrap4 = false;
									break;
								}
								val = _003Cui_003E5__2.CloseViewByIdAsync(_003Cid_003E5__6).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__4 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayPresentationAsync_003Ed__1>(ref val, ref this);
									return;
								}
								goto IL_0397;
								IL_0397:
								bool result3 = val.GetResult();
								token.ThrowIfCancellationRequested();
								_003C_003E7__wrap4 = result3;
							}
							finally
							{
								if (num < 0 && _003Chold_003E5__7 != null)
								{
									((IDisposable)_003Chold_003E5__7).Dispose();
								}
							}
							break;
						}
						IL_0228:
						val2.GetResult();
						token.ThrowIfCancellationRequested();
						_003C_003E7__wrap4 = true;
						break;
						IL_0132:
						result = val3.GetResult();
						_003C_003E8__1.viewId = result;
						token.ThrowIfCancellationRequested();
						if (_003C_003E8__1.viewId.HasValue)
						{
							_003Cid_003E5__6 = _003C_003E8__1.viewId.GetValueOrDefault();
							if (_003Cui_003E5__2.GetView(_003Cid_003E5__6) != null)
							{
								if (holdMs.HasValue)
								{
									valueOrDefault = holdMs.GetValueOrDefault();
									_003Chold_003E5__7 = CancellationTokenSource.CreateLinkedTokenSource(token);
									goto case 2;
								}
								UniTask val4 = UniTaskExtensions.AttachExternalCancellation(_003C_003E8__1.closed.Task, token);
								val2 = val4.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPresentationAsync_003Ed__1>(ref val2, ref this);
									return;
								}
								goto IL_0228;
							}
						}
						_003C_003E7__wrap4 = false;
						break;
					}
					_003C_003E7__wrap3 = 1;
				}
				catch (object obj)
				{
					_003C_003E7__wrap2 = obj;
				}
				EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnClosed));
				if (!_003C_003E8__1.didClose && _003C_003E8__1.viewId.HasValue)
				{
					int valueOrDefault2 = _003C_003E8__1.viewId.GetValueOrDefault();
					if (_003Cui_003E5__2.GetView(valueOrDefault2) != null)
					{
						val = _003Cui_003E5__2.CloseViewByIdAsync(valueOrDefault2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__4 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayPresentationAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_04a6;
					}
				}
				goto IL_04ae;
				IL_04a6:
				val.GetResult();
				goto IL_04ae;
				IL_04ae:
				object obj2 = _003C_003E7__wrap2;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				int num2 = _003C_003E7__wrap3;
				if (num2 == 1)
				{
					result4 = _003C_003E7__wrap4;
				}
				else
				{
					_003C_003E7__wrap2 = null;
					_003C_003E8__1 = null;
					_003Cui_003E5__2 = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cui_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cui_003E5__2 = null;
			_003C_003Et__builder.SetResult(result4);
			void OnClosed(EUiViewName closedName, int closedId)
			{
				if (closedName == ((_003C_003Ec__DisplayClass1_0)(object)this).name && closedId == ((_003C_003Ec__DisplayClass1_0)(object)this).viewId)
				{
					((_003C_003Ec__DisplayClass1_0)(object)this).didClose = true;
					((_003C_003Ec__DisplayClass1_0)(object)this).closed.TrySetResult();
				}
			}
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

	internal static void ShowWeather(int weatherId)
	{
		Toggle(EUiViewName.DiceGameWeatherView, weatherId);
	}

	[AsyncStateMachine(typeof(_003CPlayPresentationAsync_003Ed__1))]
	internal static UniTask<bool> PlayPresentationAsync(EUiViewName name, object data, CancellationToken token, int? holdMs = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPresentationAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.name = name;
		obj.data = data;
		obj.token = token;
		obj.holdMs = holdMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPresentationAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal static void ClosePresentationViews()
	{
		CloseIfOpen(EUiViewName.DiceGameRoundView);
		CloseIfOpen(EUiViewName.DiceGameWeatherView);
		CloseIfOpen(EUiViewName.DiceGameRollResultView);
	}

	private static void CloseIfOpen(EUiViewName name)
	{
		UiManager instance = UiManager.Instance;
		if (instance.IsViewOpen(name))
		{
			instance.CloseView(name);
		}
	}

	internal static void ShowRules()
	{
		Toggle(EUiViewName.DiceGameRulesView, null);
	}

	internal static void ShowEmotes()
	{
		Toggle(EUiViewName.DiceGameEmoteView, null);
	}

	internal static void RefreshWeatherPopup(DiceGameWeatherDataComponent? data = null)
	{
		UiManager instance = UiManager.Instance;
		if (instance.IsViewShow(EUiViewName.DiceGameWeatherView))
		{
			DiceGameWeatherView diceGameWeatherView = instance.GetViewByName(EUiViewName.DiceGameWeatherView) as DiceGameWeatherView;
			if (data == null)
			{
				diceGameWeatherView?.RefreshRuntime();
			}
			else
			{
				diceGameWeatherView?.RefreshCounter(data);
			}
		}
	}

	internal static void RefreshRulesPopup()
	{
		UiManager instance = UiManager.Instance;
		if (instance.IsViewShow(EUiViewName.DiceGameRulesView))
		{
			(instance.GetViewByName(EUiViewName.DiceGameRulesView) as DiceGameRulesView)?.RefreshRuntime();
		}
	}

	internal static void RefreshEntityPopup()
	{
		UiManager instance = UiManager.Instance;
		if (instance.IsViewShow(EUiViewName.DiceGameBattleTipsView))
		{
			(instance.GetViewByName(EUiViewName.DiceGameBattleTipsView) as DiceGameBattleTipsView)?.RefreshRuntime();
		}
	}

	private static void Toggle(EUiViewName view, object? data)
	{
		if (UiManager.Instance.IsViewOpen(view))
		{
			UiManager.Instance.CloseView(view);
		}
		else
		{
			UiManager.Instance.OpenView(view, data);
		}
	}
}
