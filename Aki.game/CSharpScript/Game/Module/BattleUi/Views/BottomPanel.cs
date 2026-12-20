using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BottomPanel : BattleChildViewPanel
{
	private enum EChildType
	{
		RoleStateItem,
		ConcertoResponseItem,
		SpecialEnergyItem,
		RoleBuffItem,
		PhantomContainerItem,
		RoleTopBuffItem,
		MoraleTempExpItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBossBuffNumItem_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<BossBuffNumItem> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<BossBuffNumItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				if (bottomPanel.BossBuffNumItem == null && !bottomPanel.IsLoadingBossBuffNumView)
				{
					UUIItem item = bottomPanel.GetItem(6);
					if (item != null)
					{
						bottomPanel.IsLoadingBossBuffNumView = true;
						val = bottomPanel.NewDynamicChildViewByResourceId<BossBuffNumItem>(item, "UiItem_BossBuffNum").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BossBuffNumItem>, _003CCreateBossBuffNumItem_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
				}
				goto end_IL_000e;
				IL_00a0:
				BossBuffNumItem result = val.GetResult();
				bottomPanel.BossBuffNumItem = result;
				bottomPanel.IsLoadingBossBuffNumView = false;
				if (bottomPanel.BossBuffNumItem == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "BottomPanel.CreateBossBuffNumItem: 异步创建失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					bottomPanel.BossBuffNumItem.SetBuffFinder(bottomPanel.GetBuffByHandleId);
					List<(int, int, EBossBuffNumMode, bool)>.Enumerator enumerator = bottomPanel.PendingBossBuffCues.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(int, int, EBossBuffNumMode, bool) current = enumerator.Current;
							bottomPanel.BossBuffNumItem.OnCueChanged(current.Item1, current.Item2, current.Item3, current.Item4);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					bottomPanel.PendingBossBuffCues.Clear();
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
	private struct _003CInitializeAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						bottomPanel.NewRoleStateViewAsync(),
						bottomPanel.NewRoleBuffViewAsync(),
						bottomPanel.NewElementBallItemAsync(),
						bottomPanel.NewSpecialEnergyBarAsync(),
						bottomPanel.NewRoleTopBuffViewAsync(),
						bottomPanel.NewHonamiStoryViewAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__19>(ref val2, ref this);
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
				BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
				bottomPanel.RoleStateView.Refresh(curRoleData);
				bottomPanel.ConcertoResponseItem.Refresh(curRoleData);
				bottomPanel.SpecialEnergyBarContainer.OnChangeRole(curRoleData);
				bottomPanel.RefreshBuffView(curRoleData);
				bool flag = FishingController.Instance.IsInFishingShip();
				bottomPanel.SetRoleViewVisible(2, !flag);
				bottomPanel.SetFishingStateViewActive(flag);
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
	private struct _003CNewElementBallItemAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<ConcertoResponseItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<ConcertoResponseItem> val;
				if (num != 0)
				{
					UUIItem item = bottomPanel.GetItem(1);
					val = bottomPanel.NewStaticChildViewAsync<ConcertoResponseItem>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ConcertoResponseItem>, _003CNewElementBallItemAsync_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ConcertoResponseItem result = val.GetResult();
				bottomPanel.ConcertoResponseItem = result;
				bottomPanel.ConcertoResponseItem.ShowBattleVisibleChildView();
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
	private struct _003CNewFlagChallengeTempExpViewAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<FlagChallengeTempExpView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<FlagChallengeTempExpView> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				if (bottomPanel.FlagChallengeTempExpView == null && !bottomPanel.IsLoadingFlagChallengeView)
				{
					UUIItem item = bottomPanel.GetItem(6);
					bottomPanel.IsLoadingFlagChallengeView = true;
					val = bottomPanel.NewDynamicChildViewByResourceId<FlagChallengeTempExpView>(item, "UiItem_FlagChallengeFightBar").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FlagChallengeTempExpView>, _003CNewFlagChallengeTempExpViewAsync_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				FlagChallengeTempExpView result = val.GetResult();
				bottomPanel.FlagChallengeTempExpView = result;
				bottomPanel.IsLoadingFlagChallengeView = false;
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
	private struct _003CNewHonamiStoryViewAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private UUIItem _003CparentItem_003E5__2;

		private Awaiter<HonamiStoryView> _003C_003Eu__1;

		private Awaiter<HonamiStoryMainQuestView> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<HonamiStoryView> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				Awaiter<HonamiStoryMainQuestView> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012c;
				}
				if (HonamiStoryUtil.CheckInHonamiStoryDungeon())
				{
					_003CparentItem_003E5__2 = bottomPanel.GetItem(6);
					val = bottomPanel.NewDynamicChildViewByResourceId<HonamiStoryView>(_003CparentItem_003E5__2, "UiItem_HonamiStoryMainBar").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HonamiStoryView>, _003CNewHonamiStoryViewAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_012c:
				HonamiStoryMainQuestView result = val2.GetResult();
				bottomPanel.HonamiStoryMainQuestView = result;
				bottomPanel.HonamiStoryMainQuestView.ShowBattleVisibleChildView();
				goto end_IL_000e;
				IL_0096:
				HonamiStoryView result2 = val.GetResult();
				bottomPanel.HonamiStoryView = result2;
				bottomPanel.HonamiStoryView.ShowBattleVisibleChildView();
				if (!FunctionModel.Instance.IsOpen(10105))
				{
					val2 = bottomPanel.NewDynamicChildViewByResourceId<HonamiStoryMainQuestView>(_003CparentItem_003E5__2, "UiItem_HonamiStoryMainQuestBar").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HonamiStoryMainQuestView>, _003CNewHonamiStoryViewAsync_003Ed__30>(ref val2, ref this);
						return;
					}
					goto IL_012c;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CparentItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CparentItem_003E5__2 = null;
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
	private struct _003CNewMoraleTempExpViewAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<MoraleTempExpView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<MoraleTempExpView> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				if (bottomPanel.MoraleTempExpView == null && !bottomPanel.IsLoadingMoraleView)
				{
					UUIItem item = bottomPanel.GetItem(6);
					bottomPanel.IsLoadingMoraleView = true;
					val = bottomPanel.NewDynamicChildViewByResourceId<MoraleTempExpView>(item, "UiItem_MoraleFightBar").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MoraleTempExpView>, _003CNewMoraleTempExpViewAsync_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				MoraleTempExpView result = val.GetResult();
				bottomPanel.MoraleTempExpView = result;
				bottomPanel.IsLoadingMoraleView = false;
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
	private struct _003CNewRoleBuffViewAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<RoleBuffView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<RoleBuffView> val;
				if (num != 0)
				{
					UUIItem item = bottomPanel.GetItem(3);
					val = bottomPanel.NewStaticChildViewAsync<RoleBuffView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoleBuffView>, _003CNewRoleBuffViewAsync_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleBuffView result = val.GetResult();
				bottomPanel.RoleBuffView = result;
				bottomPanel.RoleBuffView.ShowBattleVisibleChildView();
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
	private struct _003CNewRoleStateViewAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<RoleStateView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<RoleStateView> val;
				if (num != 0)
				{
					UUIItem item = bottomPanel.GetItem(0);
					val = bottomPanel.NewStaticChildViewAsync<RoleStateView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoleStateView>, _003CNewRoleStateViewAsync_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleStateView result = val.GetResult();
				bottomPanel.RoleStateView = result;
				bottomPanel.RoleStateView.ShowBattleVisibleChildView();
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
	private struct _003CNewRoleTopBuffViewAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<RoleUniqueBuffView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<RoleUniqueBuffView> val;
				if (num != 0)
				{
					UUIItem item = bottomPanel.GetItem(5);
					val = bottomPanel.NewStaticChildViewAsync<RoleUniqueBuffView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoleUniqueBuffView>, _003CNewRoleTopBuffViewAsync_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleUniqueBuffView result = val.GetResult();
				bottomPanel.RoleUniqueBuffView = result;
				bottomPanel.RoleUniqueBuffView.ShowBattleVisibleChildView();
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
	private struct _003CNewSpecialEnergyBarAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BottomPanel _003C_003E4__this;

		private Awaiter<SpecialEnergyBarContainer?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BottomPanel bottomPanel = _003C_003E4__this;
			try
			{
				Awaiter<SpecialEnergyBarContainer> val;
				if (num != 0)
				{
					UUIItem item = bottomPanel.GetItem(2);
					val = bottomPanel.NewStaticChildViewAsync<SpecialEnergyBarContainer>(((UActorComponent)item).GetOwner(), bottomPanel.GetItem(4)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SpecialEnergyBarContainer>, _003CNewSpecialEnergyBarAsync_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SpecialEnergyBarContainer result = val.GetResult();
				bottomPanel.SpecialEnergyBarContainer = result;
				bottomPanel.SpecialEnergyBarContainer.ShowBattleVisibleChildView();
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

	private RoleStateView? RoleStateView;

	private RoleBuffView? RoleBuffView;

	private ConcertoResponseItem? ConcertoResponseItem;

	private SpecialEnergyBarContainer? SpecialEnergyBarContainer;

	private RoleUniqueBuffView? RoleUniqueBuffView;

	private FishingStateView? FishingStateView;

	private MoraleTempExpView? MoraleTempExpView;

	private FlagChallengeTempExpView? FlagChallengeTempExpView;

	private HonamiStoryView? HonamiStoryView;

	private HonamiStoryMainQuestView? HonamiStoryMainQuestView;

	private bool IsLoadingMoraleView;

	private bool IsLoadingFlagChallengeView;

	private BossBuffNumItem? BossBuffNumItem;

	private bool IsLoadingBossBuffNumView;

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject = Stat.Create("[BattleView]BottomPanelTick", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ChangeRoleStat = Stat.Create("[ChangeRole]BottomPanel", "", "");

	private readonly List<(int HandleId, int EntityId, EBossBuffNumMode Mode, bool IsAdd)> PendingBossBuffCues = new List<(int, int, EBossBuffNumMode, bool)>();

	protected override void OnStart()
	{
		UseRenderableOnStart();
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__19))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBuffView(BattleUiRoleData? roleData)
	{
		RoleBuffView.Refresh(roleData);
		RoleUniqueBuffView.Refresh(roleData);
	}

	private void OnSeamlessTravelRefresh()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		RefreshBuffView(curRoleData);
	}

	public override void Reset()
	{
		RoleStateView = null;
		ConcertoResponseItem = null;
		RoleBuffView = null;
		SpecialEnergyBarContainer = null;
		RoleUniqueBuffView = null;
		BossBuffNumItem = null;
		PendingBossBuffCues.Clear();
		SetFishingStateViewActive(bActive: false);
		base.Reset();
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		RoleStateView?.SetNiagaraActive(bActive: false);
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		RoleStateView?.Tick(delta);
		RoleBuffView?.Tick(delta);
		SpecialEnergyBarContainer?.Tick(delta);
		RoleUniqueBuffView?.Tick(delta);
		BossBuffNumItem?.Tick(delta);
	}

	[AsyncStateMachine(typeof(_003CNewRoleStateViewAsync_003Ed__25))]
	private UniTask NewRoleStateViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRoleStateViewAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRoleStateViewAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewElementBallItemAsync_003Ed__26))]
	private UniTask NewElementBallItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewElementBallItemAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewElementBallItemAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewRoleBuffViewAsync_003Ed__27))]
	private UniTask NewRoleBuffViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRoleBuffViewAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRoleBuffViewAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSpecialEnergyBarAsync_003Ed__28))]
	private UniTask NewSpecialEnergyBarAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSpecialEnergyBarAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSpecialEnergyBarAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewRoleTopBuffViewAsync_003Ed__29))]
	private UniTask NewRoleTopBuffViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRoleTopBuffViewAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRoleTopBuffViewAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewHonamiStoryViewAsync_003Ed__30))]
	private UniTask NewHonamiStoryViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewHonamiStoryViewAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewHonamiStoryViewAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRole);
		EventSystem.Instance.Add<bool>(EEventName.BattleUiEnergyBarVisible, OnEnergyBarVisibleChange);
		EventSystem.Instance.Add<Entity>(EEventName.BattleUiRemoveRoleData, OnRemoveEntity);
		EventSystem.Instance.Add(EEventName.CharOnBuffAddUITexture, (Delegate)new Action<int, GameplayCue, bool, int>(OnAddOrRemoveBuff));
		EventSystem.Instance.Add(EEventName.OnServerAttributeChange, (Delegate)new Action<int, AttributeChangedNotify>(OnServerAttributeChange));
		EventSystem.Instance.Add(EEventName.OnConcertoResponseOpen, (Delegate)new Action<bool>(OnConcertoResponseOpen));
		EventSystem.Instance.Add(EEventName.DriveFishingShipStateChanged, (Delegate)new Action<bool>(OnDriveFishingShipStateChanged));
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Add(EEventName.OnMoraleActiveChanged, (Delegate)new Action<bool>(OnMoraleActiveChanged));
		EventSystem.Instance.Add<bool>(EEventName.OnFlagChallengeDungeonActiveChanged, OnFlagChallengeDungeonActiveChanged);
		EventSystem.Instance.Add(EEventName.SeamlessTravelUIRefresh, (Action)OnSeamlessTravelRefresh);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChangedNextTick, (Delegate)new Action<int, int>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.BattleUiEnergyBarVisible, (Delegate)new Action<bool>(OnEnergyBarVisibleChange));
		EventSystem.Instance.Remove(EEventName.BattleUiRemoveRoleData, (Delegate)new Action<Entity>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.OnServerAttributeChange, (Delegate)new Action<int, AttributeChangedNotify>(OnServerAttributeChange));
		EventSystem.Instance.Remove(EEventName.CharOnBuffAddUITexture, (Delegate)new Action<int, GameplayCue, bool, int>(OnAddOrRemoveBuff));
		EventSystem.Instance.Remove(EEventName.OnConcertoResponseOpen, (Delegate)new Action<bool>(OnConcertoResponseOpen));
		EventSystem.Instance.Remove(EEventName.DriveFishingShipStateChanged, (Delegate)new Action<bool>(OnDriveFishingShipStateChanged));
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Remove(EEventName.OnMoraleActiveChanged, (Delegate)new Action<bool>(OnMoraleActiveChanged));
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeDungeonActiveChanged, (Delegate)new Action<bool>(OnFlagChallengeDungeonActiveChanged));
		EventSystem.Instance.Remove(EEventName.SeamlessTravelUIRefresh, (Action)OnSeamlessTravelRefresh);
	}

	private void OnConcertoResponseOpen(bool isOpen)
	{
		ConcertoResponseItem?.RefreshVisible();
	}

	private void OnChangeRole(int i, int i1)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData == null)
		{
			return;
		}
		if (curRoleData.IsPhantom())
		{
			RoleInfo value = curRoleData.RoleConfig.Value;
			if (value.SpecialEnergyBarId > 0 && curRoleData.MorphShowSpecialEnergyBar)
			{
				RoleStateView.Refresh(null);
				ConcertoResponseItem.Refresh(null);
				goto IL_0067;
			}
		}
		RoleStateView.Refresh(curRoleData);
		ConcertoResponseItem.Refresh(curRoleData);
		goto IL_0067;
		IL_0067:
		SpecialEnergyBarContainer.OnChangeRole(curRoleData.MorphShowSpecialEnergyBar ? curRoleData : null);
		RefreshBuffView(curRoleData);
	}

	private void OnEnergyBarVisibleChange(bool visible)
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			if (curRoleData.IsPhantom() && !visible)
			{
				RoleStateView.Refresh(null);
				ConcertoResponseItem.Refresh(null);
			}
			else
			{
				RoleStateView.Refresh(curRoleData);
				ConcertoResponseItem.Refresh(curRoleData);
			}
			SpecialEnergyBarContainer.OnChangeRole(visible ? curRoleData : null);
		}
	}

	private void OnRemoveEntity(Entity entity)
	{
		if (RoleStateView.GetEntityId() == ((ObjectBase)entity).Id)
		{
			RoleStateView.Refresh(null);
		}
		if (ConcertoResponseItem.GetEntityId() == ((ObjectBase)entity).Id)
		{
			ConcertoResponseItem.Refresh(null);
		}
		if (RoleBuffView.GetEntityId() == ((ObjectBase)entity).Id)
		{
			RefreshBuffView(null);
		}
		RoleUniqueBuffView.OnRemoveEntity(((ObjectBase)entity).Id);
		SpecialEnergyBarContainer.OnRemoveEntity(((ObjectBase)entity).Id);
	}

	private void OnServerAttributeChange(int entityId, AttributeChangedNotify attributeData)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid || attributeData == null || getCurrentEntity.Id != entityId)
		{
			return;
		}
		foreach (GameplayAttributeData attribute in attributeData.Attributes)
		{
			if (attribute.AttributeType == 3)
			{
				RoleStateView.RefreshHpAndShield(bPlayBarAnimation: true);
			}
		}
	}

	private void OnAddOrRemoveBuff(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (cue.CueType == 38)
		{
			OnBossBuffCueChanged(cue, isAdd, handleId, entityId);
		}
		else
		{
			if (RoleBuffView.GetEntityId() != entityId)
			{
				return;
			}
			if (cue.CueType == 24)
			{
				if (isAdd)
				{
					RoleUniqueBuffView.AddBuff(cue, handleId);
				}
				else
				{
					RoleUniqueBuffView.RemoveBuff(cue, handleId);
				}
			}
			else if (isAdd)
			{
				RoleBuffView.AddBuff(cue, handleId);
			}
			else
			{
				RoleBuffView.RemoveBuff(cue, handleId);
			}
		}
	}

	private void OnDriveFishingShipStateChanged(bool isDriving)
	{
		SetRoleViewVisible(2, !isDriving);
		SetFishingStateViewActive(isDriving);
	}

	private void OnBattleStateChanged(bool isInBattleState)
	{
		if (MoraleBattleModel.Instance.IsMoraleActive())
		{
			SetMoraleTempExpViewActive(isInBattleState);
		}
		if (FlagChallengeBattleModel.Instance.IsFlagChallengeBattleActive())
		{
			SetFlagChallengeTempExpViewActive(isInBattleState);
		}
	}

	private void OnMoraleActiveChanged(bool active)
	{
		if (!active)
		{
			SetMoraleTempExpViewActive(active: false);
		}
		else if (FormationDataController.Instance.GlobalIsInFight)
		{
			SetMoraleTempExpViewActive(active: true);
		}
	}

	private void OnFlagChallengeDungeonActiveChanged(bool active)
	{
		if (!active)
		{
			SetFlagChallengeTempExpViewActive(active: false);
		}
		else if (FormationDataController.Instance.GlobalIsInFight)
		{
			SetFlagChallengeTempExpViewActive(active: true);
		}
	}

	private void SetRoleViewVisible(int reason, bool bVisible)
	{
		RoleStateView?.SetVisible(reason, bVisible);
		ConcertoResponseItem?.SetVisible(reason, bVisible);
		RoleBuffView?.SetVisible(reason, bVisible);
		SpecialEnergyBarContainer?.SetVisible(reason, bVisible);
		RoleUniqueBuffView?.SetVisible(reason, bVisible);
	}

	private void SetFishingStateViewActive(bool bActive)
	{
		if (bActive)
		{
			if (FishingStateView == null)
			{
				FishingStateView = NewDynamicChildViewByResourceIdWithCallback<FishingStateView>(RootItem, "UiItem_NavigationFightHp");
			}
		}
		else if (FishingStateView != null)
		{
			FishingStateView.Destroy();
			FishingStateView = null;
		}
	}

	[AsyncStateMachine(typeof(_003CNewMoraleTempExpViewAsync_003Ed__45))]
	private UniTask NewMoraleTempExpViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMoraleTempExpViewAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMoraleTempExpViewAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetMoraleTempExpViewActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (active)
		{
			if (MoraleTempExpView == null)
			{
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(NewMoraleTempExpViewAsync(), (Action)(() =>
				{
					if (MoraleBattleModel.Instance.IsMoraleActive() && FormationDataController.Instance.GlobalIsInFight)
					{
						MoraleTempExpView?.ShowBattleVisibleChildView();
					}
				})));
			}
			else
			{
				MoraleTempExpView?.ShowBattleVisibleChildView();
			}
		}
		else
		{
			MoraleTempExpView?.HideBattleVisibleChildView();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "MoraleTempExp")
		{
			UUIItem val = MoraleTempExpView?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CNewFlagChallengeTempExpViewAsync_003Ed__48))]
	private UniTask NewFlagChallengeTempExpViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFlagChallengeTempExpViewAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFlagChallengeTempExpViewAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetFlagChallengeTempExpViewActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (active)
		{
			if (FlagChallengeTempExpView == null)
			{
				UniTaskExtensions.ContinueWith(NewFlagChallengeTempExpViewAsync(), (Action)(() =>
				{
					if (FlagChallengeBattleModel.Instance.IsFlagChallengeBattleActive() && FormationDataController.Instance.GlobalIsInFight)
					{
						FlagChallengeTempExpView?.ShowBattleVisibleChildView();
					}
				}));
			}
			else
			{
				FlagChallengeTempExpView?.ShowBattleVisibleChildView();
			}
		}
		else
		{
			FlagChallengeTempExpView?.HideBattleVisibleChildView();
		}
	}

	private void OnBossBuffCueChanged(GameplayCue cueConfig, bool isAdd, int handleId, int entityId)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!isAdd || ValidateFormationBuff(entityId, handleId))
		{
			EBossBuffNumMode eBossBuffNumMode = ((cueConfig.ParametersLength > 0 && cueConfig.Parameters(0) == "1") ? EBossBuffNumMode.PresenceMode : EBossBuffNumMode.StackMode);
			if (BossBuffNumItem != null)
			{
				BossBuffNumItem.OnCueChanged(handleId, entityId, eBossBuffNumMode, isAdd);
				return;
			}
			PendingBossBuffCues.Add((handleId, entityId, eBossBuffNumMode, isAdd));
			UniTaskExtensions.Forget(CreateBossBuffNumItem());
		}
	}

	[AsyncStateMachine(typeof(_003CCreateBossBuffNumItem_003Ed__52))]
	private UniTask CreateBossBuffNumItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBossBuffNumItem_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBossBuffNumItem_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private IActiveBuff? GetBuffByHandleId(int entityId, int handleId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById?.Entity == null)
		{
			return null;
		}
		IActiveBuff activeBuff = ((Entity)entityById.Entity).GetComponent<CharacterBuffComponent>()?.GetBuffByHandle(handleId);
		if (activeBuff == null)
		{
			activeBuff = ((Entity)entityById.Entity).GetComponent<RoleBuffComponent>()?.GetFormationBuffComp()?.GetBuffByHandle(handleId);
		}
		return activeBuff;
	}

	private bool ValidateFormationBuff(int entityId, int handleId)
	{
		IActiveBuff buffByHandleId = GetBuffByHandleId(entityId, handleId);
		if (buffByHandleId != null)
		{
			BuffDefinition config = buffByHandleId.Config;
			if (config == null || config.FormationPolicy != EBuffFormationPolicy.FormationBuff)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("buffId", $"{buffByHandleId.Id}");
				buffer[1] = ("formationPolicy", $"{buffByHandleId.Config?.FormationPolicy}");
				buffer[2] = ("handleId", $"{handleId}");
				buffer[3] = ("entityId", $"{entityId}");
				instance.Error((ELogModule)35, (ELogAuthor)103, "BottomPanel: BossBuffNum关联的buff不是编队buff，请检查buff配置", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		return true;
	}
}
