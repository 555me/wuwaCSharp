using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ScratchTicketActivityView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardItem = 2;

		public const int FunctionItem = 3;

		public const int ScratchTicketRootItem = 4;

		public const int ScratchTicketProgressLayout = 5;

		public const int CostItemIcon = 6;

		public const int CostItemCount = 7;

		public const int ScratchTicketConditionLayout = 8;

		public const int EmptyItem = 9;

		public const int RoundSprite = 10;

		public const int ScratchTicketConditionRoot = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ScratchTicketActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScratchTicketActivityView scratchTicketActivityView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					scratchTicketActivityView.TitleItem = new ActivityTitleTypeA();
					val2 = scratchTicketActivityView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)scratchTicketActivityView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0099;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0191;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0115:
					val.GetResult();
					scratchTicketActivityView.RewardListItem = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = scratchTicketActivityView.RewardListItem.CreateThenShowByActorAsync(((UActorComponent)scratchTicketActivityView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0191;
					IL_0099:
					val.GetResult();
					scratchTicketActivityView.DescriptionItem = new ActivityDescriptionTypeA();
					val2 = scratchTicketActivityView.DescriptionItem.CreateThenShowByActorAsync(((UActorComponent)scratchTicketActivityView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0115;
					IL_0191:
					val.GetResult();
					scratchTicketActivityView.FunctionalItem = new ActivityFunctionalTypeA(null);
					val2 = scratchTicketActivityView.FunctionalItem.CreateThenShowByActorAsync(((UActorComponent)scratchTicketActivityView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				scratchTicketActivityView.RoundLayout = new GenericLayout<ScratchTicketProgressItem, ScratchTicketRoundData>((UUILayoutBase)(object)scratchTicketActivityView.GetHorizontalLayout(5), scratchTicketActivityView.CreateRoundItem);
				scratchTicketActivityView.ConditionLayout = new GenericLayout<ScratchTicketConditionItem, ScratchTicketConditionData>((UUILayoutBase)(object)scratchTicketActivityView.GetVerticalLayout(8), scratchTicketActivityView.CreateConditionItem);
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

	private ActivityTitleTypeA TitleItem;

	private ActivityDescriptionTypeA DescriptionItem;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListItem;

	private ActivityFunctionalTypeA? FunctionalItem;

	private GenericLayout<ScratchTicketProgressItem, ScratchTicketRoundData>? RoundLayout;

	private GenericLayout<ScratchTicketConditionItem, ScratchTicketConditionData>? ConditionLayout;

	private ScratchTicketData? ScratchTicketData;

	private readonly Func<ScratchTicketProgressItem> CreateRoundItem = () => new ScratchTicketProgressItem();

	private readonly Func<ScratchTicketConditionItem> CreateConditionItem = () => new ScratchTicketConditionItem();

	protected override void OnSetData()
	{
		ScratchTicketData = ActivityBaseData as ScratchTicketData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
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

	protected override void OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ScratchTicketData.LocalConfig;
		if (localConfig.HasValue)
		{
			TitleItem.SetActivityBaseData(ScratchTicketData);
			TitleItem.SetTitleByText(ScratchTicketData.GetTitle());
			Activity value = localConfig.Value;
			string descTheme = value.DescTheme;
			bool flag = !StringUtils.IsEmpty(descTheme);
			TitleItem.SetSubTitleVisible(flag);
			if (flag)
			{
				TitleItem.SetSubTitleByTextId(descTheme);
			}
			ActivityDescriptionTypeA descriptionItem = DescriptionItem;
			value = localConfig.Value;
			descriptionItem.SetContentByTextId(value.Desc);
			List<TItem> previewReward = ScratchTicketData.GetPreviewReward();
			RewardListItem.SetTitleByTextId("CollectActivity_reward");
			RewardListItem.InitGridLayout(RewardListItem.InitCommonGridItem);
			RewardListItem.RefreshItemLayout(previewReward);
			FunctionalItem.FunctionButton.SetFunction(FunctionExecute);
		}
	}

	protected override void OnRefreshView()
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		Nullable scratchCardActivityConfig = ScratchTicketData.GetScratchCardActivityConfig();
		if (scratchCardActivityConfig.HasValue)
		{
			bool flag = ScratchTicketData.IsUnLock();
			bool preGuideQuestFinishState = ScratchTicketData.GetPreGuideQuestFinishState();
			bool flag2 = ScratchTicketData.IsAllRoundFinish();
			FunctionalItem.SetPanelConditionVisible(!flag);
			RefreshTimerText();
			if (!flag)
			{
				FunctionalItem.SetPerformanceConditionLock(ScratchTicketData.ConditionGroupId, ScratchTicketData.Id);
			}
			FunctionalItem.FunctionButton.SetUiActive(flag);
			string showText = (preGuideQuestFinishState ? "ScratchCardActivity_JoinIn02" : "ScratchCardActivity_JoinIn01");
			FunctionalItem.FunctionButton.SetShowText(showText);
			FunctionalItem.FunctionButton.SetRedDotVisible(ScratchTicketData.RedPointShowState);
			DescriptionItem.SetUiActive(!preGuideQuestFinishState);
			GetItem(9).SetUIActive(preGuideQuestFinishState & flag2);
			GetItem(4).SetUIActive(preGuideQuestFinishState);
			List<ScratchTicketRoundData> roundDataList = ScratchTicketData.GetRoundDataList();
			RoundLayout.RefreshByData(roundDataList);
			if (preGuideQuestFinishState && !flag2)
			{
				List<ScratchTicketConditionData> conditionDataList = ScratchTicketData.GetConditionDataList();
				ConditionLayout.RefreshByData(conditionDataList);
				EventSystem instance = EventSystem.Instance;
				ScratchCardActivityRe value = scratchCardActivityConfig.Value;
				instance.Emit(EEventName.SetActivityViewCurrency, (IReadOnlyList<int>)new _003C_003Ez__ReadOnlySingleElementList<int>(value.ItemId));
			}
			GetItem(11).SetUIActive(!flag2);
			ScratchTicketRoundData firstProgressRoundData = ScratchTicketData.GetFirstProgressRoundData();
			if (firstProgressRoundData != null)
			{
				ScratchCardRoundRe value2 = firstProgressRoundData.Config.Value;
				string togRoundIcon = value2.TogRoundIcon;
				SetSpriteByPath(togRoundIcon, GetSprite(10), setSize: false);
			}
		}
	}

	private void RefreshTimerText()
	{
		string item = GetTimeVisibleAndRemainTime().Item2;
		TitleItem.SetTimeTextByText(item);
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			if (!ScratchTicketData.ActivityHasClick())
			{
				ScratchTicketData.ClickRedDot();
			}
			if (!ScratchTicketData.GetPreGuideQuestFinishState())
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, ScratchTicketData.GetUnFinishPreGuideQuestId());
			}
			else
			{
				Nullable scratchCardActivityConfig = ScratchTicketData.GetScratchCardActivityConfig();
				ScratchCardActivityRe value = scratchCardActivityConfig.Value;
				if (value.JumpId == 0)
				{
					UiManager.Instance.OpenView(EUiViewName.ScratchTicketMainView, ScratchTicketData);
				}
				else
				{
					value = scratchCardActivityConfig.Value;
					SkipTaskManager.RunByConfigId(value.JumpId);
				}
			}
		});
	}
}
