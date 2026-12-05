using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorSettlementView : UiTickViewBase
{
	private class EComponents
	{
		public const int ChampionItem = 0;

		public const int SecondItem = 1;

		public const int ThirdItem = 2;

		public const int LeftBtn = 3;

		public const int LeftBtnText = 4;

		public const int RightBtn = 5;

		public const int RightBtnText = 6;

		public const int ItemTeam = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003Ec__DisplayClass12_0
	{
		public IEnumerable<OnlineMotorSettleInfo> openData;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorSettlementView _003C_003E4__this;

		private OnlineMotorSettleInfo _003Crank1Data_003E5__2;

		private OnlineMotorSettleInfo _003Crank2Data_003E5__3;

		private OnlineMotorSettleInfo _003Crank3Data_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorSettlementView multiMotorSettlementView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					multiMotorSettlementView.SettlementDataMap = new Dictionary<int, OnlineMotorSettleInfo>();
					_003C_003Ec__DisplayClass12_0 obj = default;
					obj.openData = multiMotorSettlementView.OpenParam as IEnumerable<OnlineMotorSettleInfo>;
					IEnumerator<OnlineMotorSettleInfo> enumerator = obj.openData.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							OnlineMotorSettleInfo current = enumerator.Current;
							multiMotorSettlementView.SettlementDataMap[current.PlayerId] = current;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003Crank1Data_003E5__2 = _003COnBeforeStartAsync_003Eg__FindByRank_007C12_0(1, ref obj);
					_003Crank2Data_003E5__3 = _003COnBeforeStartAsync_003Eg__FindByRank_007C12_0(2, ref obj);
					_003Crank3Data_003E5__4 = _003COnBeforeStartAsync_003Eg__FindByRank_007C12_0(3, ref obj);
					List<UniTask> list = new List<UniTask>();
					multiMotorSettlementView.ChampionItem = new MultiMotorSettlementPlayerChampionItem();
					if (_003Crank1Data_003E5__2 != null)
					{
						multiMotorSettlementView.ChampionItem.PlayerId = _003Crank1Data_003E5__2.PlayerId;
					}
					list.Add(multiMotorSettlementView.ChampionItem.CreateThenShowByActorAsync(((UActorComponent)multiMotorSettlementView.GetItem(0)).GetOwner()));
					multiMotorSettlementView.SecondItem = new MultiMotorSettlementPlayerItem();
					if (_003Crank2Data_003E5__3 != null)
					{
						multiMotorSettlementView.SecondItem.PlayerId = _003Crank2Data_003E5__3.PlayerId;
					}
					list.Add(multiMotorSettlementView.SecondItem.CreateThenShowByActorAsync(((UActorComponent)multiMotorSettlementView.GetItem(1)).GetOwner()));
					multiMotorSettlementView.ThirdItem = new MultiMotorSettlementPlayerItem();
					if (_003Crank3Data_003E5__4 != null)
					{
						multiMotorSettlementView.ThirdItem.PlayerId = _003Crank3Data_003E5__4.PlayerId;
					}
					list.Add(multiMotorSettlementView.ThirdItem.CreateThenShowByActorAsync(((UActorComponent)multiMotorSettlementView.GetItem(2)).GetOwner()));
					UUIItem item = multiMotorSettlementView.GetItem(7);
					multiMotorSettlementView.RewardExploreOnlineChallengePlayerInst = new RewardExploreOnlineChallengePlayer();
					list.Add(multiMotorSettlementView.RewardExploreOnlineChallengePlayerInst.CreateByResourceIdAsync("UiItem_ChallengeAgain", item));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				multiMotorSettlementView.ChampionItem.RefreshItemByData(_003Crank1Data_003E5__2);
				multiMotorSettlementView.SecondItem.RefreshItemByData(_003Crank2Data_003E5__3);
				multiMotorSettlementView.ThirdItem.RefreshItemByData(_003Crank3Data_003E5__4);
				multiMotorSettlementView.RewardExploreOnlineChallengePlayerInst.SetUiActive(visibility: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crank1Data_003E5__2 = null;
				_003Crank2Data_003E5__3 = null;
				_003Crank3Data_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crank1Data_003E5__2 = null;
			_003Crank2Data_003E5__3 = null;
			_003Crank3Data_003E5__4 = null;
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

	public const string ABSOLUTE_RULE_CONST = "MultiMotor_Rank_1_AbsoluteRule_Tag";

	public const string DESTROYER_CONST = "MultiMotor_Rank_1_Destroyer_Tag";

	private const int AUTO_LEAVE_TIME = 300;

	private Dictionary<int, OnlineMotorSettleInfo>? SettlementDataMap;

	private MultiMotorSettlementPlayerItem? ChampionItem;

	private MultiMotorSettlementPlayerItem? SecondItem;

	private MultiMotorSettlementPlayerItem? ThirdItem;

	private RewardExploreOnlineChallengePlayer? RewardExploreOnlineChallengePlayerInst;

	private TimerHandle? AutoLeaveTimerId;

	public MultiMotorSettlementView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickLeftBtn));
		num++;
		span2[num] = (5, new Action(OnClickRightBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		string textStringId = (CreatureModel.Instance.IsMyWorld() ? "Text_ContinueChallenge_Text" : "Text_SuggestContinueChallenge_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId);
		InitAutoLeaveTimer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearAutoLeaveTimer();
	}

	private void InitAutoLeaveTimer()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		int leftSecondToAutoLeave = 300;
		AutoLeaveTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float elapsed) =>
		{
			if (leftSecondToAutoLeave <= 0)
			{
				ClearAutoLeaveTimer();
				OnlineController.Instance.LeaveWorldTeamRequest(PlayerInfoModel.Instance.GetId().GetValueOrDefault());
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(4), "Text_InstanceDungeonLeftTimeToAutoLeave_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(leftSecondToAutoLeave--.ToString()));
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void ClearAutoLeaveTimer()
	{
		if (AutoLeaveTimerId != null && TimerSystem.GameplayTimeInstance.Has(AutoLeaveTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AutoLeaveTimerId);
		}
		AutoLeaveTimerId = null;
	}

	private void OnClickLeftBtn()
	{
		OnlineController.Instance.LeaveWorldTeamRequest(PlayerInfoModel.Instance.GetId().GetValueOrDefault());
	}

	private void OnClickRightBtn()
	{
		InstanceDungeonEntranceController.Instance.SettleViewButtonSuccessOnMultiCallBack(0);
	}

	[CompilerGenerated]
	internal static OnlineMotorSettleInfo? _003COnBeforeStartAsync_003Eg__FindByRank_007C12_0(int rank, ref _003C_003Ec__DisplayClass12_0 P_1)
	{
		foreach (OnlineMotorSettleInfo item in P_1.openData)
		{
			if (item.Ranking == rank)
			{
				return item;
			}
		}
		return null;
	}
}
