using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreScoreSubTitle : UiPanelBase
{
	private class EChildType
	{
		public const int FirstTargetItem1 = 0;

		public const int FirstTargetItem2 = 1;

		public const int LowTargetItem1 = 2;

		public const int LowTargetItem2 = 3;

		public const int NewRecordItem = 4;
	}

	public class NewRecordItem : UiPanelBase
	{
		private class ENewRecordComponent
		{
			public const int TitleText = 0;

			public const int RecordText = 1;

			public const int NewRecordItem = 2;
		}

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			ComponentRegisterInfos = list;
			BtnBindInfo = new List<(int, Delegate)>();
		}

		public void Refresh(IRewardExploreScoreBelongHalfArea data)
		{
			RefreshRecord(data);
			SetNewRecordItemVisible(data.IfNewRecord);
		}

		private void RefreshRecord(IRewardExploreScoreBelongHalfArea data)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(data.FullScore.ToString(), true);
			}
		}

		private void SetNewRecordItemVisible(bool bVisible)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(bVisible);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardExploreScoreSubTitle _003C_003E4__this;

		private RewardExploreScoreSubTitleItem _003CnewItem1_003E5__2;

		private RewardExploreScoreSubTitleItem _003CnewItem2_003E5__3;

		private RewardExploreScoreSubTitleItem _003CnewItem3_003E5__4;

		private RewardExploreScoreSubTitleItem _003CnewItem4_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardExploreScoreSubTitle rewardExploreScoreSubTitle = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				RewardExploreScoreSubTitleItem rewardExploreScoreSubTitleItem2;
				UUIItem? item2;
				NewRecordItem newRecordItemInstance;
				UUIItem? item3;
				RewardExploreScoreSubTitleItem rewardExploreScoreSubTitleItem3;
				UUIItem? item4;
				RewardExploreScoreSubTitleItem rewardExploreScoreSubTitleItem4;
				UUIItem? item5;
				switch (num)
				{
				default:
				{
					_003CnewItem1_003E5__2 = new RewardExploreScoreSubTitleItem();
					RewardExploreScoreSubTitleItem rewardExploreScoreSubTitleItem = _003CnewItem1_003E5__2;
					UUIItem? item = rewardExploreScoreSubTitle.GetItem(0);
					val2 = rewardExploreScoreSubTitleItem.CreateByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0138;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cc;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0260;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0138:
					val.GetResult();
					rewardExploreScoreSubTitle.FirstItemList.Add(_003CnewItem2_003E5__3);
					_003CnewItem3_003E5__4 = new RewardExploreScoreSubTitleItem();
					rewardExploreScoreSubTitleItem2 = _003CnewItem3_003E5__4;
					item2 = rewardExploreScoreSubTitle.GetItem(2);
					val2 = rewardExploreScoreSubTitleItem2.CreateByActorAsync((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_01cc;
					IL_0260:
					val.GetResult();
					rewardExploreScoreSubTitle.LowItemList.Add(_003CnewItem4_003E5__5);
					rewardExploreScoreSubTitle.NewRecordItemInstance = new NewRecordItem();
					newRecordItemInstance = rewardExploreScoreSubTitle.NewRecordItemInstance;
					item3 = rewardExploreScoreSubTitle.GetItem(4);
					val2 = newRecordItemInstance.CreateByActorAsync((item3 != null) ? ((UActorComponent)item3).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					break;
					IL_00a4:
					val.GetResult();
					rewardExploreScoreSubTitle.FirstItemList.Add(_003CnewItem1_003E5__2);
					_003CnewItem2_003E5__3 = new RewardExploreScoreSubTitleItem();
					rewardExploreScoreSubTitleItem3 = _003CnewItem2_003E5__3;
					item4 = rewardExploreScoreSubTitle.GetItem(1);
					val2 = rewardExploreScoreSubTitleItem3.CreateByActorAsync((item4 != null) ? ((UActorComponent)item4).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0138;
					IL_01cc:
					val.GetResult();
					rewardExploreScoreSubTitle.LowItemList.Add(_003CnewItem3_003E5__4);
					_003CnewItem4_003E5__5 = new RewardExploreScoreSubTitleItem();
					rewardExploreScoreSubTitleItem4 = _003CnewItem4_003E5__5;
					item5 = rewardExploreScoreSubTitle.GetItem(3);
					val2 = rewardExploreScoreSubTitleItem4.CreateByActorAsync((item5 != null) ? ((UActorComponent)item5).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0260;
				}
				val.GetResult();
				rewardExploreScoreSubTitle.NewRecordItemInstance.SetActive(visibility: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnewItem1_003E5__2 = null;
				_003CnewItem2_003E5__3 = null;
				_003CnewItem3_003E5__4 = null;
				_003CnewItem4_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnewItem1_003E5__2 = null;
			_003CnewItem2_003E5__3 = null;
			_003CnewItem3_003E5__4 = null;
			_003CnewItem4_003E5__5 = null;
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

	private readonly List<RewardExploreScoreSubTitleItem> FirstItemList = new List<RewardExploreScoreSubTitleItem>();

	private readonly List<RewardExploreScoreSubTitleItem> LowItemList = new List<RewardExploreScoreSubTitleItem>();

	private NewRecordItem NewRecordItemInstance;

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshData(IRewardExploreScoreBelongHalfArea exploreScore)
	{
		int num = 0;
		int num2 = 0;
		foreach (IRewardExploreScoreBelongHalfAreaItem item in exploreScore.ItemList)
		{
			if (item.Belong == ETeamBelong.FirstPart)
			{
				if (num < FirstItemList.Count)
				{
					RewardExploreScoreSubTitleItem rewardExploreScoreSubTitleItem = FirstItemList[num++];
					rewardExploreScoreSubTitleItem.SetUiActive(visibility: true);
					rewardExploreScoreSubTitleItem.RefreshText(item);
				}
			}
			else if (item.Belong == ETeamBelong.LowPart && num2 < LowItemList.Count)
			{
				RewardExploreScoreSubTitleItem rewardExploreScoreSubTitleItem2 = LowItemList[num2++];
				rewardExploreScoreSubTitleItem2.SetUiActive(visibility: true);
				rewardExploreScoreSubTitleItem2.RefreshText(item);
			}
		}
		NewRecordItemInstance?.Refresh(exploreScore);
	}
}
