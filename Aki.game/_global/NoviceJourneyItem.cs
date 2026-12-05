using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NoviceJourneyItem : GridProxyAbstract<NewbieCourse>
{
	private class EComponentDefine
	{
		public const int LevelText = 0;

		public const int RewardItem1 = 1;

		public const int RewardItem2 = 2;

		public const int Button = 3;

		public const int ReceivedItem = 4;

		public const int CanReceiveItem = 5;

		public const int CanReceiveLevelText = 6;

		public const int SpriteReward = 7;

		public const int ReceivedItem2 = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NoviceJourneyItem _003C_003E4__this;

		public AActor itemActor;

		private RewardGridItem _003CrewardItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NoviceJourneyItem noviceJourneyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CrewardItem_003E5__2 = new RewardGridItem();
					_003CrewardItem_003E5__2.BindOnExtendToggleClicked(noviceJourneyItem.HandleRewardItemClick);
					UniTask val = _003CrewardItem_003E5__2.CreateThenShowByActorAsync(itemActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItem_003Ed__8>(ref val2, ref this);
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
				noviceJourneyItem.RewardItemList.Add(_003CrewardItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrewardItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrewardItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NoviceJourneyItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NoviceJourneyItem noviceJourneyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem[] array = new UUIItem[2]
					{
						noviceJourneyItem.GetItem(1),
						noviceJourneyItem.GetItem(2)
					};
					List<UniTask> list = new List<UniTask>();
					int i = 0;
					for (int num2 = array.Length; i < num2; i++)
					{
						list.Add(noviceJourneyItem.CreateRewardItem(((UActorComponent)array[i]).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private readonly Dictionary<NoviceJourneyDefine.EItemState, Action> StateMap = new Dictionary<NoviceJourneyDefine.EItemState, Action>();

	private NoviceJourneyDefine.EItemState CurrentState;

	private readonly List<RewardGridItem> RewardItemList = new List<RewardGridItem>();

	private Nullable Config;

	private ActivityNoviceJourneyData? ActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(RequestReward));
		BtnBindInfo = list2;
	}

	private void RequestReward()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentState == NoviceJourneyDefine.EItemState.Unaccomplished)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewbieCourse_LevelTips");
		}
		else
		{
			if (CurrentState != NoviceJourneyDefine.EItemState.CanReceive)
			{
				return;
			}
			ActivityNoviceJourneyController obj = ActivityManager.GetActivityController(ActivityData.Type) as ActivityNoviceJourneyController;
			NewbieCourse value = Config.Value;
			obj.RequestReward(value.Id);
			foreach (RewardGridItem rewardItem in RewardItemList)
			{
				rewardItem.SetReceivableVisible(bVisible: false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItem_003Ed__8))]
	private UniTask CreateRewardItem(AActor itemActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemActor = itemActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleRewardItemClick(MediumItemGridExtendCallback parameter)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentState != NoviceJourneyDefine.EItemState.CanReceive)
		{
			IItemData itemData = parameter.Data as IItemData;
			ItemController.Instance.OpenItemTipsByItemId(itemData.ItemId);
		}
		else
		{
			ActivityNoviceJourneyController obj = ActivityManager.GetActivityController(ActivityData.Type) as ActivityNoviceJourneyController;
			NewbieCourse value = Config.Value;
			obj.RequestReward(value.Id);
		}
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
		StateMap.Add(NoviceJourneyDefine.EItemState.Unaccomplished, HandleUnaccomplished);
		StateMap.Add(NoviceJourneyDefine.EItemState.CanReceive, HandleCanReceive);
		StateMap.Add(NoviceJourneyDefine.EItemState.HasReceived, HandleHasReceived);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (RewardGridItem rewardItem in RewardItemList)
		{
			AddChild(rewardItem);
		}
	}

	private void HandleUnaccomplished()
	{
		GetItem(5).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		foreach (RewardGridItem rewardItem in RewardItemList)
		{
			rewardItem.SetLockVisible(bVisible: true);
		}
	}

	private void HandleCanReceive()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		GetItem(5).SetUIActive(true);
		GetItem(7).SetUIActive(true);
		GetItem(4).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		UUIText? text = GetText(6);
		NewbieCourse value = Config.Value;
		text.SetText(value.Id.ToString(), true);
		foreach (RewardGridItem rewardItem in RewardItemList)
		{
			rewardItem.SetReceivableVisible(bVisible: true);
		}
	}

	private void HandleHasReceived()
	{
		GetItem(5).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(4).SetUIActive(true);
		GetItem(8).SetUIActive(true);
		foreach (RewardGridItem rewardItem in RewardItemList)
		{
			rewardItem.SetReceivedVisible(bVisible: true);
		}
	}

	public void SetActivityData(ActivityNoviceJourneyData activityData)
	{
		ActivityData = activityData;
	}

	public override void Refresh(NewbieCourse config, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		GetText(0).SetText(config.Id.ToString(), true);
		ActivityNoviceJourneyConfig instance = ActivityNoviceJourneyConfig.Instance;
		NewbieCourse value = Config.Value;
		IItemData[] rewardList = instance.GetRewardList(value.Reward);
		int i = 0;
		for (int count = RewardItemList.Count; i < count; i++)
		{
			RewardGridItem rewardGridItem = RewardItemList[i];
			if (i < rewardList.Length)
			{
				rewardGridItem.RefreshByData(rewardList[i]);
			}
			else
			{
				rewardGridItem.SetActive(visibility: false);
			}
		}
		RefreshCurrentState();
	}

	public void RefreshCurrentState()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActivityNoviceJourneyData? activityData = ActivityData;
		NewbieCourse value = Config.Value;
		CurrentState = activityData.GetRewardStateByLevel(value.Id);
		StateMap[CurrentState]();
	}

	public override object GetKey(NewbieCourse data, int displayIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		NewbieCourse value = Config.Value;
		return value.Id;
	}
}
