using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreOnlineChallengePlayer : UiPanelBase
{
	private class EChildType
	{
		public const int TextTips = 0;

		public const int PlayerItemMiddle = 1;

		public const int PlayerItemLeft = 2;

		public const int PlayerItemRight = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitOnlineChallengePlayerList_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardExploreOnlineChallengePlayer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardExploreOnlineChallengePlayer rewardExploreOnlineChallengePlayer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rewardExploreOnlineChallengePlayer.InitView();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOnlineChallengePlayerList_003Ed__18>(ref val2, ref this);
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
	private struct _003CInitView_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardExploreOnlineChallengePlayer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardExploreOnlineChallengePlayer rewardExploreOnlineChallengePlayer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIText? text = rewardExploreOnlineChallengePlayer.GetText(0);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(false);
					}
					rewardExploreOnlineChallengePlayer.PlayerItems = new RewardExploreOnlineChallengePlayerItem[3];
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 3; i++)
					{
						RewardExploreOnlineChallengePlayerItem rewardExploreOnlineChallengePlayerItem = new RewardExploreOnlineChallengePlayerItem();
						rewardExploreOnlineChallengePlayer.PlayerItems[i] = rewardExploreOnlineChallengePlayerItem;
						UUIItem? item = rewardExploreOnlineChallengePlayer.GetItem(rewardExploreOnlineChallengePlayer.playerItemChildTypes[i]);
						list.Add(rewardExploreOnlineChallengePlayerItem.CreateByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitView_003Ed__20>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardExploreOnlineChallengePlayer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardExploreOnlineChallengePlayer rewardExploreOnlineChallengePlayer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rewardExploreOnlineChallengePlayer.LevelSequencePlayer = new LevelSequencePlayer(rewardExploreOnlineChallengePlayer.RootItem);
					UniTask val = rewardExploreOnlineChallengePlayer.InitOnlineChallengePlayerList();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	private const int MAX_PLAYER_COUNT = 3;

	private readonly int[][] playerItemIndicesUsedBySeq = new int[3][]
	{
		new int[3] { 0, 1, 2 },
		new int[3] { 1, 2, 0 },
		new int[3] { 0, 1, 2 }
	};

	private const string SEQ_NAME_PLAYER_01 = "Start01";

	private const string SEQ_NAME_PLAYER_02 = "Start02";

	private const string SEQ_NAME_PLAYER_03 = "Start03";

	private const string SEQ_NAME_TEX = "Start_T";

	private readonly int[] playerItemChildTypes = new int[3] { 2, 1, 3 };

	private readonly string[] playerItemSeqNames = new string[3] { "Start01", "Start02", "Start03" };

	private bool HasTextSeqEverPlayed;

	private RewardExploreOnlineChallengePlayerItem[] PlayerItems = Array.Empty<RewardExploreOnlineChallengePlayerItem>();

	private List<int> LastPlayerIdList = new List<int>();

	private List<int> PlayerIdList = new List<int>();

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshOnlineChallengePlayer, (Action)OnRefreshOnlineChallengePlayer);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshOnlineChallengePlayer, (Action)OnRefreshOnlineChallengePlayer);
	}

	[AsyncStateMachine(typeof(_003CInitOnlineChallengePlayerList_003Ed__18))]
	private UniTask InitOnlineChallengePlayerList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOnlineChallengePlayerList_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOnlineChallengePlayerList_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FullRefresh()
	{
		RefreshData();
		RefreshView();
	}

	[AsyncStateMachine(typeof(_003CInitView_003Ed__20))]
	private UniTask InitView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitView_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitView_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshData()
	{
		List<ScenePlayerData> allScenePlayers = CreatureModel.Instance.GetAllScenePlayers();
		LastPlayerIdList = PlayerIdList;
		PlayerIdList = new List<int>();
		foreach (ScenePlayerData item in allScenePlayers)
		{
			if (OnlineModel.Instance.GetContinuingChallengeConfirmState(item.GetPlayerId()) == EContinuingChallenge.Accept)
			{
				PlayerIdList.Add(item.GetPlayerId());
			}
		}
	}

	private void RefreshView()
	{
		if (PlayerIdList.Count == 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		int[] array = playerItemIndicesUsedBySeq[PlayerIdList.Count - 1];
		for (int i = 0; i < 3; i++)
		{
			if (i < PlayerIdList.Count)
			{
				PlayerItems[array[i]].SetUiActive(visibility: true);
				PlayerItems[array[i]].Refresh(PlayerIdList[i]);
			}
			else
			{
				PlayerItems[array[i]].SetUiActive(visibility: false);
			}
		}
	}

	private void ProcessSequence()
	{
		if (PlayerIdList.Count <= LastPlayerIdList.Count)
		{
			return;
		}
		LevelSequencePlayer?.PlayLevelSequenceByName(playerItemSeqNames[PlayerIdList.Count - 1]);
		if (!HasTextSeqEverPlayed)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("Start_T");
			HasTextSeqEverPlayed = true;
		}
	}

	private void OnRefreshOnlineChallengePlayer()
	{
		FullRefresh();
	}
}
