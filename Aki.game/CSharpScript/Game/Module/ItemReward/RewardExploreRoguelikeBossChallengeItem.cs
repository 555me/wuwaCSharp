using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreRoguelikeBossChallengeItem : UiPanelBase
{
	private class EBossChallengeComponent
	{
		public const int ResultRecordItem = 0;

		public const int BossItemLayout = 1;

		public const int TxtNum = 2;

		public const int ResultNewTagItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardExploreRoguelikeBossChallengeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<AActor?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardExploreRoguelikeBossChallengeItem rewardExploreRoguelikeBossChallengeItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0114;
					}
					rewardExploreRoguelikeBossChallengeItem.ResultRecordItem = new RoguelikeResultRecordItem();
					RoguelikeResultRecordItem? resultRecordItem = rewardExploreRoguelikeBossChallengeItem.ResultRecordItem;
					AActor owner = ((UActorComponent)rewardExploreRoguelikeBossChallengeItem.GetItem(0)).GetOwner();
					UniTask val2 = resultRecordItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val3, ref this);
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
				val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_RougueBossItem", TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)rewardExploreRoguelikeBossChallengeItem.GetHorizontalLayout(1)).RootUIComp), null, (EResourceLoadPriority)100).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_0114;
				IL_0114:
				AActor result = val.GetResult();
				rewardExploreRoguelikeBossChallengeItem.BossItemLayout = new GenericLayout<RoguelikeBossChallengeBossItem, RoguelikeBossChallengeBossData>((UUILayoutBase)(object)rewardExploreRoguelikeBossChallengeItem.GetHorizontalLayout(1), rewardExploreRoguelikeBossChallengeItem.CreateBossItem, (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null));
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

	private RoguelikeResultRecordItem? ResultRecordItem;

	private GenericLayout<RoguelikeBossChallengeBossItem, RoguelikeBossChallengeBossData>? BossItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(IRoguelikeBossChallengeData data)
	{
		ResultRecordItem?.Refresh(data);
		RefreshBossList(data);
	}

	private void RefreshBossList(IRoguelikeBossChallengeData data)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoguelikeConfig.Instance?.GetRogueInstConfig(data.InstId);
		if (!val.HasValue)
		{
			return;
		}
		RogueInst value = val.Value;
		int num;
		if (value.SpecialBossIndex <= 0)
		{
			num = -1;
		}
		else
		{
			value = val.Value;
			num = value.SpecialBossIndex - 1;
		}
		int num2 = num;
		List<RoguelikeBossChallengeBossData> list = new List<RoguelikeBossChallengeBossData>();
		for (int i = 0; i < data.BossTotalCount; i++)
		{
			RoguelikeBossChallengeBossData roguelikeBossChallengeBossData = new RoguelikeBossChallengeBossData();
			if (i < data.FinishedBossIdList.Count)
			{
				roguelikeBossChallengeBossData.Id = data.FinishedBossIdList[i];
				roguelikeBossChallengeBossData.State = ERoguelikeBossChallengeBossState.Finished;
			}
			else if (i == data.FinishedBossIdList.Count && data.CurrentBossId.HasValue && data.CurrentBossId != 0)
			{
				roguelikeBossChallengeBossData.Id = data.CurrentBossId.Value;
				roguelikeBossChallengeBossData.State = ERoguelikeBossChallengeBossState.Processing;
			}
			else
			{
				roguelikeBossChallengeBossData.Id = 0;
				roguelikeBossChallengeBossData.State = ERoguelikeBossChallengeBossState.Locked;
			}
			roguelikeBossChallengeBossData.IsSpecial = num2 == i;
			list.Add(roguelikeBossChallengeBossData);
		}
		BossItemLayout?.RefreshByData(list, OnBossListRefreshed);
	}

	private void OnBossListRefreshed()
	{
		if (BossItemLayout != null)
		{
			List<RoguelikeBossChallengeBossItem> layoutItemList = BossItemLayout.GetLayoutItemList();
			int num = layoutItemList.Count - 1;
			for (int i = 0; i < layoutItemList.Count; i++)
			{
				layoutItemList[i].SetArrowVisible(i < num);
			}
		}
	}

	private RoguelikeBossChallengeBossItem CreateBossItem()
	{
		return new RoguelikeBossChallengeBossItem();
	}

	protected override void OnBeforeDestroy()
	{
		ResultRecordItem = null;
		BossItemLayout = null;
	}
}
