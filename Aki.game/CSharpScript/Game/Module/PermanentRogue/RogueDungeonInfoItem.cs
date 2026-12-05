using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueDungeonInfoItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueDungeonInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueDungeonInfoItem rogueDungeonInfoItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					rogueDungeonInfoItem.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = rogueDungeonInfoItem.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)rogueDungeonInfoItem.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0111:
					val.GetResult();
					rogueDungeonInfoItem.ConfirmBtn = new RogueDungeonEntryConfirm();
					val2 = rogueDungeonInfoItem.ConfirmBtn.CreateThenShowByActorAsync(((UActorComponent)rogueDungeonInfoItem.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					rogueDungeonInfoItem.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = rogueDungeonInfoItem.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)rogueDungeonInfoItem.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0111;
				}
				val.GetResult();
				rogueDungeonInfoItem.RewardListComponent.InitGridLayout(rogueDungeonInfoItem.RewardListComponent.InitCommonGridItem);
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

	protected int DungeonId;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private RogueDungeonEntryConfirm? ConfirmBtn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickEnding)) };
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

	protected override void OnBeforeDestroy()
	{
		DescriptionComponent = null;
		RewardListComponent = null;
	}

	public void RefreshDungeonConfig(int id)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResDungeonConfigById.GetConfig(id, true);
		DungeonId = id;
		if (!config.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		RogueResDungeonConfig value = config.Value;
		instance.SetLocalTextNew(text, value.Title);
		int instDungeonEndingReachedCount = ActivityPermanentRogueModel.Instance.GetInstDungeonEndingReachedCount(id);
		int instDungeonEndingTotalCount = ActivityPermanentRogueModel.Instance.GetInstDungeonEndingTotalCount(id);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "RogueRes_DungeonEndingReach", new _003C_003Ez__ReadOnlySingleElementList<object>($"{instDungeonEndingReachedCount}/{instDungeonEndingTotalCount}"));
		ActivityPermanentRogueModel instance2 = ActivityPermanentRogueModel.Instance;
		value = config.Value;
		int skillTreeLevel = instance2.GetSkillTreeLevel(value.SeasonId);
		UUIItem item = GetItem(5);
		value = config.Value;
		if (skillTreeLevel >= value.RecommendLevel)
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			if (item != null)
			{
				item.SetUIActive(true);
			}
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(6);
			value = config.Value;
			instance3.SetLocalTextNew(text2, "RogueRes_DungeonRecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(value.RecommendLevel));
		}
		ActivityDescriptionTypeA? descriptionComponent = DescriptionComponent;
		value = config.Value;
		descriptionComponent.SetContentByTextId(value.Desc);
		bool flag = !ExchangeRewardModel.Instance.IsFinishInstance(id);
		int? instanceRewardId = InstanceDungeonConfig.Instance.GetInstanceRewardId(id);
		int? instanceFirstRewardId = InstanceDungeonConfig.Instance.GetInstanceFirstRewardId(id);
		List<TItem> firstReward = ((flag && instanceFirstRewardId.HasValue && instanceFirstRewardId.GetValueOrDefault() != 0) ? ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(instanceFirstRewardId.Value) : new List<TItem>());
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(instanceRewardId.GetValueOrDefault());
		List<TItem> list = new List<TItem>();
		list.AddRange(firstReward);
		list.AddRange(exchangeRewardPreviewRewardList);
		RewardListComponent.RefreshItemLayout(list, () =>
		{
			CommonItemSmallItemGrid[] layoutItemList = RewardListComponent.GetLayoutItemList();
			foreach (CommonItemSmallItemGrid obj in layoutItemList)
			{
				obj.SetFirstRewardVisible(obj.GridIndex < firstReward.Count);
			}
		});
		ConfirmBtn.Refresh(id);
		EventSystem.Instance.Emit(EEventName.RogueViewInfoRefresh, id);
	}

	private void OnClickEnding()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResDungeonConfigById.GetConfig(DungeonId, true);
		UiManager instance = UiManager.Instance;
		EUiViewName rogueResEndingView = EUiViewName.RogueResEndingView;
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			RogueResDungeonConfig valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.SeasonId;
		}
		instance.OpenView(rogueResEndingView, num);
	}
}
