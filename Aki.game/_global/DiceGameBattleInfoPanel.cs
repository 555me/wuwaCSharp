using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameBattleInfoPanel : UiPanelBase
{
	private enum EComponents
	{
		PortraitTexture = 0,
		CurrentHealthSlider = 1,
		RemainingHealthBarsText = 2,
		HealthArtText = 3,
		BadgeLayout = 4,
		BadgeTemplate = 5,
		CoreBadgeRoot = 6,
		CoreBadgeIconTexture = 7,
		EmoteRoot = 8,
		PlayerEmoteTexture = 9,
		DamageHealthSlider = 10,
		HealthBarBreakRoot = 11,
		BountyCounterRoot = 12,
		BountyActiveRoot = 13,
		BountyPointTexture = 14,
		AngerCounterRoot = 17,
		AngerProgressSprite = 18,
		AngerCounterText = 19,
		AngerActiveRoot = 20,
		StarCounterRoot = 21,
		CounterStar1Root = 23,
		DamageNumberArtText = 25,
		RecoveryHealthSlider = 26,
		CounterStar2Root = 27,
		CounterStar3Root = 28,
		CounterStar4Root = 29,
		CoreBadgeButton = 30,
		PortraitMask = 31
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass57_0
	{
		public DiceGameBattleInfoPanel _003C_003E4__this;

		public int version;

		public CancellationToken cancellationToken;

		public int previousHp;

		public int currentHp;

		public int previousHpMax;

		public int previousBars;

		internal void _003CPlayRecoverAnimAsync_003Eb__1(float progress)
		{
			float num = (1f - MathF.Cos((float)Math.PI * progress)) * 0.5f;
			_003C_003E4__this.SetHealthMain((int)Math.Round((float)previousHp + (float)(currentHp - previousHp) * num), previousHpMax, previousBars);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass58_0
	{
		public DiceGameBattleInfoPanel _003C_003E4__this;

		public int serial;

		public CancellationToken cancellationToken;

		public (int Hp, int HpMax, int HpBarLeft) previous;

		public (int Hp, int HpMax, int HpBarLeft) current;

		internal void _003CPlayDamageAnimAsync_003Eb__3(float t)
		{
			_003C_003E4__this.SetHealthMain((int)Math.Round((float)current.Hp * t), current.HpMax, current.HpBarLeft);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass58_1
	{
		public int end;

		public float fromRatio;

		public float toRatio;

		public _003C_003Ec__DisplayClass58_0 CS_0024_003C_003E8__locals1;

		internal void _003CPlayDamageAnimAsync_003Eb__1(float t)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.SetHealthMain((int)Math.Round((float)CS_0024_003C_003E8__locals1.previous.Hp + (float)(end - CS_0024_003C_003E8__locals1.previous.Hp) * t), CS_0024_003C_003E8__locals1.previous.HpMax, CS_0024_003C_003E8__locals1.previous.HpBarLeft);
		}

		internal void _003CPlayDamageAnimAsync_003Eb__2(float t)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.GetSlider(10).SetValue(fromRatio + (toRatio - fromRatio) * t, true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleInfoPanel diceGameBattleInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EComponents[] array = new EComponents[4]
					{
						EComponents.CounterStar1Root,
						EComponents.CounterStar2Root,
						EComponents.CounterStar3Root,
						EComponents.CounterStar4Root
					};
					List<UniTask> list = new List<UniTask>(array.Length);
					EComponents[] array2 = array;
					foreach (EComponents name in array2)
					{
						DiceGameCounterStar diceGameCounterStar = new DiceGameCounterStar();
						diceGameBattleInfoPanel.CounterStars.Add(diceGameCounterStar);
						list.Add(diceGameCounterStar.CreateThenShowByActorAsync(((UActorComponent)diceGameBattleInfoPanel.GetItem((int)name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayBountyCounterActivateAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBattleInfoPanel _003C_003E4__this;

		public int previousCount;

		public CancellationToken cancellationToken;

		private float _003Crate_003E5__2;

		private DiceGameBadgeMarkInfo _003CmarkInfo_003E5__3;

		private int _003CactiveStarCount_003E5__4;

		private int _003Cindex_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleInfoPanel diceGameBattleInfoPanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					_003CmarkInfo_003E5__3 = diceGameBattleInfoPanel.PlayerData.CoreBadge.MarkInfo;
					int max = Math.Clamp(_003CmarkInfo_003E5__3.MaxCount, 0, diceGameBattleInfoPanel.CounterStars.Count);
					_003CactiveStarCount_003E5__4 = Math.Clamp(_003CmarkInfo_003E5__3.Count, 0, max);
					int num2 = Math.Clamp(previousCount, 0, max);
					diceGameBattleInfoPanel.RefreshCounterStars(num2, _003CmarkInfo_003E5__3.MaxCount);
					_003Cindex_003E5__5 = num2;
					goto IL_015b;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0142;
				IL_015b:
				if (_003Cindex_003E5__5 < _003CactiveStarCount_003E5__4)
				{
					cancellationToken.ThrowIfCancellationRequested();
					UniTask val2 = diceGameBattleInfoPanel.GetCounterStar(_003Cindex_003E5__5, _003CmarkInfo_003E5__3.MaxCount).PlayActivateAsync(cancellationToken, _003Crate_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBountyCounterActivateAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0142;
				}
				goto end_IL_000e;
				IL_0142:
				val.GetResult();
				_003Cindex_003E5__5++;
				goto IL_015b;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmarkInfo_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmarkInfo_003E5__3 = null;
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
	private struct _003CPlayBountyPointChangeAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBattleInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleInfoPanel diceGameBattleInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float valueOrDefault = playRate.GetValueOrDefault();
					if (!playRate.HasValue)
					{
						valueOrDefault = DiceGameMatchModel.Instance.PlaybackSpeed;
						playRate = valueOrDefault;
					}
					diceGameBattleInfoPanel.RefreshBadgeMark();
					UniTask val = diceGameBattleInfoPanel.PlayExplicitAnimAsync("DiceRefresh", playRate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBountyPointChangeAsync_003Ed__35>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayDamageAnimAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleInfoPanel _003C_003E4__this;

		public CancellationToken cancellationToken;

		public bool broken;

		private _003C_003Ec__DisplayClass58_1 _003C_003E8__1;

		private _003C_003Ec__DisplayClass58_0 _003C_003E8__2;

		private bool _003CsingleBarBroken_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Unknown result type (might be due to invalid IL or missing references)
			//IL_0597: Unknown result type (might be due to invalid IL or missing references)
			//IL_059b: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_039e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0426: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleInfoPanel diceGameBattleInfoPanel = _003C_003E4__this;
			try
			{
				if ((uint)num > 3u)
				{
					_003C_003E8__2 = new _003C_003Ec__DisplayClass58_0();
					_003C_003E8__2._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__2.cancellationToken = cancellationToken;
					_003C_003E8__2.cancellationToken.ThrowIfCancellationRequested();
					_003C_003E8__2.previous = (Hp: diceGameBattleInfoPanel.DisplayedHp, HpMax: diceGameBattleInfoPanel.DisplayedHpMax, HpBarLeft: diceGameBattleInfoPanel.DisplayedHpBarLeft);
					DiceGamePlayerDataComponent playerData = diceGameBattleInfoPanel.PlayerData;
					_003C_003E8__2.current = (Hp: playerData.Hp, HpMax: playerData.HpMax, HpBarLeft: playerData.HpBarLeft);
					_003C_003E8__2.serial = ++diceGameBattleInfoPanel.HealthVersion;
					diceGameBattleInfoPanel.HealthAnimating = true;
				}
				try
				{
					UniTask val4;
					Awaiter val;
					switch (num)
					{
					default:
						_003C_003E8__1 = new _003C_003Ec__DisplayClass58_1();
						_003C_003E8__1.CS_0024_003C_003E8__locals1 = _003C_003E8__2;
						if (_003C_003E8__1.CS_0024_003C_003E8__locals1.previous.Hp != _003C_003E8__1.CS_0024_003C_003E8__locals1.current.Hp || _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpBarLeft != _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft)
						{
							_003CsingleBarBroken_003E5__2 = broken && _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpBarLeft - _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft == 1;
							if (_003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpMax <= 0 || _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpMax <= 0 || (!_003CsingleBarBroken_003E5__2 && _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpMax != _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpMax))
							{
								diceGameBattleInfoPanel.SetHealth(_003C_003E8__1.CS_0024_003C_003E8__locals1.current.Hp, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft);
							}
							else
							{
								if (!broken || _003CsingleBarBroken_003E5__2)
								{
									diceGameBattleInfoPanel.SetHealth(_003C_003E8__1.CS_0024_003C_003E8__locals1.previous.Hp, _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpBarLeft);
									if (_003CsingleBarBroken_003E5__2)
									{
										_003C_003E8__1.end = 0;
									}
									else
									{
										_003C_003E8__1.end = _003C_003E8__1.CS_0024_003C_003E8__locals1.current.Hp;
									}
									_003C_003E8__1.fromRatio = Math.Clamp((float)_003C_003E8__1.CS_0024_003C_003E8__locals1.previous.Hp / (float)_003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpMax, 0f, 1f);
									_003C_003E8__1.toRatio = Math.Clamp((float)_003C_003E8__1.end / (float)_003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpMax, 0f, 1f);
									UUIItem val2 = ((ULGUIBehaviour)diceGameBattleInfoPanel.GetSlider(10)).RootUIComp.Get();
									if (val2 != null)
									{
										val2.SetUIActive(true);
									}
									UUIItem val3 = ((ULGUIBehaviour)diceGameBattleInfoPanel.GetSlider(26)).RootUIComp.Get();
									if (val3 != null)
									{
										val3.SetUIActive(false);
									}
									val4 = DiceGameUtil.PlayTweenAnimAsync(430, Valid, (float t) =>
									{
										_003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.SetHealthMain((int)Math.Round((float)_003C_003E8__1.CS_0024_003C_003E8__locals1.previous.Hp + (float)(_003C_003E8__1.end - _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.Hp) * t), _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpBarLeft);
									}, linear: false, null, _003C_003E8__1.CS_0024_003C_003E8__locals1.cancellationToken);
									val = val4.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDamageAnimAsync_003Ed__58>(ref val, ref this);
										return;
									}
									goto IL_0472;
								}
								diceGameBattleInfoPanel.SetHealth(_003C_003E8__1.CS_0024_003C_003E8__locals1.current.Hp, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft);
							}
						}
						goto end_IL_00c1;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0472;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0528;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05ec;
					case 3:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_070e;
						}
						IL_0472:
						val.GetResult();
						if (Valid())
						{
							val4 = DiceGameUtil.PlayTweenAnimAsync(250, Valid, (float t) =>
							{
								_003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.GetSlider(10).SetValue(_003C_003E8__1.fromRatio + (_003C_003E8__1.toRatio - _003C_003E8__1.fromRatio) * t, true);
							}, linear: false, null, _003C_003E8__1.CS_0024_003C_003E8__locals1.cancellationToken);
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDamageAnimAsync_003Ed__58>(ref val, ref this);
								return;
							}
							goto IL_0528;
						}
						goto end_IL_00c1;
						IL_0528:
						val.GetResult();
						if (Valid())
						{
							if (!_003CsingleBarBroken_003E5__2)
							{
								break;
							}
							diceGameBattleInfoPanel.SetHealth(0, _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.previous.HpBarLeft);
							val4 = diceGameBattleInfoPanel.PlayExplicitAnimAsync("HeartBreak");
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDamageAnimAsync_003Ed__58>(ref val, ref this);
								return;
							}
							goto IL_05ec;
						}
						goto end_IL_00c1;
						IL_05ec:
						val.GetResult();
						if (Valid())
						{
							if (_003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft <= 0 || _003C_003E8__1.CS_0024_003C_003E8__locals1.current.Hp <= 0)
							{
								break;
							}
							diceGameBattleInfoPanel.SetHealth(0, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft);
							val4 = DiceGameUtil.PlayTweenAnimAsync(800, Valid, (float t) =>
							{
								_003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.SetHealthMain((int)Math.Round((float)_003C_003E8__1.CS_0024_003C_003E8__locals1.current.Hp * t), _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft);
							}, linear: false, null, _003C_003E8__1.CS_0024_003C_003E8__locals1.cancellationToken);
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDamageAnimAsync_003Ed__58>(ref val, ref this);
								return;
							}
							goto IL_070e;
						}
						goto end_IL_00c1;
						IL_070e:
						val.GetResult();
						break;
					}
					if (Valid())
					{
						diceGameBattleInfoPanel.SetHealth(_003C_003E8__1.CS_0024_003C_003E8__locals1.current.Hp, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpMax, _003C_003E8__1.CS_0024_003C_003E8__locals1.current.HpBarLeft);
						_003C_003E8__1 = null;
					}
					end_IL_00c1:;
				}
				finally
				{
					if (num < 0 && _003C_003E8__2.serial == diceGameBattleInfoPanel.HealthVersion)
					{
						diceGameBattleInfoPanel.HealthVersion++;
						diceGameBattleInfoPanel.HealthAnimating = false;
						UUIItem? item = diceGameBattleInfoPanel.GetItem(11);
						if (item != null)
						{
							item.SetUIActive(false);
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__2 = null;
			_003C_003Et__builder.SetResult();
			bool Valid()
			{
				if (!((_003C_003Ec__DisplayClass58_0)(object)this)._003C_003E4__this.IsDestroyOrDestroying && ((_003C_003Ec__DisplayClass58_0)(object)this).serial == ((_003C_003Ec__DisplayClass58_0)(object)this)._003C_003E4__this.HealthVersion)
				{
					return !((_003C_003Ec__DisplayClass58_0)(object)this).cancellationToken.IsCancellationRequested;
				}
				return false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayEmoteAnimAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int emojiId;

		public CancellationToken cancellationToken;

		public DiceGameBattleInfoPanel _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleInfoPanel diceGameBattleInfoPanel = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00c0;
				}
				int emojiId = this.emojiId;
				cancellationToken.ThrowIfCancellationRequested();
				DiceGameEmoteConfig diceGameEmoteConfig = NoLinq.FirstOrDefault<DiceGameEmoteConfig>((IEnumerable<DiceGameEmoteConfig>)DiceGamePresentationConfig.GetEmotes(), (Func<DiceGameEmoteConfig, bool>)((DiceGameEmoteConfig emote) => emote.Id == emojiId));
				if (!(diceGameEmoteConfig == null) && DiceGamePresentationConfig.IsValidAssetPath(diceGameEmoteConfig.Icon) && !diceGameBattleInfoPanel.IsDestroyOrDestroying)
				{
					_003Cversion_003E5__2 = ++diceGameBattleInfoPanel.EmoteVersion;
					diceGameBattleInfoPanel.GetItem(8).SetUIActive(true);
					((UUIItem)diceGameBattleInfoPanel.GetTexture(9)).SetUIActive(true);
					diceGameBattleInfoPanel.SetTextureByPath(diceGameEmoteConfig.Icon, diceGameBattleInfoPanel.GetTexture(9));
					goto IL_00c0;
				}
				goto end_IL_000e;
				IL_00c0:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = DiceGameMatchModel.Instance.WaitPresentationAsync(5000, cancellationToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEmoteAnimAsync_003Ed__42>(ref val2, ref this);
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
					cancellationToken.ThrowIfCancellationRequested();
				}
				finally
				{
					if (num < 0 && !diceGameBattleInfoPanel.IsDestroyOrDestroying && _003Cversion_003E5__2 == diceGameBattleInfoPanel.EmoteVersion)
					{
						diceGameBattleInfoPanel.GetItem(8).SetUIActive(false);
					}
				}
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
	private struct _003CPlayRecoverAnimAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleInfoPanel _003C_003E4__this;

		public CancellationToken cancellationToken;

		public float? playRate;

		public int recover;

		private _003C_003Ec__DisplayClass57_0 _003C_003E8__1;

		private int _003CcurrentHpMax_003E5__2;

		private int _003CcurrentBars_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleInfoPanel diceGameBattleInfoPanel = _003C_003E4__this;
			try
			{
				float value = default;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass57_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.cancellationToken = cancellationToken;
					value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					_003C_003E8__1.cancellationToken.ThrowIfCancellationRequested();
					DiceGamePlayerDataComponent playerData = diceGameBattleInfoPanel.PlayerData;
					_003C_003E8__1.previousHp = diceGameBattleInfoPanel.DisplayedHp;
					_003C_003E8__1.previousHpMax = diceGameBattleInfoPanel.DisplayedHpMax;
					_003C_003E8__1.previousBars = diceGameBattleInfoPanel.DisplayedHpBarLeft;
					_003C_003E8__1.currentHp = playerData.Hp;
					_003CcurrentHpMax_003E5__2 = playerData.HpMax;
					_003CcurrentBars_003E5__3 = playerData.HpBarLeft;
					_003C_003E8__1.version = ++diceGameBattleInfoPanel.HealthVersion;
					diceGameBattleInfoPanel.HealthAnimating = true;
				}
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_034e;
					}
					if (_003C_003E8__1.previousHp != _003C_003E8__1.currentHp || _003C_003E8__1.previousBars != _003CcurrentBars_003E5__3)
					{
						bool flag = _003C_003E8__1.previousHp == 0 && _003C_003E8__1.previousBars == 0 && _003C_003E8__1.currentHp > 0 && _003CcurrentBars_003E5__3 > 0;
						if (_003C_003E8__1.previousHpMax > 0 && _003C_003E8__1.previousHpMax == _003CcurrentHpMax_003E5__2 && (_003C_003E8__1.previousBars == _003CcurrentBars_003E5__3 || flag))
						{
							if (flag)
							{
								_003C_003E8__1.previousBars = _003CcurrentBars_003E5__3;
							}
							diceGameBattleInfoPanel.SetHealth(_003C_003E8__1.previousHp, _003C_003E8__1.previousHpMax, _003C_003E8__1.previousBars);
							((ULGUIBehaviour)diceGameBattleInfoPanel.GetSlider(26)).RootUIComp.Get().SetUIActive(true);
							diceGameBattleInfoPanel.GetSlider(26).SetValue((float)_003C_003E8__1.currentHp / (float)_003CcurrentHpMax_003E5__2, true);
							UUIArtText artText = diceGameBattleInfoPanel.GetArtText(25);
							Nullable val2 = ((UUIItem)artText).changeColor;
							((UUIItem)artText).SetChangeColor(true, ref val2);
							artText.SetText($"+{recover}");
							UniTask val3 = diceGameBattleInfoPanel.PlayExplicitAnimAsync("Recover", value);
							UniTask val4 = UniTask.WhenAll(new UniTask[2]
							{
								val3,
								DiceGameUtil.PlayTweenAnimAsync(300, Valid, (float progress) =>
								{
									float num2 = (1f - MathF.Cos((float)Math.PI * progress)) * 0.5f;
									_003C_003E8__1._003C_003E4__this.SetHealthMain((int)Math.Round((float)_003C_003E8__1.previousHp + (float)(_003C_003E8__1.currentHp - _003C_003E8__1.previousHp) * num2), _003C_003E8__1.previousHpMax, _003C_003E8__1.previousBars);
								}, linear: true, null, _003C_003E8__1.cancellationToken)
							});
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRecoverAnimAsync_003Ed__57>(ref val, ref this);
								return;
							}
							goto IL_034e;
						}
						diceGameBattleInfoPanel.SetHealth(_003C_003E8__1.currentHp, _003CcurrentHpMax_003E5__2, _003CcurrentBars_003E5__3);
					}
					goto end_IL_0100;
					IL_034e:
					val.GetResult();
					if (Valid())
					{
						diceGameBattleInfoPanel.SetHealth(_003C_003E8__1.currentHp, _003CcurrentHpMax_003E5__2, _003CcurrentBars_003E5__3);
					}
					end_IL_0100:;
				}
				finally
				{
					if (num < 0 && _003C_003E8__1.version == diceGameBattleInfoPanel.HealthVersion)
					{
						diceGameBattleInfoPanel.HealthVersion++;
						diceGameBattleInfoPanel.HealthAnimating = false;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult();
			bool Valid()
			{
				if (!((_003C_003Ec__DisplayClass57_0)(object)this)._003C_003E4__this.IsDestroyOrDestroying && ((_003C_003Ec__DisplayClass57_0)(object)this).version == ((_003C_003Ec__DisplayClass57_0)(object)this)._003C_003E4__this.HealthVersion)
				{
					return !((_003C_003Ec__DisplayClass57_0)(object)this).cancellationToken.IsCancellationRequested;
				}
				return false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTrialCounterActivateAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBattleInfoPanel _003C_003E4__this;

		public int previousCount;

		public CancellationToken cancellationToken;

		private float _003Crate_003E5__2;

		private DiceGameBadgeMarkInfo _003CmarkInfo_003E5__3;

		private int _003Cindex_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleInfoPanel diceGameBattleInfoPanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					_003CmarkInfo_003E5__3 = diceGameBattleInfoPanel.PlayerData.CoreBadge.MarkInfo;
					diceGameBattleInfoPanel.RefreshCounterStars(previousCount, _003CmarkInfo_003E5__3.MaxCount);
					_003Cindex_003E5__4 = previousCount;
					goto IL_0113;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00fa;
				IL_0113:
				if (_003Cindex_003E5__4 < _003CmarkInfo_003E5__3.Count)
				{
					UniTask val2 = diceGameBattleInfoPanel.GetCounterStar(_003Cindex_003E5__4, _003CmarkInfo_003E5__3.MaxCount).PlayActivateAsync(cancellationToken, _003Crate_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTrialCounterActivateAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00fa;
				}
				goto end_IL_000e;
				IL_00fa:
				val.GetResult();
				_003Cindex_003E5__4++;
				goto IL_0113;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmarkInfo_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmarkInfo_003E5__3 = null;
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

	private DiceGamePlayerDataComponent? PlayerData;

	private DiceGameCoreBadgeViewComponent? BoundCoreView;

	private GenericLayout<DiceGameBattleBadgeItem, DiceGameBadgeDataComponent?>? BadgeLayout;

	private LevelSequencePlayer? AnimationPlayer;

	private readonly List<DiceGameCounterStar> CounterStars = new List<DiceGameCounterStar>();

	private string PortraitPath = string.Empty;

	private string CoreIconPath = string.Empty;

	private int? BountyPoint;

	private int BadgeBindingVersion;

	private int EmoteVersion;

	private bool BadgeSlotsDirty;

	internal Action<bool>? PointerChanged;

	private int DisplayedHp;

	private int DisplayedHpMax;

	private int DisplayedHpBarLeft;

	private int HealthVersion;

	private bool HealthAnimating;

	protected override void OnRegisterComponent()
	{
		int num = 28;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISliderComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUISliderComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUISprite));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIArtText));
		num2++;
		span[num2] = (26, typeof(UUISliderComponent));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		AnimationPlayer = new LevelSequencePlayer(RootItem);
		BadgeLayout = new GenericLayout<DiceGameBattleBadgeItem, DiceGameBadgeDataComponent>((UUILayoutBase)(object)GetHorizontalLayout(4), () => new DiceGameBattleBadgeItem(this)
		{
			PointerChanged = OnBadgePointerChanged
		}, (AUIBaseActor)((UActorComponent)GetItem(5)).GetOwner());
		UUIButtonComponent? button = GetButton(30);
		button.OnClickCallBack.Bind((Action)OnCoreClicked);
		button.OnPointEnterCallBack.Bind((Action)OnPointerEnter);
		button.OnPointExitCallBack.Bind((Action)OnPointerExit);
		GetItem(8).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		Refresh();
	}

	internal void BindPlayerData(DiceGamePlayerDataComponent playerData)
	{
		if (PlayerData != playerData)
		{
			UnbindBadgeViews();
			PlayerData = playerData;
			BadgeSlotsDirty = true;
		}
	}

	internal void UnbindPlayerData(DiceGamePlayerDataComponent playerData)
	{
		if (PlayerData == playerData)
		{
			UnbindBadgeViews();
			PlayerData = null;
			HealthVersion++;
			HealthAnimating = false;
			EmoteVersion++;
		}
	}

	internal void UnbindEntityViews()
	{
		(PlayerData?.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>())?.UnbindFrom(this);
		UnbindBadgeViews();
		PlayerData = null;
		HealthVersion++;
		HealthAnimating = false;
		EmoteVersion++;
	}

	internal bool IsPlayerBound(DiceGamePlayerDataComponent? playerData)
	{
		if (playerData != null && PlayerData == playerData)
		{
			return !IsDestroyOrDestroying;
		}
		return false;
	}

	internal void Refresh()
	{
		if (PlayerData != null && !IsDestroyOrDestroying)
		{
			RefreshPortrait();
			if (!HealthAnimating)
			{
				SetHealth(PlayerData.Hp, PlayerData.HpMax, PlayerData.HpBarLeft);
			}
			if (BadgeSlotsDirty)
			{
				RefreshBadgeSlots();
			}
			RefreshCoreBadgeData();
		}
	}

	private void RefreshPortrait()
	{
		string portrait = PlayerData.GetPortrait();
		if (!(PortraitPath == portrait))
		{
			PortraitPath = portrait;
			UUITexture texture = GetTexture(0);
			bool flag = DiceGamePresentationConfig.IsValidAssetPath(portrait);
			((UUIItem)texture).SetUIActive(flag);
			if (flag)
			{
				SetTextureByPath(portrait, texture);
			}
		}
	}

	internal void RefreshBadgeSlots()
	{
		if (PlayerData == null || IsDestroyOrDestroying)
		{
			return;
		}
		UnbindBadgeViews();
		BadgeSlotsDirty = false;
		int bindingVersion = ++BadgeBindingVersion;
		DiceGamePlayerDataComponent playerData = PlayerData;
		BadgeLayout.RefreshByData(playerData.GetBadgeSlotData(), () =>
		{
			if (bindingVersion != BadgeBindingVersion || !IsPlayerBound(playerData) || IsHideOrHiding)
			{
				return;
			}
			foreach (DiceGameBattleBadgeItem layoutItem in BadgeLayout.GetLayoutItemList())
			{
				layoutItem.BindEntityView();
			}
		});
	}

	internal void RefreshCoreBadgeData()
	{
		if (PlayerData == null || IsDestroyOrDestroying)
		{
			return;
		}
		DiceGameBadgeDataComponent coreBadge = PlayerData.CoreBadge;
		DiceGameCoreBadgeViewComponent diceGameCoreBadgeViewComponent = coreBadge?.GetEntity()?.GetComponent<DiceGameCoreBadgeViewComponent>();
		if (BoundCoreView != diceGameCoreBadgeViewComponent)
		{
			BoundCoreView?.UnbindFrom(this);
			BoundCoreView = diceGameCoreBadgeViewComponent;
			diceGameCoreBadgeViewComponent?.Bind(this);
		}
		GetItem(6).SetUIActive(coreBadge != null);
		string text = coreBadge?.GetIcon() ?? string.Empty;
		if (CoreIconPath != text)
		{
			CoreIconPath = text;
			UUITexture texture = GetTexture(7);
			((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(text));
			if (!string.IsNullOrEmpty(text))
			{
				SetTextureByPath(text, texture);
			}
		}
		RefreshCoreInteraction();
		RefreshBadgeMark();
	}

	private void UnbindBadgeViews()
	{
		BadgeBindingVersion++;
		BoundCoreView?.UnbindFrom(this);
		BoundCoreView = null;
		if (BadgeLayout == null)
		{
			return;
		}
		foreach (DiceGameBattleBadgeItem layoutItem in BadgeLayout.GetLayoutItemList())
		{
			layoutItem.UnbindEntityView();
		}
	}

	private void RefreshBadgeMark()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		DiceGameBadgeDataComponent coreBadge = PlayerData.CoreBadge;
		((UUIBatchGeometryRenderable)GetTexture(7)).SetIsGray(coreBadge?.Locked ?? false);
		DiceGameBadgeMarkInfo val = coreBadge?.MarkInfo;
		if (val == null)
		{
			ResetBadgeCounters();
			return;
		}
		DiceGameBadgeMarkType type = val.Type;
		switch ((int)type)
		{
		case 2:
			RefreshBountyCounter(val);
			break;
		case 0:
			RefreshAngerCounter(val);
			break;
		case 1:
			RefreshTrialCounter(val);
			break;
		default:
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][BadgeMark] unsupported mark type BadgeIncId={coreBadge.IncId} Type={val.Type}", default(ReadOnlySpan<(string, object)>));
			ResetBadgeCounters();
			return;
		}
		bool flag = coreBadge.IsMarkActive(val.Type);
		GetItem(13).SetUIActive(((int)val.Type == 2) & flag);
		GetItem(20).SetUIActive(((int)val.Type == 0) & flag);
	}

	private void RefreshBountyCounter(DiceGameBadgeMarkInfo markInfo)
	{
		SetBadgeCounterRoots(bounty: true, anger: false, stars: true);
		int valueOrDefault = (PlayerData.CoreBadge?.BountyPoint).GetValueOrDefault();
		SetBountyPointTexture(valueOrDefault);
		RefreshCounterStars(markInfo.Count, markInfo.MaxCount);
	}

	private void RefreshAngerCounter(DiceGameBadgeMarkInfo markInfo)
	{
		SetBadgeCounterRoots(bounty: false, anger: true, stars: false);
		SetBountyPointTexture(0);
		RefreshCounterStars(0, 0);
		string text = markInfo.Count.ToString();
		float fillAmount = 0f;
		if (markInfo.MaxCount > 0)
		{
			text = $"{markInfo.Count}/{markInfo.MaxCount}";
			fillAmount = Math.Clamp((float)markInfo.Count / (float)markInfo.MaxCount, 0f, 1f);
		}
		GetText(19).SetText(text, true);
		GetSprite(18).SetFillAmount(fillAmount);
	}

	private void RefreshTrialCounter(DiceGameBadgeMarkInfo markInfo)
	{
		SetBadgeCounterRoots(bounty: false, anger: false, stars: true);
		SetBountyPointTexture(0);
		RefreshCounterStars(markInfo.Count, markInfo.MaxCount);
	}

	private void SetBadgeCounterRoots(bool bounty, bool anger, bool stars)
	{
		GetItem(12).SetUIActive(bounty);
		GetItem(17).SetUIActive(anger);
		GetItem(21).SetUIActive(stars);
	}

	private void RefreshCounterStars(int count, int maximum)
	{
		if (count < 0 || count > maximum || maximum < 0 || maximum > CounterStars.Count)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][BadgeMark] invalid counter capacity BadgeIncId={PlayerData?.CoreBadge?.IncId} Count={count} MaxCount={maximum} Capacity={CounterStars.Count}", default(ReadOnlySpan<(string, object)>));
		}
		int num = Math.Clamp(maximum, 0, CounterStars.Count);
		for (int i = 0; i < CounterStars.Count; i++)
		{
			DiceGameCounterStar counterStar = GetCounterStar(i, maximum);
			counterStar.SetUiActive(i < num);
			counterStar.Refresh(i < count, false, i);
		}
	}

	private DiceGameCounterStar GetCounterStar(int index, int maximum)
	{
		if (maximum == 3)
		{
			switch (index)
			{
			case 2:
				return CounterStars[3];
			case 3:
				return CounterStars[2];
			}
		}
		return CounterStars[index];
	}

	private void ResetBadgeCounters()
	{
		SetBadgeCounterRoots(bounty: false, anger: false, stars: false);
		GetItem(13).SetUIActive(false);
		GetItem(20).SetUIActive(false);
		SetBountyPointTexture(0);
		GetText(19).SetText(string.Empty, true);
		GetSprite(18).SetFillAmount(0f);
		RefreshCounterStars(0, 0);
	}

	private void SetBountyPointTexture(int point)
	{
		UUITexture bountyTexture = GetTexture(14);
		if (point <= 0)
		{
			BountyPoint = null;
			((UUIItem)bountyTexture).SetUIActive(false);
		}
		else
		{
			if (BountyPoint == point)
			{
				return;
			}
			string bountyPointResourceKey = DiceGameUtil.GetBountyPointResourceKey(point);
			if (string.IsNullOrEmpty(bountyPointResourceKey))
			{
				BountyPoint = null;
				((UUIItem)bountyTexture).SetUIActive(false);
				return;
			}
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(bountyPointResourceKey);
			if (string.IsNullOrEmpty(resourcePath))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame][BadgeMark] bounty texture resource missing Key=" + bountyPointResourceKey, default(ReadOnlySpan<(string, object)>));
				BountyPoint = null;
				((UUIItem)bountyTexture).SetUIActive(false);
				return;
			}
			BountyPoint = point;
			((UUIItem)bountyTexture).SetUIActive(false);
			SetTextureByPath(resourcePath, bountyTexture, null, (bool loaded) =>
			{
				if (!IsDestroyOrDestroying && BountyPoint == point)
				{
					if (!loaded)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][BadgeMark] bounty texture load failed Point={point} Path={resourcePath}", default(ReadOnlySpan<(string, object)>));
						BountyPoint = null;
					}
					else
					{
						((UUIItem)bountyTexture).SetUIActive(true);
					}
				}
			});
		}
	}

	internal UniTask PlayExplicitAnimAsync(string sequenceName, float? playRate = null)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		float valueOrDefault = playRate.GetValueOrDefault();
		if (!playRate.HasValue)
		{
			valueOrDefault = DiceGameMatchModel.Instance.PlaybackSpeed;
			playRate = valueOrDefault;
		}
		return AnimationPlayer.PlaySequenceAsync(sequenceName, new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
	}

	[AsyncStateMachine(typeof(_003CPlayBountyPointChangeAsync_003Ed__35))]
	internal UniTask PlayBountyPointChangeAsync(float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBountyPointChangeAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBountyPointChangeAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal UUIItem GetCounterStarItem(int index)
	{
		return GetCounterStar(index, PlayerData.CoreBadge.MarkInfo.MaxCount).GetRootItem();
	}

	[AsyncStateMachine(typeof(_003CPlayTrialCounterActivateAsync_003Ed__37))]
	internal UniTask PlayTrialCounterActivateAsync(int previousCount, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTrialCounterActivateAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.previousCount = previousCount;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTrialCounterActivateAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayBountyCounterActivateAsync_003Ed__38))]
	internal UniTask PlayBountyCounterActivateAsync(int previousCount, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBountyCounterActivateAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.previousCount = previousCount;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBountyCounterActivateAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal UUIItem? GetCoreEffectItem()
	{
		return (UUIItem?)(object)GetTexture(7);
	}

	internal UUIItem? GetPortraitEffectItem()
	{
		UUIItem item = GetItem(31);
		if (item != null && ((UnrealObject)item).IsValid())
		{
			return item;
		}
		Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] PortraitMask registry slot 31 is missing in UiItem_DiceBattleInfo, fallback to PortraitTexture.", default(ReadOnlySpan<(string, object)>));
		return (UUIItem?)(object)GetTexture(0);
	}

	internal void PlayEmoteAnim(int emojiId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayEmoteAnimAsync(emojiId, CancellationToken.None));
	}

	[AsyncStateMachine(typeof(_003CPlayEmoteAnimAsync_003Ed__42))]
	internal UniTask PlayEmoteAnimAsync(int emojiId, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEmoteAnimAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.emojiId = emojiId;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEmoteAnimAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCoreInteraction()
	{
		UUIButtonComponent? button = GetButton(30);
		bool flag = PlayerData?.CoreBadge != null && !IsDestroyOrDestroying;
		((UUISelectableComponent)button).SetSelfInteractive(flag);
		((ULGUIBehaviour)button).GetRootComponent().SetRaycastTarget(flag);
	}

	internal UUIItem[]? GetGuideBadgeUiItems(int itemNumber)
	{
		if (!IsDestroyOrDestroying && BadgeLayout != null && !BadgeLayout.IsLock && itemNumber >= 1 && itemNumber <= BadgeLayout.GetDisplayGridNum())
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null && rootItem.IsUIActiveInHierarchy())
			{
				DiceGameBattleBadgeItem layoutItemByIndex = BadgeLayout.GetLayoutItemByIndex(itemNumber - 1);
				UUIItem val = layoutItemByIndex?.GetRootItem();
				if (val == null || !val.IsUIActiveInHierarchy())
				{
					return null;
				}
				UUIItem guideButtonUiItem = layoutItemByIndex.GetGuideButtonUiItem();
				if (guideButtonUiItem == null || !guideButtonUiItem.IsUIActiveInHierarchy())
				{
					return null;
				}
				return new UUIItem[2] { guideButtonUiItem, val };
			}
		}
		return null;
	}

	protected override void OnAfterShow()
	{
		BadgeSlotsDirty = true;
		Refresh();
	}

	protected override void OnBeforeHide()
	{
		UnbindBadgeViews();
		HealthVersion++;
		HealthAnimating = false;
		EmoteVersion++;
		OnPointerExit();
	}

	protected override void OnBeforeDestroy()
	{
		UnbindBadgeViews();
		PlayerData = null;
		CounterStars.Clear();
		BadgeLayout = null;
		BountyPoint = null;
		HealthVersion++;
		HealthAnimating = false;
		EmoteVersion++;
		AnimationPlayer?.Clear();
		AnimationPlayer = null;
		UUIButtonComponent? button = GetButton(30);
		((FScriptDelegate)button.OnClickCallBack).Unbind();
		((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		OnPointerExit();
		PointerChanged = null;
	}

	private void OnCoreClicked()
	{
		DiceGameBadgeDataComponent diceGameBadgeDataComponent = PlayerData?.CoreBadge;
		if (diceGameBadgeDataComponent != null)
		{
			DiceGameBattleTipsView.ShowEntity(diceGameBadgeDataComponent);
		}
	}

	private void OnPointerEnter()
	{
		PointerChanged?.Invoke(obj: true);
	}

	private void OnPointerExit()
	{
		PointerChanged?.Invoke(obj: false);
	}

	private void OnBadgePointerChanged(bool hovering)
	{
		PointerChanged?.Invoke(hovering);
	}

	[AsyncStateMachine(typeof(_003CPlayRecoverAnimAsync_003Ed__57))]
	internal UniTask PlayRecoverAnimAsync(int recover, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRecoverAnimAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.recover = recover;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRecoverAnimAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDamageAnimAsync_003Ed__58))]
	internal UniTask PlayDamageAnimAsync(bool broken, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDamageAnimAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.broken = broken;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDamageAnimAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetHealth(int hp, int max, int lives)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		if (max > 0)
		{
			num = Math.Clamp((float)hp / (float)max, 0f, 1f);
		}
		SetHealthMain(hp, max, lives);
		GetSlider(10).SetValue(num, true);
		GetSlider(26).SetValue(num, true);
		UUIItem val = ((ULGUIBehaviour)GetSlider(10)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(true);
		}
		UUIItem val2 = ((ULGUIBehaviour)GetSlider(26)).RootUIComp.Get();
		if (val2 != null)
		{
			val2.SetUIActive(false);
		}
	}

	private void SetHealthMain(int hp, int max, int lives)
	{
		DisplayedHp = hp;
		DisplayedHpMax = max;
		DisplayedHpBarLeft = lives;
		float num = 0f;
		if (max > 0)
		{
			num = Math.Clamp((float)hp / (float)max, 0f, 1f);
		}
		GetSlider(1).SetValue(num, true);
		UUIText? text = GetText(2);
		((UUIItem)text).SetUIActive(lives > 1);
		text.SetText(lives.ToString(), true);
		GetArtText(3).SetText(Math.Max(0, hp).ToString());
	}

	internal void ClearDamageNumber()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText artText = GetArtText(25);
		Nullable val = ((UUIItem)artText).changeColor;
		((UUIItem)artText).SetChangeColor(false, ref val);
		artText.SetText(string.Empty);
	}

	internal void SetDamageNumber(int damage)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDestroyOrDestroying)
		{
			UUIArtText artText = GetArtText(25);
			if (artText == null)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] damage number text is unavailable.", default(ReadOnlySpan<(string, object)>));
				return;
			}
			Nullable val = ((UUIItem)artText).changeColor;
			((UUIItem)artText).SetChangeColor(false, ref val);
			artText.SetText($"-{damage}");
		}
	}

	internal void RefreshDamagePreview()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		DiceGamePlayerDataComponent playerData = PlayerData;
		if (playerData != null && !IsDestroyOrDestroying && !HealthAnimating)
		{
			float num = 0f;
			float num2 = 0f;
			int num3 = playerData.PreviewHp ?? playerData.Hp;
			if (playerData.HpMax > 0)
			{
				num = Math.Clamp((float)playerData.Hp / (float)playerData.HpMax, 0f, 1f);
				num2 = Math.Clamp((float)num3 / (float)playerData.HpMax, 0f, 1f);
			}
			UUISliderComponent slider = GetSlider(1);
			UUISliderComponent? slider2 = GetSlider(10);
			slider.SetValue(num2, true);
			slider2.SetValue(num, true);
			((ULGUIBehaviour)slider2).RootUIComp.Get().SetUIActive(true);
			int num4 = playerData.PreviewRecoveryHp ?? playerData.Hp;
			float num5 = ((playerData.HpMax > 0) ? Math.Clamp((float)num4 / (float)playerData.HpMax, 0f, 1f) : 0f);
			UUISliderComponent? slider3 = GetSlider(26);
			slider3.SetValue(num5, true);
			((ULGUIBehaviour)slider3).RootUIComp.Get().SetUIActive(num4 > playerData.Hp);
		}
	}

	internal void ClearHealthPreview(bool restoreDisplayedHealth = false)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		DiceGamePlayerDataComponent playerData = PlayerData;
		if (playerData != null)
		{
			if (restoreDisplayedHealth)
			{
				SetHealth(playerData.Hp, playerData.HpMax, playerData.HpBarLeft);
				return;
			}
			float num = ((playerData.HpMax > 0) ? Math.Clamp((float)playerData.Hp / (float)playerData.HpMax, 0f, 1f) : 0f);
			GetSlider(1).SetValue(num, true);
			GetSlider(10).SetValue(num, true);
			GetSlider(26).SetValue(num, true);
		}
		UUIItem val = ((ULGUIBehaviour)GetSlider(10)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(true);
		}
		UUIItem val2 = ((ULGUIBehaviour)GetSlider(26)).RootUIComp.Get();
		if (val2 != null)
		{
			val2.SetUIActive(false);
		}
	}

	internal void ResetFormalEffects()
	{
		HealthVersion++;
		HealthAnimating = false;
		GetItem(11).SetUIActive(false);
		ClearHealthPreview();
	}
}
