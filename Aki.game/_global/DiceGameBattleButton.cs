using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameBattleButton : UiPanelBase
{
	private enum EComponents
	{
		ActionButton,
		ActionText,
		BonusAddRoot,
		BonusAddText,
		BonusReduceRoot,
		BonusReduceText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCompleteBonusAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleButton _003C_003E4__this;

		public string oldAdd;

		public string oldReduce;

		public int serial;

		public UniTaskCompletionSource source;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleButton diceGameBattleButton = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameBattleButton.PlayBonusAsync(oldAdd, oldReduce, serial);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteBonusAsync_003Ed__44>(ref val2, ref this);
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
					source.TrySetResult();
				}
				catch (OperationCanceledException)
				{
					source.TrySetCanceled(default(CancellationToken));
				}
				catch (Exception ex2)
				{
					source.TrySetException(ex2);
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
	private struct _003CPlayBonusAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public string oldAdd;

		public DiceGameBattleButton _003C_003E4__this;

		public int serial;

		public string oldReduce;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleButton diceGameBattleButton = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					float valueOrDefault = playRate.GetValueOrDefault();
					if (!playRate.HasValue)
					{
						valueOrDefault = DiceGameMatchModel.Instance.PlaybackSpeed;
						playRate = valueOrDefault;
					}
					if (!string.IsNullOrEmpty(oldAdd) && string.IsNullOrEmpty(diceGameBattleButton.BonusAddValue))
					{
						val2 = diceGameBattleButton.AnimPlayer.PlaySequenceAsync("AddHide", new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBonusAsync_003Ed__47>(ref val, ref this);
							return;
						}
						goto IL_00e1;
					}
					goto IL_00e8;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c7;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0276;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ce:
					if (!diceGameBattleButton.BonusDestroyed && serial == diceGameBattleButton.BonusSerial)
					{
						if (!string.IsNullOrEmpty(oldReduce) && string.IsNullOrEmpty(diceGameBattleButton.BonusReduceValue))
						{
							val2 = diceGameBattleButton.AnimPlayer.PlaySequenceAsync("ReduceHide", new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBonusAsync_003Ed__47>(ref val, ref this);
								return;
							}
							goto IL_0276;
						}
						goto IL_027d;
					}
					goto end_IL_000e;
					IL_00e8:
					if (!diceGameBattleButton.BonusDestroyed && serial == diceGameBattleButton.BonusSerial)
					{
						UUIItem? bonusAdd = diceGameBattleButton.BonusAdd;
						if (bonusAdd != null)
						{
							bonusAdd.SetUIActive(!string.IsNullOrEmpty(diceGameBattleButton.BonusAddValue));
						}
						diceGameBattleButton.SetBonusText(diceGameBattleButton.GetText(3), diceGameBattleButton.BonusAddValue, "+");
						if (string.IsNullOrEmpty(oldAdd) && !string.IsNullOrEmpty(diceGameBattleButton.BonusAddValue))
						{
							val2 = diceGameBattleButton.AnimPlayer.PlaySequenceAsync("AddShow", new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBonusAsync_003Ed__47>(ref val, ref this);
								return;
							}
							goto IL_01c7;
						}
						goto IL_01ce;
					}
					goto end_IL_000e;
					IL_027d:
					if (!diceGameBattleButton.BonusDestroyed && serial == diceGameBattleButton.BonusSerial)
					{
						UUIItem? bonusReduce = diceGameBattleButton.BonusReduce;
						if (bonusReduce != null)
						{
							bonusReduce.SetUIActive(!string.IsNullOrEmpty(diceGameBattleButton.BonusReduceValue));
						}
						diceGameBattleButton.SetBonusText(diceGameBattleButton.GetText(5), diceGameBattleButton.BonusReduceValue, "-");
						if (string.IsNullOrEmpty(oldReduce) && !string.IsNullOrEmpty(diceGameBattleButton.BonusReduceValue))
						{
							val2 = diceGameBattleButton.AnimPlayer.PlaySequenceAsync("ReduceShow", new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBonusAsync_003Ed__47>(ref val, ref this);
								return;
							}
							break;
						}
					}
					goto end_IL_000e;
					IL_01c7:
					val.GetResult();
					goto IL_01ce;
					IL_0276:
					val.GetResult();
					goto IL_027d;
					IL_00e1:
					val.GetResult();
					goto IL_00e8;
				}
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
	private struct _003CPlayBonusLegacyAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UniTask playback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter val;
					if (num != 0)
					{
						val = playback.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBonusLegacyAsync_003Ed__46>(ref val, ref this);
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
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] stop bonus animation degraded Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CSetBonusAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGameBattleButton _003C_003E4__this;

		public string add;

		public string reduce;

		private int _003Cserial_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleButton diceGameBattleButton = _003C_003E4__this;
			try
			{
				UniTask val = default;
				if (num != 0)
				{
					ct.ThrowIfCancellationRequested();
					if (diceGameBattleButton.BonusDestroyed)
					{
						throw new OperationCanceledException();
					}
					if (add == diceGameBattleButton.BonusAddValue && reduce == diceGameBattleButton.BonusReduceValue)
					{
						UniTaskCompletionSource? bonusCompletion = diceGameBattleButton.BonusCompletion;
						val = ((bonusCompletion != null) ? bonusCompletion.Task : UniTask.CompletedTask);
					}
					else
					{
						string bonusAddValue = diceGameBattleButton.BonusAddValue;
						string bonusReduceValue = diceGameBattleButton.BonusReduceValue;
						diceGameBattleButton.BonusAddValue = add;
						diceGameBattleButton.BonusReduceValue = reduce;
						val = diceGameBattleButton.StartBonus(bonusAddValue, bonusReduceValue);
					}
					_003Cserial_003E5__2 = diceGameBattleButton.BonusSerial;
				}
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = UniTaskExtensions.AttachExternalCancellation(val, ct);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBonusAsync_003Ed__42>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				catch (OperationCanceledException)
				{
					if (_003Cserial_003E5__2 == diceGameBattleButton.BonusSerial)
					{
						diceGameBattleButton.ClearBonus();
					}
					throw;
				}
				ct.ThrowIfCancellationRequested();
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
	private struct _003CWatchReleaseAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleButton _003C_003E4__this;

		public int serial;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleButton diceGameBattleButton = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_007f;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0078;
				IL_0078:
				val.GetResult();
				goto IL_007f;
				IL_007f:
				if (diceGameBattleButton.Held && serial == diceGameBattleButton.HoldSerial && InputSettings.Instance.IsInputKeyDown("LeftMouseButton"))
				{
					UniTask val2 = UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWatchReleaseAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				if (diceGameBattleButton.Held && serial == diceGameBattleButton.HoldSerial)
				{
					diceGameBattleButton.OnUp();
					if (!diceGameBattleButton.PointerInside)
					{
						diceGameBattleButton.SuppressClick = false;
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

	internal Action? Clicked;

	internal Action<bool>? HoldChanged;

	internal Action<bool>? HoverChanged;

	internal bool ReleaseToClick;

	internal bool GamepadShortClickOnly;

	private bool Held;

	private bool SuppressClick;

	private bool PointerInside;

	private int HoldSerial;

	private bool InputBlocked;

	private FVector BaseScale;

	private UUIItem? BonusAdd;

	private UUIItem? BonusReduce;

	private string BonusAddValue = string.Empty;

	private string BonusReduceValue = string.Empty;

	private int BonusSerial;

	private bool BonusDestroyed;

	private LevelSequencePlayer? AnimPlayer;

	private bool FireShown;

	private UniTaskCompletionSource? BonusCompletion;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		AnimPlayer = new LevelSequencePlayer(RootItem);
		if (RootItem.LevelSequences.Contains("FireHide"))
		{
			AnimPlayer.PlayLevelSequenceByName("FireHide", blockClick: false, null, bJumpToLastFrame: true);
		}
		BonusAdd = GetItem(2);
		BonusReduce = GetItem(4);
		UUIItem? bonusAdd = BonusAdd;
		if (bonusAdd != null)
		{
			bonusAdd.SetUIActive(false);
		}
		UUIItem? bonusReduce = BonusReduce;
		if (bonusReduce != null)
		{
			bonusReduce.SetUIActive(false);
		}
		BaseScale = ((USceneComponent)RootItem).RelativeScale3D;
		GetButton(0).OnPointDownCallBack.Bind((Action)OnDown);
		GetButton(0).OnPointUpCallBack.Bind((Action)OnUp);
		GetButton(0).OnPointCancelCallBack.Bind((Action)OnCancel);
		GetButton(0).OnPointEnterCallBack.Bind((Action)OnEnter);
		GetButton(0).OnPointExitCallBack.Bind((Action)OnExit);
	}

	private bool ShouldUseHoldRelease()
	{
		if (ReleaseToClick)
		{
			if (GamepadShortClickOnly)
			{
				return !Info.Instance.IsInGamepad();
			}
			return true;
		}
		return false;
	}

	private void OnDown()
	{
		if (!InputBlocked)
		{
			PointerInside = true;
			if (GamepadShortClickOnly && Info.Instance.IsInGamepad())
			{
				Held = false;
				SuppressClick = false;
			}
			else
			{
				Held = true;
				SuppressClick = false;
				HoldChanged?.Invoke(obj: true);
			}
		}
	}

	private void OnUp()
	{
		if (Held)
		{
			Held = false;
			HoldChanged?.Invoke(obj: false);
			if (ShouldUseHoldRelease())
			{
				SuppressClick = true;
				Clicked?.Invoke();
			}
		}
	}

	private void OnCancel()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldUseHoldRelease() && Held)
		{
			PointerInside = false;
			if (InputSettings.Instance.IsInputKeyDown("LeftMouseButton"))
			{
				UniTaskExtensions.Forget(WatchReleaseAsync(++HoldSerial));
				return;
			}
			OnUp();
			SuppressClick = false;
		}
		else
		{
			CancelHold();
		}
	}

	private void OnClick()
	{
		if (!InputBlocked)
		{
			if (SuppressClick)
			{
				SuppressClick = false;
			}
			else
			{
				Clicked?.Invoke();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CWatchReleaseAsync_003Ed__28))]
	private UniTask WatchReleaseAsync(int serial)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchReleaseAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.serial = serial;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchReleaseAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelHold()
	{
		HoldSerial++;
		if (Held)
		{
			HoldChanged?.Invoke(obj: false);
		}
		Held = false;
		SuppressClick = false;
	}

	private void OnEnter()
	{
		PointerInside = true;
		HoverChanged?.Invoke(obj: true);
	}

	private void OnExit()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		PointerInside = false;
		bool flag = ShouldUseHoldRelease();
		if (flag && Held)
		{
			UniTaskExtensions.Forget(WatchReleaseAsync(++HoldSerial));
		}
		else if (!flag)
		{
			CancelHold();
		}
		HoverChanged?.Invoke(obj: false);
	}

	internal void SetText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	internal void SetLocalTextNew(string textKey, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textKey, args);
	}

	internal void SetEnabled(bool enabled)
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null && ((UnrealObject)button).IsValid() && ((UUISelectableComponent)button).GetSelfInteractive() != enabled)
		{
			((UUISelectableComponent)button).SetSelfInteractive(enabled);
		}
	}

	internal void SetInputBlocked(bool blocked)
	{
		InputBlocked = blocked;
	}

	internal void SetHotDiceHint(bool show)
	{
		if (FireShown != show)
		{
			FireShown = show;
			AnimPlayer.StopSequenceByKey(show ? "FireHide" : "FireShow");
			AnimPlayer.PlayLevelSequenceByName(show ? "FireShow" : "FireHide", blockClick: false, DiceGameMatchModel.Instance.PlaybackSpeed);
		}
	}

	internal void ResetHotDiceHint()
	{
		if (AnimPlayer != null && (FireShown || AnimPlayer.IsPlayingSequence("FireShow") || AnimPlayer.IsPlayingSequence("FireHide")))
		{
			FireShown = false;
			AnimPlayer.StopSequenceByKey("FireShow");
			AnimPlayer.StopSequenceByKey("FireHide");
			AnimPlayer.PlayLevelSequenceByName("FireHide", blockClick: false, null, bJumpToLastFrame: true);
		}
	}

	internal void SetBonus(int percent)
	{
		if (percent > 0)
		{
			SetBonus(GetBonusText(percent), string.Empty);
		}
		else if (percent < 0)
		{
			SetBonus(string.Empty, GetBonusText(percent));
		}
		else
		{
			SetBonus(string.Empty, string.Empty);
		}
	}

	internal UniTask SetBonusAsync(int percent, CancellationToken ct)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (percent > 0)
		{
			return SetBonusAsync(GetBonusText(percent), string.Empty, ct);
		}
		if (percent < 0)
		{
			return SetBonusAsync(string.Empty, GetBonusText(percent), ct);
		}
		return SetBonusAsync(string.Empty, string.Empty, ct);
	}

	private string GetBonusText(int percent)
	{
		long value = Math.Abs((long)percent);
		return $"{value}%";
	}

	internal void SetBonus(string add, string reduce)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!BonusDestroyed && (!(add == BonusAddValue) || !(reduce == BonusReduceValue)))
		{
			string bonusAddValue = BonusAddValue;
			string bonusReduceValue = BonusReduceValue;
			BonusAddValue = add;
			BonusReduceValue = reduce;
			UniTaskExtensions.Forget(PlayBonusLegacyAsync(StartBonus(bonusAddValue, bonusReduceValue)));
		}
	}

	[AsyncStateMachine(typeof(_003CSetBonusAsync_003Ed__42))]
	internal UniTask SetBonusAsync(string add, string reduce, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetBonusAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.add = add;
		obj.reduce = reduce;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetBonusAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask StartBonus(string oldAdd, string oldReduce)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource val = (BonusCompletion = new UniTaskCompletionSource());
		UniTaskExtensions.Forget(CompleteBonusAsync(oldAdd, oldReduce, ++BonusSerial, val));
		return val.Task;
	}

	[AsyncStateMachine(typeof(_003CCompleteBonusAsync_003Ed__44))]
	private UniTask CompleteBonusAsync(string oldAdd, string oldReduce, int serial, UniTaskCompletionSource source)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteBonusAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.oldAdd = oldAdd;
		obj.oldReduce = oldReduce;
		obj.serial = serial;
		obj.source = source;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteBonusAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ClearBonus()
	{
		UniTaskCompletionSource? bonusCompletion = BonusCompletion;
		if (bonusCompletion != null)
		{
			bonusCompletion.TrySetCanceled(default(CancellationToken));
		}
		BonusCompletion = null;
		BonusSerial++;
		BonusAddValue = string.Empty;
		BonusReduceValue = string.Empty;
		UUIItem? bonusAdd = BonusAdd;
		if (bonusAdd != null)
		{
			bonusAdd.SetUIActive(false);
		}
		UUIItem? bonusReduce = BonusReduce;
		if (bonusReduce != null)
		{
			bonusReduce.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayBonusLegacyAsync_003Ed__46))]
	private UniTask PlayBonusLegacyAsync(UniTask playback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBonusLegacyAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.playback = playback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBonusLegacyAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayBonusAsync_003Ed__47))]
	private UniTask PlayBonusAsync(string oldAdd, string oldReduce, int serial, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBonusAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.oldAdd = oldAdd;
		obj.oldReduce = oldReduce;
		obj.serial = serial;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBonusAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetBonusText(UUIText? bonusText, string value, string sign)
	{
		if (bonusText != null && !string.IsNullOrEmpty(value))
		{
			string text = value;
			if (!value.StartsWith('+') && !value.StartsWith('-'))
			{
				text = sign + value;
			}
			bonusText.SetText(text, true);
		}
	}

	internal void SetVisible(bool visible)
	{
		if (!visible)
		{
			ResetHotDiceHint();
			CancelHold();
			OnExit();
		}
		SetUiActive(visible);
	}

	protected override void OnBeforeHide()
	{
		ResetHotDiceHint();
		CancelHold();
		OnExit();
	}

	protected override void OnBeforeDestroy()
	{
		BonusDestroyed = true;
		FireShown = false;
		AnimPlayer?.Clear();
		AnimPlayer = null;
		ClearBonus();
		CancelHold();
		OnExit();
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? button3 = GetButton(0);
		if (button3 != null)
		{
			((FScriptDelegate)button3.OnPointCancelCallBack).Unbind();
		}
		UUIButtonComponent? button4 = GetButton(0);
		if (button4 != null)
		{
			((FScriptDelegate)button4.OnPointEnterCallBack).Unbind();
		}
		UUIButtonComponent? button5 = GetButton(0);
		if (button5 != null)
		{
			((FScriptDelegate)button5.OnPointExitCallBack).Unbind();
		}
		Clicked = null;
		HoldChanged = null;
		HoverChanged = null;
	}
}
