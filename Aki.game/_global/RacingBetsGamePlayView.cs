using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsGamePlayView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	private class EComponent
	{
		public const int DangoPanel = 0;

		public const int DangoItem = 1;

		public const int BulletScreenToggle = 2;

		public const int TextBulletScreenButton = 3;

		public const int IconBulletScreenButton = 4;

		public const int IconBulletScreenPanel = 5;

		public const int CloseButton = 6;

		public const int DangoSkillButton = 7;

		public const int TextBulletScreenPanel = 8;

		public const int DangoTextBulletToggle = 9;

		public const int TextBulletToggle = 10;

		public const int TextBulletScrollView = 11;

		public const int IconBulletScrollView = 12;

		public const int DicePanel = 13;

		public const int BulletScreenShowPanel = 14;

		public const int DiceTexture = 15;

		public const int DicePanelRoot = 16;

		public const int DiceLayout = 17;

		public const int DangoOrderPanel = 18;

		public const int MaskPanel = 19;

		public const int RoundText = 20;

		public const int DangoOrderLayout = 21;

		public const int SpeedButton = 22;

		public const int SpeedText = 23;

		public const int DangoOrderItem1 = 24;

		public const int DangoOrderItem2 = 25;

		public const int DangoOrderItem3 = 26;

		public const int DangoOrderItem4 = 27;

		public const int DangoOrderItem5 = 28;

		public const int DangoOrderItem6 = 29;

		public const int DangoOrderItem7 = 30;

		public const int BulletScreenCloseButton = 31;

		public const int BulletScreenSettingButton = 32;

		public const int BulletScreenSettingPanel = 33;

		public const int BulletScreenAlphaText = 34;

		public const int BulletScreenAlphaSlider = 35;

		public const int FullBulletScreenToggle = 36;

		public const int HalfBulletScreenToggle = 37;

		public const int DangoDiceItem1 = 38;

		public const int DangoDiceItem2 = 39;

		public const int DangoDiceItem3 = 40;

		public const int DangoDiceItem4 = 41;

		public const int DangoDiceItem5 = 42;

		public const int DangoDiceItem6 = 43;

		public const int DangoDiceItem7 = 44;

		public const int LiveSprite = 45;

		public const int DetailButton = 46;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRacingBetsDangoDiceList_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsGamePlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsGamePlayView racingBetsGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 7; i++)
					{
						UUIItem item = racingBetsGamePlayView.GetItem(38 + i);
						RacingBetsDangoDiceItem racingBetsDangoDiceItem = new RacingBetsDangoDiceItem();
						list.Add(racingBetsDangoDiceItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
						racingBetsGamePlayView.DangoDiceItemList.Add(racingBetsDangoDiceItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRacingBetsDangoDiceList_003Ed__24>(ref val2, ref this);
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
	private struct _003CInitRacingBetsOrderList_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsGamePlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsGamePlayView racingBetsGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 7; i++)
					{
						UUIItem item = racingBetsGamePlayView.GetItem(24 + i);
						RacingBetsDangoOrderItem racingBetsDangoOrderItem = new RacingBetsDangoOrderItem();
						list.Add(racingBetsDangoOrderItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
						racingBetsGamePlayView.DangoOrderItemList.Add(racingBetsDangoOrderItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRacingBetsOrderList_003Ed__23>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsGamePlayView _003C_003E4__this;

		private List<UniTask> _003CpromiseList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsGamePlayView racingBetsGamePlayView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<RacingBetsBulletScreen> racingBetsBulletScreen;
				List<RacingBetsBulletScreen> racingBetsBulletScreen2;
				switch (num)
				{
				default:
					_003CpromiseList_003E5__2 = new List<UniTask>();
					racingBetsGamePlayView.DungeonDangoSortList = RacingBetsModel.Instance.GetDungeonRankDangoList();
					racingBetsGamePlayView.DangoRankPanel = new RacingBetsDangoRankPanel();
					val2 = racingBetsGamePlayView.DangoRankPanel.CreateThenShowByActorAsync(((UActorComponent)racingBetsGamePlayView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00b4;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0123:
					val.GetResult();
					racingBetsGamePlayView.IconBulletScroll = new GenericScrollViewNew<RacingBetsIconBulletScreenItem, RacingBetsBulletScreen>(racingBetsGamePlayView.GetScrollViewWithScrollbar(12), racingBetsGamePlayView.CreateIconBulletItem);
					racingBetsBulletScreen = RacingBetsModel.Instance.GetRacingBetsBulletScreen(ERacingBetsBulletScreenType.Icon);
					_003CpromiseList_003E5__2.Add(racingBetsGamePlayView.IconBulletScroll.RefreshByDataAsync(racingBetsBulletScreen));
					racingBetsGamePlayView.TextBulletScroll = new GenericScrollViewNew<RacingBetsTextBulletScreenItem, RacingBetsBulletScreen>(racingBetsGamePlayView.GetScrollViewWithScrollbar(11), racingBetsGamePlayView.CreateTextBulletItem);
					racingBetsBulletScreen2 = RacingBetsModel.Instance.GetRacingBetsBulletScreen(ERacingBetsBulletScreenType.DangoText);
					_003CpromiseList_003E5__2.Add(racingBetsGamePlayView.TextBulletScroll.RefreshByDataAsync(racingBetsBulletScreen2));
					racingBetsGamePlayView.BulletScreenMovePanel = new RacingBetsBulletScreenPanel();
					_003CpromiseList_003E5__2.Add(racingBetsGamePlayView.BulletScreenMovePanel.CreateThenShowByActorAsync(((UActorComponent)racingBetsGamePlayView.GetItem(14)).GetOwner()));
					_003CpromiseList_003E5__2.Add(racingBetsGamePlayView.InitRacingBetsOrderList());
					_003CpromiseList_003E5__2.Add(racingBetsGamePlayView.InitRacingBetsDangoDiceList());
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003CpromiseList_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
					break;
					IL_00b4:
					val.GetResult();
					val2 = racingBetsGamePlayView.DangoRankPanel.InitAsync(racingBetsGamePlayView.DungeonDangoSortList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0123;
				}
				val.GetResult();
				racingBetsGamePlayView.BulletScreenSendInterval = ConfigCommonParamById.GetIntConfig("DangoRaceBulletChatCoolDown").GetValueOrDefault();
				IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("DangoRaceReplaySpeed");
				racingBetsGamePlayView.ReplaySpeedList = new List<float>();
				if (intArrayConfig != null)
				{
					IEnumerator<int> enumerator = intArrayConfig.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							racingBetsGamePlayView.ReplaySpeedList.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
				}
				racingBetsGamePlayView.InitBulletScreen();
				racingBetsGamePlayView.RefreshUi();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpromiseList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpromiseList_003E5__2 = null;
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
	private struct _003CPlayDiceAnim_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsGamePlayView _003C_003E4__this;

		public CustomPromise promise;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsGamePlayView racingBetsGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						racingBetsGamePlayView.PlaySequenceAsync("DiceAnim", blockClick: false, playReverse: false, Time.Instance.TimeDilation),
						racingBetsGamePlayView.PlaySequenceAsync("OrderOutA", blockClick: false, playReverse: false, Time.Instance.TimeDilation)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDiceAnim_003Ed__42>(ref val2, ref this);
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
				promise.SetResult();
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
	private struct _003CRefreshDangoOrder_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsGamePlayView _003C_003E4__this;

		public int round;

		public IReadOnlyList<DangoIdToDiceNum> dangoOrderList;

		public CustomPromise promise;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsGamePlayView racingBetsGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsGamePlayView.GetText(20).SetText(round.ToString().PadLeft(2, '0'), true);
					racingBetsGamePlayView.RefreshDangoOrderList(dangoOrderList);
					racingBetsGamePlayView.GetItem(18).SetUIActive(true);
					UniTask val = racingBetsGamePlayView.PlaySequenceAsync("OrderInA", blockClick: false, playReverse: false, Time.Instance.TimeDilation);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDangoOrder_003Ed__40>(ref val2, ref this);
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
				racingBetsGamePlayView.GetItem(18).SetUIActive(false);
				racingBetsGamePlayView.RefreshDangoDiceList(dangoOrderList);
				promise.SetResult();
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
	private struct _003CRefreshDangoRank_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsGamePlayView _003C_003E4__this;

		public CustomPromise promise;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsGamePlayView racingBetsGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = racingBetsGamePlayView.DangoRankPanel.RefreshRankItemAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDangoRank_003Ed__45>(ref val2, ref this);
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
				promise.SetResult();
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

	private const int DANGO_ORDER_ITEM_START_INDEX = 24;

	private const int DANGO_ORDER_ITEM_COUNT = 7;

	private const int DANGO_DICE_ITEM_START_INDEX = 38;

	private const int DANGO_DICE_ITEM_COUNT = 7;

	private bool ShowIconBulletScreenPanel;

	private bool ShowTextBulletScreenPanel;

	private bool ShowBulletScreenSettingPanel;

	private int BulletScreenSendInterval;

	private long NextBulletScreenAvailableSendTime;

	private int CurReplaySpeedIndex;

	private bool IsPrepareLeave;

	private List<float> ReplaySpeedList = new List<float>();

	private RacingBetsBulletScreenPanel BulletScreenMovePanel;

	private List<RacingBetsDungeonDangoInfo> DungeonDangoSortList = new List<RacingBetsDungeonDangoInfo>();

	private RacingBetsDangoRankPanel DangoRankPanel;

	private GenericScrollViewNew<RacingBetsIconBulletScreenItem, RacingBetsBulletScreen> IconBulletScroll;

	private GenericScrollViewNew<RacingBetsTextBulletScreenItem, RacingBetsBulletScreen> TextBulletScroll;

	private readonly List<RacingBetsDangoOrderItem> DangoOrderItemList = new List<RacingBetsDangoOrderItem>();

	private readonly List<RacingBetsDangoDiceItem> DangoDiceItemList = new List<RacingBetsDangoDiceItem>();

	protected override void OnRegisterComponent()
	{
		int num = 47;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (12, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (32, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIText));
		num2++;
		span[num2] = (35, typeof(UUISliderComponent));
		num2++;
		span[num2] = (36, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (37, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIItem));
		num2++;
		span[num2] = (43, typeof(UUIItem));
		num2++;
		span[num2] = (44, typeof(UUIItem));
		num2++;
		span[num2] = (45, typeof(UUISprite));
		num2++;
		span[num2] = (46, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 14;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickBulletScreenToggle));
		num++;
		span2[num] = (3, new Action(OnClickTextBulletScreenButton));
		num++;
		span2[num] = (4, new Action(OnClickIconBulletScreenButton));
		num++;
		span2[num] = (6, new Action(OnClickCloseButton));
		num++;
		span2[num] = (7, new Action(OnClickDangoSkillButton));
		num++;
		span2[num] = (9, new Action<EToggleState>(OnClickDangoTextBulletToggle));
		num++;
		span2[num] = (10, new Action<EToggleState>(OnClickTextBulletToggle));
		num++;
		span2[num] = (22, new Action(OnClickSpeedButton));
		num++;
		span2[num] = (31, new Action(OnClickBulletScreenCloseButton));
		num++;
		span2[num] = (32, new Action(OnClickBulletScreenSettingButton));
		num++;
		span2[num] = (35, new Action<float>(OnBulletScreenAlphaSliderValueChanged));
		num++;
		span2[num] = (36, new Action<EToggleState>(OnClickFullBulletScreenToggle));
		num++;
		span2[num] = (37, new Action<EToggleState>(OnClickHalfBulletScreenToggle));
		num++;
		span2[num] = (46, new Action(OnClickDetailButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRacingBetsOrderList_003Ed__23))]
	private UniTask InitRacingBetsOrderList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRacingBetsOrderList_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRacingBetsOrderList_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRacingBetsDangoDiceList_003Ed__24))]
	private UniTask InitRacingBetsDangoDiceList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRacingBetsDangoDiceList_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRacingBetsDangoDiceList_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitBulletScreen()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ShowIconBulletScreenPanel = false;
		ShowTextBulletScreenPanel = false;
		ShowBulletScreenSettingPanel = false;
		GetItem(5).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(33).SetUIActive(false);
		((ULGUIBehaviour)GetButton(31)).RootUIComp.Get().SetUIActive(false);
		int racingBetsBulletScreenAlpha = RacingBetsModel.Instance.GetRacingBetsBulletScreenAlpha();
		UUISliderComponent? slider = GetSlider(35);
		slider.MaxValue = 100f;
		slider.MinValue = 10f;
		slider.Value = racingBetsBulletScreenAlpha;
		BulletScreenMovePanel.GetRootItem().SetAlpha((float)racingBetsBulletScreenAlpha / 100f);
		int racingBetsBulletScreenShowType = RacingBetsModel.Instance.GetRacingBetsBulletScreenShowType();
		bool flag = racingBetsBulletScreenShowType == 2;
		UUIExtendToggle? extendToggle = GetExtendToggle(36);
		UUIExtendToggle extendToggle2 = GetExtendToggle(37);
		extendToggle.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
		extendToggle.bLockStateOnSelect = true;
		extendToggle2.SetToggleStateForce((EToggleState)(!flag), false, false, false);
		extendToggle2.bLockStateOnSelect = true;
		BulletScreenMovePanel.SetBulletScreenShowType((ERacingBetsBulletScreenShowType)racingBetsBulletScreenShowType);
		GetText(34).SetText($"{racingBetsBulletScreenAlpha}%", true);
	}

	private void RefreshUi()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		bool isReplayDungeon = RacingBetsModel.Instance.IsReplayDungeon;
		GetItem(13).SetUIActive(false);
		GetExtendToggle(9).SetToggleStateForce((EToggleState)1, false, false, false);
		GetExtendToggle(10).SetToggleStateForce((EToggleState)0, false, false, false);
		ShowIconBulletScreenPanel = false;
		ShowTextBulletScreenPanel = false;
		GetItem(5).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		((ULGUIBehaviour)GetButton(22)).RootUIComp.Get().SetUIActive(isReplayDungeon);
		UUISprite spriteComponent = GetSprite(45);
		((UUIItem)spriteComponent).SetUIActive(false);
		string resourceId = (isReplayDungeon ? "SP_RaceScheduleTitleBgRec" : "SP_RaceScheduleTitleBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, spriteComponent, setSize: false, null, (bool success) =>
		{
			((UUIItem)spriteComponent).SetUIActive(success);
		});
		if (isReplayDungeon)
		{
			float num = ReplaySpeedList[CurReplaySpeedIndex];
			UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, num);
			GetText(23).SetText($"×{num:F1}", true);
		}
	}

	private void RefreshDangoOrderList(IReadOnlyList<DangoIdToDiceNum> dangoOrderList)
	{
		for (int i = 0; i < dangoOrderList.Count; i++)
		{
			DangoOrderItemList[i].Refresh(dangoOrderList[i], isSelected: false, i);
			DangoOrderItemList[i].SetActive(visibility: true);
		}
		if (DangoOrderItemList.Count > dangoOrderList.Count)
		{
			for (int j = dangoOrderList.Count; j < DangoOrderItemList.Count; j++)
			{
				DangoOrderItemList[j].SetActive(visibility: false);
			}
		}
	}

	private void RefreshDangoDiceList(IReadOnlyList<DangoIdToDiceNum> dangoDiceList)
	{
		for (int i = 0; i < dangoDiceList.Count; i++)
		{
			DangoDiceItemList[i].Refresh(dangoDiceList[i], isSelected: false, i);
			DangoDiceItemList[i].SetActive(visibility: true);
		}
		if (DangoDiceItemList.Count > dangoDiceList.Count)
		{
			for (int j = dangoDiceList.Count; j < DangoDiceItemList.Count; j++)
			{
				DangoDiceItemList[j].SetActive(visibility: false);
			}
		}
	}

	private void RefreshDangoSettingPanel(bool isShow)
	{
		if (ShowBulletScreenSettingPanel == isShow)
		{
			return;
		}
		ShowBulletScreenSettingPanel = isShow;
		if (isShow)
		{
			if (UiViewSequence.HasSequenceNameInPlaying("FuncHide03"))
			{
				UiViewSequence.StopSequenceByKey("FuncHide03");
			}
			PlaySequence("FuncShow03");
		}
		else
		{
			if (UiViewSequence.HasSequenceNameInPlaying("FuncShow03"))
			{
				UiViewSequence.StopSequenceByKey("FuncShow03");
			}
			PlaySequence("FuncHide03");
		}
	}

	private void RefreshTextBulletScreenPanel(bool isShow)
	{
		if (ShowTextBulletScreenPanel == isShow)
		{
			return;
		}
		ShowTextBulletScreenPanel = isShow;
		if (isShow)
		{
			if (UiViewSequence.HasSequenceNameInPlaying("FuncHide02"))
			{
				UiViewSequence.StopSequenceByKey("FuncHide02");
			}
			PlaySequence("FuncShow02");
		}
		else
		{
			if (UiViewSequence.HasSequenceNameInPlaying("FuncShow02"))
			{
				UiViewSequence.StopSequenceByKey("FuncShow02");
			}
			PlaySequence("FuncHide02");
		}
	}

	private void RefreshIconBulletScreenPanel(bool isShow)
	{
		if (ShowIconBulletScreenPanel == isShow)
		{
			return;
		}
		ShowIconBulletScreenPanel = isShow;
		if (isShow)
		{
			if (UiViewSequence.HasSequenceNameInPlaying("FuncHide01"))
			{
				UiViewSequence.StopSequenceByKey("FuncHide01");
			}
			PlaySequence("FuncShow01");
		}
		else
		{
			if (UiViewSequence.HasSequenceNameInPlaying("FuncShow01"))
			{
				UiViewSequence.StopSequenceByKey("FuncShow01");
			}
			PlaySequence("FuncHide01");
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PushCameraHandleByOpenView(viewName, viewId);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsDiceAnim, (Delegate)new Action<int, CustomPromise>(OnRacingBetsDiceAnim));
		EventSystem.Instance.Add<int, IReadOnlyList<DangoIdToDiceNum>, CustomPromise>(EEventName.OnRacingBetsDangoOrderRefresh, OnRacingBetsDangoOrderRefresh);
		EventSystem.Instance.Add<IReadOnlyList<int>, bool>(EEventName.OnRacingBetsPushBulletScreen, OnRacingBetsPushBulletScreen);
		EventSystem.Instance.Add<CustomPromise>(EEventName.OnRacingBetsDungeonDangoRankChange, OnRacingBetsDungeonDangoRankChange);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDiceAnim, (Delegate)new Action<int, CustomPromise>(OnRacingBetsDiceAnim));
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDangoOrderRefresh, (Delegate)new Action<int, IReadOnlyList<DangoIdToDiceNum>, CustomPromise>(OnRacingBetsDangoOrderRefresh));
		EventSystem.Instance.Remove(EEventName.OnRacingBetsPushBulletScreen, (Delegate)new Action<IReadOnlyList<int>, bool>(OnRacingBetsPushBulletScreen));
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDungeonDangoRankChange, (Delegate)new Action<CustomPromise>(OnRacingBetsDungeonDangoRankChange));
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.DeepCopyCamera(CameraController.Instance.MainModel.FreeCamera.DisplayComponent.CameraActor);
		CameraController.Instance.SetViewTarget((AActor?)(object)UiCameraModel.Instance.UiCamera?.GetCameraActor(), "RacingBetsGamePlayView", 0f, (EViewTargetBlendFunction)0);
		UiCameraController.Instance.PopCameraHandleByCloseView(viewName, nextViewName, closeViewId, operationType);
	}

	protected override void OnBeforeDestroy()
	{
		UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, 1f);
	}

	private RacingBetsIconBulletScreenItem CreateIconBulletItem()
	{
		RacingBetsIconBulletScreenItem racingBetsIconBulletScreenItem = new RacingBetsIconBulletScreenItem();
		racingBetsIconBulletScreenItem.BindClickBulletScreenCallBack(OnClickBulletScreenItem);
		return racingBetsIconBulletScreenItem;
	}

	private RacingBetsTextBulletScreenItem CreateTextBulletItem()
	{
		RacingBetsTextBulletScreenItem racingBetsTextBulletScreenItem = new RacingBetsTextBulletScreenItem();
		racingBetsTextBulletScreenItem.BindClickBulletScreenCallBack(OnClickBulletScreenItem);
		return racingBetsTextBulletScreenItem;
	}

	private void OnRacingBetsDangoOrderRefresh(int round, IReadOnlyList<DangoIdToDiceNum> dangoOrderList, CustomPromise promise)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshDangoOrder(round, dangoOrderList, promise));
	}

	[AsyncStateMachine(typeof(_003CRefreshDangoOrder_003Ed__40))]
	private UniTask RefreshDangoOrder(int round, IReadOnlyList<DangoIdToDiceNum> dangoOrderList, CustomPromise promise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDangoOrder_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.round = round;
		obj.dangoOrderList = dangoOrderList;
		obj.promise = promise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDangoOrder_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRacingBetsDiceAnim(int diceCount, CustomPromise promise)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayDiceAnim(diceCount, promise));
	}

	[AsyncStateMachine(typeof(_003CPlayDiceAnim_003Ed__42))]
	private UniTask PlayDiceAnim(int diceCount, CustomPromise promise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDiceAnim_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.promise = promise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDiceAnim_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRacingBetsPushBulletScreen(IReadOnlyList<int> bulletList, bool isSelf)
	{
		BulletScreenMovePanel.PushBulletScreen(bulletList, isSelf);
	}

	private void OnRacingBetsDungeonDangoRankChange(CustomPromise promise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshDangoRank(promise));
	}

	[AsyncStateMachine(typeof(_003CRefreshDangoRank_003Ed__45))]
	private UniTask RefreshDangoRank(CustomPromise promise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDangoRank_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.promise = promise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDangoRank_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (handleData.GetViewName() == EUiViewName.RacingBetsGamePlayView)
		{
			InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
			int gameplayMode = value.GameplayMode;
			Nullable gameplayModeConfig = InstanceDungeonConfig.Instance.GetGameplayModeConfig(gameplayMode);
			if (gameplayModeConfig.HasValue)
			{
				FreeCameraLogicComponent? logicComponent = CameraController.Instance.MainModel.FreeCamera.LogicComponent;
				InstanceGameplayMode value2 = gameplayModeConfig.Value;
				logicComponent.InitConfig(ToFloatArray(value2.GetCameraParamsArray()));
			}
			UiCameraController.Instance.ExitUiCameraMode();
		}
	}

	private void OnClickBulletScreenToggle(EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		BulletScreenMovePanel.SetActive((int)state != 1);
	}

	private void OnClickTextBulletScreenButton()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !ShowTextBulletScreenPanel;
		((ULGUIBehaviour)GetButton(31)).RootUIComp.Get().SetUIActive(flag);
		RefreshTextBulletScreenPanel(flag);
		RefreshDangoSettingPanel(isShow: false);
		RefreshIconBulletScreenPanel(isShow: false);
	}

	private void OnClickIconBulletScreenButton()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !ShowIconBulletScreenPanel;
		((ULGUIBehaviour)GetButton(31)).RootUIComp.Get().SetUIActive(flag);
		RefreshIconBulletScreenPanel(flag);
		RefreshDangoSettingPanel(isShow: false);
		RefreshTextBulletScreenPanel(isShow: false);
	}

	private void OnClickDangoTextBulletToggle(EToggleState state)
	{
		GetExtendToggle(9).SetToggleStateForce((EToggleState)1, false, false, false);
		GetExtendToggle(10).SetToggleStateForce((EToggleState)0, false, false, false);
		List<RacingBetsBulletScreen> racingBetsBulletScreen = RacingBetsModel.Instance.GetRacingBetsBulletScreen(ERacingBetsBulletScreenType.DangoText);
		TextBulletScroll.RefreshByData(racingBetsBulletScreen);
	}

	private void OnClickTextBulletToggle(EToggleState state)
	{
		GetExtendToggle(9).SetToggleStateForce((EToggleState)0, false, false, false);
		GetExtendToggle(10).SetToggleStateForce((EToggleState)1, false, false, false);
		List<RacingBetsBulletScreen> racingBetsBulletScreen = RacingBetsModel.Instance.GetRacingBetsBulletScreen(ERacingBetsBulletScreenType.Text);
		TextBulletScroll.RefreshByData(racingBetsBulletScreen);
	}

	private void OnClickSpeedButton()
	{
		CurReplaySpeedIndex = (CurReplaySpeedIndex + 1) % ReplaySpeedList.Count;
		float num = ReplaySpeedList[CurReplaySpeedIndex];
		UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, num);
		GetText(23).SetText($"×{num:F1}", true);
	}

	private void OnClickBulletScreenCloseButton()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		RefreshDangoSettingPanel(isShow: false);
		RefreshTextBulletScreenPanel(isShow: false);
		RefreshIconBulletScreenPanel(isShow: false);
		((ULGUIBehaviour)GetButton(31)).RootUIComp.Get().SetUIActive(false);
	}

	private void OnBulletScreenAlphaSliderValueChanged(float value)
	{
		int num = (int)Math.Floor(value);
		RacingBetsModel.Instance.SetRacingBetsBulletScreenAlpha(num);
		GetText(34).SetText($"{num}%", true);
		BulletScreenMovePanel.GetRootItem().SetAlpha((float)num / 100f);
	}

	private void OnClickBulletScreenSettingButton()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !ShowBulletScreenSettingPanel;
		((ULGUIBehaviour)GetButton(31)).RootUIComp.Get().SetUIActive(flag);
		RefreshDangoSettingPanel(flag);
		RefreshTextBulletScreenPanel(isShow: false);
		RefreshIconBulletScreenPanel(isShow: false);
	}

	private void OnClickFullBulletScreenToggle(EToggleState state)
	{
		RacingBetsModel.Instance.SetRacingBetsBulletScreenShowType(2);
		BulletScreenMovePanel.SetBulletScreenShowType(ERacingBetsBulletScreenShowType.Full);
		GetExtendToggle(37).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	private void OnClickHalfBulletScreenToggle(EToggleState state)
	{
		RacingBetsModel.Instance.SetRacingBetsBulletScreenShowType(1);
		BulletScreenMovePanel.SetBulletScreenShowType(ERacingBetsBulletScreenShowType.Half);
		GetExtendToggle(36).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	private void OnClickCloseButton()
	{
		if (IsPrepareLeave)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Dango_InGame_ExitError");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RacingBetsExitDungeonConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			RacingBetsModel.Instance.RacingBetsAbortDungeon();
			IsPrepareLeave = true;
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickDetailButton()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int id = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurLegMatchData().Id;
		RacingBetsLegMatches value = RacingBetsConfig.Instance.GetRacingBetsLegMatches(id).Value;
		List<int> param = new List<int>(value.GetShowOrganListArray());
		UiManager.Instance.OpenView(EUiViewName.RacingBetsDangoTerrainView, param);
	}

	private void OnClickDangoSkillButton()
	{
		RacingBetsDangoSkillViewParam param = new RacingBetsDangoSkillViewParam
		{
			DangoList = DungeonDangoSortList
		};
		UiManager.Instance.OpenView(EUiViewName.RacingBetsDangoSkillView, param);
	}

	private void OnClickBulletScreenItem(RacingBetsBulletScreen data)
	{
		if (NextBulletScreenAvailableSendTime > (long)TimeUtil.Instance.GetServerTimeStamp())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Dango_BulletChat_SendError");
			return;
		}
		NextBulletScreenAvailableSendTime = (long)TimeUtil.Instance.GetServerTimeStamp() + BulletScreenSendInterval;
		RacingBetsController.Instance.RacingBetsBulletScreenRequest(data.Id);
	}

	private static float[] ToFloatArray(int[] intArray)
	{
		float[] array = new float[intArray.Length];
		for (int i = 0; i < intArray.Length; i++)
		{
			array[i] = intArray[i];
		}
		return array;
	}
}
