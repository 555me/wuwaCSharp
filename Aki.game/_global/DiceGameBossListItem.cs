using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameBossListItem : DiceGameEntryGrid<DiceGameBossRowData>
{
	private enum EComponents
	{
		NpcNameText,
		RewardLayout,
		RewardTemplate,
		GoButtonItem,
		FinishedItem,
		LockText,
		PortraitItem,
		RankItem,
		RankNameText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBossListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBossListItem CS_0024_003C_003E8__locals23 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIHorizontalLayout? horizontalLayout = CS_0024_003C_003E8__locals23.GetHorizontalLayout(1);
					Func<DiceGameTipsRewardGrid> gridProxyCreateFunction = () => new DiceGameTipsRewardGrid
					{
						ShowReceivedCallBack = (TItem _) => CS_0024_003C_003E8__locals23.Completed,
						Clicked = (int index) =>
						{
							DiceGameUiDialog.OpenDropTips(CS_0024_003C_003E8__locals23.RewardItems, index);
						}
					};
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals23.Rewards = new GenericLayout<DiceGameTipsRewardGrid, TItem>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals23.GoButton = new ButtonItem();
					CS_0024_003C_003E8__locals23.Portrait = new DiceGameBossPortrait();
					CS_0024_003C_003E8__locals23.Rank = new DiceGameEntryRankPanel();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals23.GoButton.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals23.Portrait.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(6)).GetOwner()),
						CS_0024_003C_003E8__locals23.Rank.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(7)).GetOwner())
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
				CS_0024_003C_003E8__locals23.AddChild(CS_0024_003C_003E8__locals23.GoButton);
				CS_0024_003C_003E8__locals23.AddChild(CS_0024_003C_003E8__locals23.Portrait);
				CS_0024_003C_003E8__locals23.AddChild(CS_0024_003C_003E8__locals23.Rank);
				CS_0024_003C_003E8__locals23.GoButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals23.GoToNpc();
				});
				CS_0024_003C_003E8__locals23.GoButton.SetLocalTextNew("PrefabTextItem_2502973027_Text");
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

	private GenericLayout<DiceGameTipsRewardGrid, TItem>? Rewards;

	private IReadOnlyList<TItem> RewardItems = Array.Empty<TItem>();

	private DiceGameBossPortrait? Portrait;

	private DiceGameEntryRankPanel? Rank;

	private ButtonItem? GoButton;

	private int ActivityId;

	private int NpcId;

	private bool Completed;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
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

	public override void Refresh(DiceGameBossRowData data, bool isSelected, int gridIndex)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = data.ActivityId;
		DiceGameNpc config = data.Config;
		NpcId = config.Id;
		Nullable val = data.Easy?.ChallengeStatus;
		Completed = (int)val.GetValueOrDefault() == 1;
		bool num = (int)val.GetValueOrDefault() == 2 || data.RankLocked;
		bool flag = DiceGameMapData.CanGoToChallenge(data.Easy);
		DiceGameBossPortrait? portrait = Portrait;
		if (portrait != null)
		{
			config = data.Config;
			portrait.Refresh(config.NpcHeadIcon);
		}
		DiceGameEntryRankPanel? rank = Rank;
		if (rank != null)
		{
			int activityId = ActivityId;
			config = data.Config;
			rank.Refresh(activityId, config.RankLevel, useSmallIcon: true);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(DiceGameEntryController.GetNpcName(NpcId), true);
		}
		int activityId2 = ActivityId;
		config = data.Config;
		Nullable rankConfig = DiceGameEntryController.GetRankConfig(activityId2, config.RankLevel);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(8);
		object obj;
		if (!rankConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameRank valueOrDefault = rankConfig.GetValueOrDefault();
			obj = valueOrDefault.RankName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text2, (string?)obj);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(Completed);
		}
		UUIText text3 = GetText(5);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(!flag && !Completed);
		}
		DiceGameDungeonGroup valueOrDefault2;
		Nullable val2;
		if (num)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			val2 = data.Group;
			object obj2;
			if (!val2.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault2 = val2.GetValueOrDefault();
				obj2 = valueOrDefault2.UnlockDesc;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			instance2.SetLocalTextNew(text3, (string?)obj2);
		}
		bool flag2 = DiceGameBossData.ShouldShowGoButton(data.Easy);
		GoButton?.SetUiActive(flag2);
		GoButton?.SetEnableClick(flag2);
		val2 = data.Group;
		int num2;
		if (!val2.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault2 = val2.GetValueOrDefault();
			num2 = valueOrDefault2.FirstClearDropId;
		}
		int num3 = num2;
		IReadOnlyList<TItem> rewardItems;
		if (num3 <= 0)
		{
			IReadOnlyList<TItem> readOnlyList = Array.Empty<TItem>();
			rewardItems = readOnlyList;
		}
		else
		{
			IReadOnlyList<TItem> readOnlyList = RewardConfig.Instance.GetDropPackagePreviewItemList(num3);
			rewardItems = readOnlyList;
		}
		RewardItems = rewardItems;
		Rewards?.RefreshByData(RewardItems);
	}

	public override object GetKey(DiceGameBossRowData data, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DiceGameNpc config = data.Config;
		return config.Id;
	}

	private void GoToNpc()
	{
		if (ActivityId > 0 && NpcId > 0)
		{
			DiceGameBossData.OpenNpcOnMap(ActivityId, NpcId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Rewards?.ClearChildren();
		Rewards = null;
		Portrait = null;
		Rank = null;
		GoButton = null;
	}
}
