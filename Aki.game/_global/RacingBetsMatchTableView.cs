using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.RacingBets.View.Item.RacingBetsMatchTable;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsMatchTableView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int BtnClose = 0;

		public const int ItemSponsor = 1;

		public const int LayoutTab = 2;

		public const int ItemTab = 3;

		public const int ItemParent = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMatchTableView _003C_003E4__this;

		private ERacingBetsMatchTableType _003CselectedTabId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMatchTableView racingBetsMatchTableView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsMatchTableView.TabLayout = new GenericLayout<RacingBetsMatchTableTabItem, ERacingBetsMatchTableType>((UUILayoutBase)(object)racingBetsMatchTableView.GetHorizontalLayout(2), racingBetsMatchTableView.CreateTabItem);
					RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
					IReadOnlyList<RacingBetsMatch>? matchTableConfigBySeasonId = RacingBetsConfig.Instance.GetMatchTableConfigBySeasonId(racingBetsSeasonData.Id);
					List<ERacingBetsMatchTableType> list = new List<ERacingBetsMatchTableType>();
					IEnumerator<RacingBetsMatch> enumerator = matchTableConfigBySeasonId.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RacingBetsMatch current = enumerator.Current;
							list.Add((ERacingBetsMatchTableType)current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003CselectedTabId_003E5__2 = ERacingBetsMatchTableType.GroupMatch;
					RacingBetsLegMatchData curLegMatchData = racingBetsSeasonData.GetCurLegMatchData();
					if (curLegMatchData != null)
					{
						_003CselectedTabId_003E5__2 = racingBetsMatchTableView.GetCurTabId(list, curLegMatchData.Id);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						racingBetsMatchTableView.TabLayout.RefreshByDataAsync(list),
						racingBetsMatchTableView.ShowContent(_003CselectedTabId_003E5__2)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				racingBetsMatchTableView.TabLayout.SelectGridProxyByKey(_003CselectedTabId_003E5__2);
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
	private struct _003CShowContent_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsMatchTableView _003C_003E4__this;

		public ERacingBetsMatchTableType type;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsMatchTableView racingBetsMatchTableView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					racingBetsMatchTableView.SelectedTabType = type;
					switch (type)
					{
					case ERacingBetsMatchTableType.GroupMatch:
						break;
					case ERacingBetsMatchTableType.Elimination:
						goto IL_00d8;
					case ERacingBetsMatchTableType.Final:
						goto IL_0164;
					default:
						goto end_IL_000f;
					}
					if (racingBetsMatchTableView.GroupMatchPanel != null)
					{
						break;
					}
					racingBetsMatchTableView.GroupMatchPanel = new RacingBetsGroupMatchPanel();
					val2 = racingBetsMatchTableView.GroupMatchPanel.CreateThenShowByResourceIdAsync("UiItem_MatchTableStateA", racingBetsMatchTableView.GetItem(4));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowContent_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00cc;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0158;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e1;
					}
					IL_0164:
					if (racingBetsMatchTableView.FinalMatchPanel == null)
					{
						racingBetsMatchTableView.FinalMatchPanel = new RacingBetsFinalMatchPanel();
						val2 = racingBetsMatchTableView.FinalMatchPanel.CreateThenShowByResourceIdAsync("UiItem_MatchTableStateC", racingBetsMatchTableView.GetItem(4));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowContent_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_01e1;
					}
					goto IL_01e8;
					IL_0158:
					val.GetResult();
					break;
					IL_00d8:
					if (racingBetsMatchTableView.EliminationMatchPanel != null)
					{
						break;
					}
					racingBetsMatchTableView.EliminationMatchPanel = new RacingBetsEliminationMatchPanel();
					val2 = racingBetsMatchTableView.EliminationMatchPanel.CreateThenShowByResourceIdAsync("UiItem_MatchTableStateB", racingBetsMatchTableView.GetItem(4));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowContent_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0158;
					IL_01e1:
					val.GetResult();
					goto IL_01e8;
					IL_01e8:
					racingBetsMatchTableView.FinalMatchPanel?.PlayAnim();
					break;
					IL_00cc:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				racingBetsMatchTableView.GroupMatchPanel?.SetActive(racingBetsMatchTableView.SelectedTabType == ERacingBetsMatchTableType.GroupMatch);
				racingBetsMatchTableView.EliminationMatchPanel?.SetActive(racingBetsMatchTableView.SelectedTabType == ERacingBetsMatchTableType.Elimination);
				racingBetsMatchTableView.FinalMatchPanel?.SetActive(racingBetsMatchTableView.SelectedTabType == ERacingBetsMatchTableType.Final);
				UUIItem? item = racingBetsMatchTableView.GetItem(1);
				if (item != null)
				{
					item.SetUIActive(racingBetsMatchTableView.SelectedTabType == ERacingBetsMatchTableType.Final);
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

	private ERacingBetsMatchTableType SelectedTabType = ERacingBetsMatchTableType.GroupMatch;

	private RacingBetsGroupMatchPanel? GroupMatchPanel;

	private RacingBetsEliminationMatchPanel? EliminationMatchPanel;

	private RacingBetsFinalMatchPanel? FinalMatchPanel;

	private GenericLayout<RacingBetsMatchTableTabItem, ERacingBetsMatchTableType>? TabLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnCloseBtnClick)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsReplay, (Action)OnCloseBtnClick);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsReplay, (Action)OnCloseBtnClick);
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

	private ERacingBetsMatchTableType GetCurTabId(List<ERacingBetsMatchTableType> tabList, int curLegMatchDataId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		foreach (ERacingBetsMatchTableType tab in tabList)
		{
			Nullable matchTableConfigById = RacingBetsConfig.Instance.GetMatchTableConfigById((int)tab);
			List<int> list = new List<int>();
			RacingBetsMatch value = matchTableConfigById.Value;
			int[] groupMatchListArray = value.GetGroupMatchListArray();
			foreach (int matchId in groupMatchListArray)
			{
				foreach (RacingBetsLegMatchData legMatch in RacingBetsModel.Instance.GetRacingBetsGroupMatchData(matchId).GetLegMatchList())
				{
					list.Add(legMatch.Id);
				}
			}
			if (list.Contains(curLegMatchDataId))
			{
				return tab;
			}
		}
		if (tabList.Count <= 0)
		{
			return ERacingBetsMatchTableType.GroupMatch;
		}
		return tabList[0];
	}

	[AsyncStateMachine(typeof(_003CShowContent_003Ed__12))]
	public UniTask ShowContent(ERacingBetsMatchTableType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowContent_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowContent_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTabClick(ERacingBetsMatchTableType type)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TabLayout?.SelectGridProxyByKey(type);
		UniTaskExtensions.Forget(ShowContent(type));
	}

	private RacingBetsMatchTableTabItem CreateTabItem()
	{
		return new RacingBetsMatchTableTabItem
		{
			OnToggleCallBack = OnTabClick
		};
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
