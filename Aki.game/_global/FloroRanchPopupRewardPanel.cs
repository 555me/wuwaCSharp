using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchPopupRewardPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int RewardRoot = 0;

		public const int RewardTemplate = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetRewardItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FloroRanchPopupRewardItem> _003C_003Et__builder;

		public FloroRanchPopupRewardPanel _003C_003E4__this;

		private FloroRanchPopupRewardItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPopupRewardPanel floroRanchPopupRewardPanel = _003C_003E4__this;
			FloroRanchPopupRewardItem result;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003Citem_003E5__2 = null;
					if (floroRanchPopupRewardPanel.RewardItemPool.Count > 0)
					{
						_003Citem_003E5__2 = floroRanchPopupRewardPanel.RewardItemPool[floroRanchPopupRewardPanel.RewardItemPool.Count - 1];
						floroRanchPopupRewardPanel.RewardItemPool.RemoveAt(floroRanchPopupRewardPanel.RewardItemPool.Count - 1);
						goto IL_0108;
					}
					UUIItem item = floroRanchPopupRewardPanel.GetItem(0);
					_003Citem_003E5__2 = new FloroRanchPopupRewardItem();
					UUIItem val = LguiUtil.Instance.CopyItem(floroRanchPopupRewardPanel.TemplateRewardItem, (USceneComponent?)(object)item);
					UniTask val2 = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetRewardItem_003Ed__15>(ref val3, ref this);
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
				_003Citem_003E5__2.InitCurve(floroRanchPopupRewardPanel.LerpCurve);
				goto IL_0108;
				IL_0108:
				result = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPopupRewardPanel _003C_003E4__this;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPopupRewardPanel floroRanchPopupRewardPanel = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num != 0)
				{
					FloroRanchPopupRewardPanel floroRanchPopupRewardPanel2 = _003C_003E4__this;
					CustomPromise<object> promise = new CustomPromise<object>();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("RacingBetsRankChangeCurve");
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(resourcePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
					{
						floroRanchPopupRewardPanel2.LerpCurve = curve;
						promise.SetResult((object)null);
					}), 100, floroRanchPopupRewardPanel.MemoryTag);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
	private struct _003CShowCoinReward_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPopupRewardItem rewardItem;

		public FloroRanchPopupRewardPanel _003C_003E4__this;

		public long count;

		public Vector startPoint;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPopupRewardPanel floroRanchPopupRewardPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0131;
				}
				FloroRanchPopupRewardItem rewardItem = this.rewardItem;
				FloroRanchPopupRewardPanel floroRanchPopupRewardPanel2 = _003C_003E4__this;
				long count = this.count;
				if (floroRanchPopupRewardPanel.CoinTargetPos != null)
				{
					FloroRanchCurrencyConfigData floroRanchCurrencyConfig = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Coin);
					rewardItem.Refresh(count, floroRanchCurrencyConfig.GetSmallIcon());
					rewardItem.PlayShowRewardAnim();
					Vector turnPoint = Vector.Create();
					startPoint.Addition(FloroRanchDefine.FloroRanchPopupRewardOffset, turnPoint);
					Vector targetPoint = floroRanchPopupRewardPanel.CoinTargetPos;
					rewardItem.PopupReward(startPoint, turnPoint, () =>
					{
						AudioSystem.Instance.PostEvent("play_ui_muchang_itemcost_close");
						rewardItem.PlayBezierCurve(turnPoint, targetPoint, () =>
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_002a: Unknown result type (might be due to invalid IL or missing references)
							UniTaskExtensions.ContinueWith(rewardItem.PlayCloseRewardAnim(), (Action)(() =>
							{
								floroRanchPopupRewardPanel2.RecycleRewardItem(rewardItem);
							}));
							floroRanchPopupRewardPanel2.CoinChangeCallBack(count);
						});
					});
					UniTask val2 = FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Wait(20f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCoinReward_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0131;
				}
				goto end_IL_000e;
				IL_0131:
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
	private struct _003CShowDiamondReward_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPopupRewardItem rewardItem;

		public FloroRanchPopupRewardPanel _003C_003E4__this;

		public long count;

		public Vector startPoint;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					FloroRanchPopupRewardItem rewardItem = this.rewardItem;
					FloroRanchPopupRewardPanel floroRanchPopupRewardPanel = _003C_003E4__this;
					long count = this.count;
					FloroRanchCurrencyConfigData floroRanchCurrencyConfig = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Diamond);
					rewardItem.Refresh(count, floroRanchCurrencyConfig.GetSmallIcon());
					rewardItem.PlayShowRewardAnim();
					Vector val = Vector.Create();
					startPoint.Addition(FloroRanchDefine.FloroRanchPopupRewardOffset, val);
					rewardItem.PopupReward(startPoint, val, () =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_002a: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.ContinueWith(rewardItem.PlayHideRewardAnim(), (Action)(() =>
						{
							floroRanchPopupRewardPanel.RecycleRewardItem(rewardItem);
						}));
						floroRanchPopupRewardPanel.DiamondChangeCallBack(count);
					});
					float popupRewardWaitTime = FloroRanchGamePlayModel.Instance.GetPopupRewardWaitTime();
					UniTask val2 = FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Wait((float)(int)popupRewardWaitTime, (Stat)null);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowDiamondReward_003Ed__22>(ref val3, ref this);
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
	private struct _003CShowPopupReward_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchUiItemBase item;

		public EFloroRanchPopupRewardType rewardType;

		public FloroRanchPopupRewardPanel _003C_003E4__this;

		public long count;

		private Vector _003CstartPoint_003E5__2;

		private Awaiter<FloroRanchPopupRewardItem> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchPopupRewardPanel floroRanchPopupRewardPanel = _003C_003E4__this;
			try
			{
				Awaiter<FloroRanchPopupRewardItem> val2;
				Awaiter val;
				FloroRanchPopupRewardItem result;
				UniTask val3;
				switch (num)
				{
				default:
				{
					_003CstartPoint_003E5__2 = Vector.Create();
					Nullable rewardPopTransform = item.GetRewardPopTransform();
					if (rewardPopTransform.HasValue)
					{
						FTransform value = rewardPopTransform.Value;
						Vector.Create((IVector)(object)value.GetLocation()).Addition(FloroRanchDefine.FloroRanchPopupRewardOffset, _003CstartPoint_003E5__2);
						if (!FloroRanchGamePlayModel.Instance.IsSkip)
						{
							val2 = floroRanchPopupRewardPanel.GetRewardItem().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FloroRanchPopupRewardItem>, _003CShowPopupReward_003Ed__20>(ref val2, ref this);
								return;
							}
							goto IL_0115;
						}
						if (rewardType == EFloroRanchPopupRewardType.Coin)
						{
							floroRanchPopupRewardPanel.CoinChangeCallBack(count);
						}
						else if (rewardType == EFloroRanchPopupRewardType.Diamond)
						{
							floroRanchPopupRewardPanel.DiamondChangeCallBack(count);
						}
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cf;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0243;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0243:
					val.GetResult();
					goto end_IL_000e;
					IL_0115:
					result = val2.GetResult();
					floroRanchPopupRewardPanel.RewardItemSet.Add(result);
					result.FollowPosition(_003CstartPoint_003E5__2);
					item.ShowCoinNiagara(count);
					switch (rewardType)
					{
					case EFloroRanchPopupRewardType.Coin:
						goto IL_0167;
					case EFloroRanchPopupRewardType.Diamond:
						goto IL_01db;
					case EFloroRanchPopupRewardType.Salary:
						goto IL_024c;
					}
					goto end_IL_000e;
					IL_0167:
					val3 = floroRanchPopupRewardPanel.ShowCoinReward(_003CstartPoint_003E5__2, result, count);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPopupReward_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_01cf;
					IL_01db:
					val3 = floroRanchPopupRewardPanel.ShowDiamondReward(_003CstartPoint_003E5__2, result, count);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPopupReward_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0243;
					IL_01cf:
					val.GetResult();
					goto end_IL_000e;
					IL_024c:
					val3 = floroRanchPopupRewardPanel.ShowSalaryReward(_003CstartPoint_003E5__2, result, count);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowPopupReward_003Ed__20>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstartPoint_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstartPoint_003E5__2 = null;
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
	private struct _003CShowSalaryReward_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPopupRewardItem rewardItem;

		public FloroRanchPopupRewardPanel _003C_003E4__this;

		public long count;

		public Vector startPoint;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					FloroRanchPopupRewardItem rewardItem = this.rewardItem;
					FloroRanchPopupRewardPanel floroRanchPopupRewardPanel = _003C_003E4__this;
					FloroRanchCurrencyConfigData floroRanchCurrencyConfig = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Salary);
					rewardItem.Refresh(count, floroRanchCurrencyConfig.GetSmallIcon());
					rewardItem.PlayShowRewardAnim();
					Vector val = Vector.Create();
					startPoint.Addition(FloroRanchDefine.FloroRanchPopupRewardOffset, val);
					rewardItem.PopupReward(startPoint, val, () =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_002a: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.ContinueWith(rewardItem.PlayHideRewardAnim(), (Action)(() =>
						{
							floroRanchPopupRewardPanel.RecycleRewardItem(rewardItem);
						}));
					});
					float popupRewardWaitTime = FloroRanchGamePlayModel.Instance.GetPopupRewardWaitTime();
					UniTask val2 = FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Wait((float)(int)popupRewardWaitTime, (Stat)null);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSalaryReward_003Ed__23>(ref val3, ref this);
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

	private Vector? CoinTargetPos;

	private readonly HashSet<FloroRanchPopupRewardItem> RewardItemSet = new HashSet<FloroRanchPopupRewardItem>();

	private readonly List<FloroRanchPopupRewardItem> RewardItemPool = new List<FloroRanchPopupRewardItem>();

	private TimerHandle? TimerHandle;

	private UCurveFloat LerpCurve;

	private UUIItem? TemplateRewardItem;

	private Action<long> CoinChangeCallBack;

	private Action<long> DiamondChangeCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TemplateRewardItem = GetItem(1);
		TemplateRewardItem.SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		TimerHandle = FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	private void OnTick(float deltaTime)
	{
		foreach (FloroRanchPopupRewardItem item in RewardItemSet)
		{
			item.Tick(deltaTime);
		}
	}

	protected override void OnBeforeHide()
	{
		if (TimerHandle != null)
		{
			FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	[AsyncStateMachine(typeof(_003CGetRewardItem_003Ed__15))]
	private UniTask<FloroRanchPopupRewardItem> GetRewardItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetRewardItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FloroRanchPopupRewardItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetRewardItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecycleRewardItem(FloroRanchPopupRewardItem item)
	{
		RewardItemSet.Remove(item);
		RewardItemPool.Add(item);
	}

	public void BindCoinTargetPos(FVector vector)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CoinTargetPos = Vector.Create((double)vector.X, (double)vector.Y, (double)vector.Z);
	}

	public void BindCoinChangeCallBack(Action<long> callback)
	{
		CoinChangeCallBack = callback;
	}

	public void BindDiamondChangeCallBack(Action<long> callback)
	{
		DiamondChangeCallBack = callback;
	}

	[AsyncStateMachine(typeof(_003CShowPopupReward_003Ed__20))]
	public UniTask ShowPopupReward(FloroRanchUiItemBase item, EFloroRanchPopupRewardType rewardType, long count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPopupReward_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.rewardType = rewardType;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPopupReward_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowCoinReward_003Ed__21))]
	private UniTask ShowCoinReward(Vector startPoint, FloroRanchPopupRewardItem rewardItem, long count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCoinReward_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.startPoint = startPoint;
		obj.rewardItem = rewardItem;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCoinReward_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowDiamondReward_003Ed__22))]
	private UniTask ShowDiamondReward(Vector startPoint, FloroRanchPopupRewardItem rewardItem, long count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowDiamondReward_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.startPoint = startPoint;
		obj.rewardItem = rewardItem;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowDiamondReward_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowSalaryReward_003Ed__23))]
	private UniTask ShowSalaryReward(Vector startPoint, FloroRanchPopupRewardItem rewardItem, long count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowSalaryReward_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.startPoint = startPoint;
		obj.rewardItem = rewardItem;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowSalaryReward_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
