using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.RacingBets.View.Item.RacingBetsMatchTable;

public class RacingBetsEliminationMatchPanel : UiPanelBase
{
	private class EComponent
	{
		public const int ItemLine1 = 0;

		public const int ItemLine2 = 1;

		public const int ItemLine3 = 2;

		public const int ItemLine4 = 3;

		public const int ItemLine5 = 4;

		public const int ItemPos1 = 5;

		public const int ItemPos2 = 6;

		public const int ItemPos3 = 7;

		public const int ItemPos4 = 8;

		public const int ItemPos5 = 9;

		public const int ItemPos6 = 10;

		public const int ItemPos7 = 11;

		public const int ScrollView = 12;

		public const int Content = 13;

		public const int ItemLeftIcon = 14;

		public const int ItemRightIcon = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsEliminationMatchPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsEliminationMatchPanel racingBetsEliminationMatchPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsEliminationMatchPanel.ResetItemAlpha();
					UniTask val = racingBetsEliminationMatchPanel.PlayAnim();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__10>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsEliminationMatchPanel _003C_003E4__this;

		private int _003CcurPos_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsEliminationMatchPanel racingBetsEliminationMatchPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsEliminationMatchPanel.RefreshLine();
					List<UniTask> list = new List<UniTask>();
					int value = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurLegMatchData()?.Id ?? 0;
					RacingBetsMatch value2 = RacingBetsConfig.Instance.GetMatchTableConfigById(2).Value;
					int[] groupMatchListArray = value2.GetGroupMatchListArray();
					int num2 = 0;
					_003CcurPos_003E5__2 = 5;
					for (int i = 0; i < 7; i++)
					{
						int num3 = 5 + i;
						if (i == 5)
						{
							RacingBetsAdvanceItem racingBetsAdvanceItem = new RacingBetsAdvanceItem();
							racingBetsEliminationMatchPanel.MatchItemList.Add(racingBetsAdvanceItem);
							racingBetsAdvanceItem.MatchTableType = ERacingBetsMatchTableType.Elimination;
							list.Add(racingBetsAdvanceItem.CreateThenShowByResourceIdAsync("PnlRaceTableItemB", racingBetsEliminationMatchPanel.GetItem(num3)));
							continue;
						}
						RacingBetsMatchItem racingBetsMatchItem = new RacingBetsMatchItem();
						racingBetsEliminationMatchPanel.MatchItemList.Add(racingBetsMatchItem);
						int matchId = groupMatchListArray[num2];
						racingBetsMatchItem.SetMatchId(matchId);
						RacingBetsGroupMatch value3 = RacingBetsConfig.Instance.GetRacingBetsGroupMatch(matchId).Value;
						if (Array.IndexOf(value3.GetLegMatchesArray(), value) >= 0)
						{
							_003CcurPos_003E5__2 = num3;
						}
						num2++;
						if (i == 6)
						{
							racingBetsMatchItem.MatchType = ERacingBetsMatchType.Farewell;
						}
						if (i == 2 || i == 4)
						{
							racingBetsMatchItem.MatchType = ERacingBetsMatchType.Failure;
						}
						list.Add(racingBetsMatchItem.CreateThenShowByResourceIdAsync("PnlRaceTableItemA", racingBetsEliminationMatchPanel.GetItem(num3)));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				racingBetsEliminationMatchPanel.GetItem(14).SetUIActive(false);
				racingBetsEliminationMatchPanel.GetItem(15).SetUIActive(false);
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = racingBetsEliminationMatchPanel.GetScrollViewWithScrollbar(12);
				if (scrollViewWithScrollbar != null)
				{
					scrollViewWithScrollbar.ScrollToRightLater(racingBetsEliminationMatchPanel.GetItem(_003CcurPos_003E5__2), false);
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
	private struct _003CPlayAnim_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsEliminationMatchPanel _003C_003E4__this;

		private List<RacingBetsMatchItemBase>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsEliminationMatchPanel racingBetsEliminationMatchPanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					racingBetsEliminationMatchPanel.UiLevelSequence?.PlaySequence("Start");
					_003C_003E7__wrap1 = racingBetsEliminationMatchPanel.MatchItemList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00c5;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
					IL_00be:
					val.GetResult();
					goto IL_00c5;
					IL_00c5:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003C_003E7__wrap1.Current.PlayAnim();
						UniTask val2 = UniTaskEx.Delay(20, false, (PlayerLoopTiming)0, default(CancellationToken), false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAnim_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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

	private const int GROUP_MATCH_NUM = 7;

	private const int ADVANCED_INDEX = 5;

	private const int FAILURE_INDEX1 = 2;

	private const int FAILURE_INDEX2 = 4;

	public UiBehaviorLevelSequence? UiLevelSequence;

	private readonly List<RacingBetsMatchItemBase> MatchItemList = new List<RacingBetsMatchItemBase>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIScrollViewWithScrollbarComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem))
		};
	}

	protected override void OnBeforeCreate()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__10))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLine()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsMatch value = RacingBetsConfig.Instance.GetMatchTableConfigById(2).Value;
		int[] groupMatchListArray = value.GetGroupMatchListArray();
		for (int i = 0; i < groupMatchListArray.Length - 1; i++)
		{
			RacingBetsGroupMatchData racingBetsGroupMatchData = RacingBetsModel.Instance.GetRacingBetsGroupMatchData(groupMatchListArray[i]);
			int name = i;
			UUIItem? item = GetItem(name);
			if (item != null)
			{
				item.SetUIActive(racingBetsGroupMatchData.IsGroupMatchFinished());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayAnim_003Ed__12))]
	public UniTask PlayAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAnim_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAnim_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetItemAlpha()
	{
		foreach (RacingBetsMatchItemBase matchItem in MatchItemList)
		{
			matchItem.GetRootItem().Alpha = 0f;
		}
	}
}
