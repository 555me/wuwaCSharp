using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseLevelDetailPanel : UiPanelBase
{
	private class ELevelDetailComponent
	{
		public const int TitleTxt = 0;

		public const int TopDescTxt = 1;

		public const int BuffPnl = 2;

		public const int BuffTitleTxt = 3;

		public const int BuffTipsBtn = 4;

		public const int ElementScorll = 5;

		public const int ElementItem = 6;

		public const int PhantomPnl = 7;

		public const int PhantomScroll = 8;

		public const int PhantomItem = 9;

		public const int BossPnl = 10;

		public const int BossScroll = 11;

		public const int BossItem = 12;

		public const int BestRecordPnl = 13;

		public const int BestRecordBtn = 14;

		public const int BestRecordTxt = 15;

		public const int LevelTipsPnl = 16;

		public const int LevelTipsTxt = 17;

		public const int MultiChallengeBtn = 18;

		public const int SingleChallengeBtn = 19;

		public const int LockPnl = 20;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseLevelDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseLevelDetailPanel towerDefenseLevelDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefenseLevelDetailPanel.LockPanel = new FunctionalPanelConditionLock();
					UniTask val = towerDefenseLevelDetailPanel.LockPanel.CreateByActorAsync(((UActorComponent)towerDefenseLevelDetailPanel.GetItem(20)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private const int CLICK_INSTANCE_BEGIN_BUTTON_CD = 500;

	private int CurrentInstanceId;

	private GenericScrollViewNew<TowerDefenseLevelDetailElementItem, string>? ElementScroll;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? PhantomScroll;

	private GenericScrollViewNew<TowerDefenseLevelBossItem, int>? BossScroll;

	private FunctionalPanelConditionLock? LockPanel;

	private ButtonItem? MultiChallengeBtn;

	private ButtonItem? SingleChallengeBtn;

	private bool ShouldShowSingleChallengeBtn;

	private double NextCanClickButtonTime;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnBuffTips));
		num++;
		span2[num] = (14, new Action(OnClickBtnBestRecord));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ElementScroll = new GenericScrollViewNew<TowerDefenseLevelDetailElementItem, string>(GetScrollViewWithScrollbar(5), () => new TowerDefenseLevelDetailElementItem());
		PhantomScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(8), () => new CommonItemSmallItemGrid());
		BossScroll = new GenericScrollViewNew<TowerDefenseLevelBossItem, int>(GetScrollViewWithScrollbar(11), () => new TowerDefenseLevelBossItem());
		MultiChallengeBtn = new ButtonItem(GetItem(18));
		MultiChallengeBtn.SetFunction((int _) =>
		{
			OnClickBtnMultiChallenge();
		});
		SingleChallengeBtn = new ButtonItem(GetItem(19));
		SingleChallengeBtn.SetFunction((int _) =>
		{
			OnClickBtnSingleChallenge();
		});
	}

	public void RefreshItem(int instanceId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		CurrentInstanceId = instanceId;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			InstanceDungeon value = config.Value;
			instance.SetLocalTextNew(text, value.MapName);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value = config.Value;
			instance2.SetLocalTextNew(text2, value.DungeonDesc);
		}
		Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId);
		bool flag;
		if (!towerDefenseInstanceByInstance.HasValue)
		{
			flag = TowerDefenseController.Instance.CheckIsInstanceUnlock(instanceId);
		}
		else
		{
			TowerDefenseController instance3 = TowerDefenseController.Instance;
			TowerDefenceInstance value2 = towerDefenseInstanceByInstance.Value;
			flag = instance3.CheckStageUnlockById(value2.Id);
		}
		bool unlocked = flag;
		RefreshLockPanel(instanceId, unlocked);
		TowerDefenseRecommendLevel towerDefenseRecommendLevel = TowerDefenseController.Instance.BuildRecommendLevelForInstanceDungeonEntranceData(instanceId);
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(towerDefenseRecommendLevel.Level > 0);
		}
		if (towerDefenseRecommendLevel.Level > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(17), towerDefenseRecommendLevel.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(towerDefenseRecommendLevel.Level));
		}
		RefreshBestRecordPanel(instanceId);
		RefreshBuffPanel(instanceId);
		RefreshPhantomPanel(instanceId);
		RefreshBossPanel(instanceId);
	}

	private void RefreshLockPanel(int instanceId, bool unlocked)
	{
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(!unlocked);
		}
		RefreshChallengeButtonsVisibility(instanceId, unlocked);
		RefreshChallengeBtnMatchingState();
		if (!unlocked && LockPanel != null)
		{
			LockPanel.SetSpriteVisible(bVisible: true);
			LockPanel.SetButtonVisible(bVisible: false);
			string unlockConditionGroupHintText = InstanceDungeonConfig.Instance.GetUnlockConditionGroupHintText(instanceId);
			if (!string.IsNullOrEmpty(unlockConditionGroupHintText))
			{
				LockPanel.SetTextByTextId(unlockConditionGroupHintText);
			}
		}
	}

	private void RefreshChallengeButtonsVisibility(int instanceId, bool unlocked)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		if (!unlocked)
		{
			ShouldShowSingleChallengeBtn = false;
			MultiChallengeBtn?.SetUiActive(visibility: false);
			SingleChallengeBtn?.SetUiActive(visibility: false);
			return;
		}
		if (GameModeModel.Instance.IsMulti && !OnlineModel.Instance.GetIsMyTeam())
		{
			ShouldShowSingleChallengeBtn = false;
			MultiChallengeBtn?.SetUiActive(visibility: false);
			SingleChallengeBtn?.SetUiActive(visibility: false);
			return;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		int num;
		if (!config.HasValue)
		{
			num = 1;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = (int)valueOrDefault.OnlineType;
		}
		InstOnlineType val = (InstOnlineType)num;
		bool isMulti = GameModeModel.Instance.IsMulti;
		bool flag = false;
		bool flag2 = false;
		if ((int)val == 1)
		{
			flag = false;
			flag2 = true;
		}
		else if ((int)val == 2)
		{
			flag = true;
			flag2 = isMulti;
		}
		else
		{
			flag = true;
			flag2 = true;
		}
		ShouldShowSingleChallengeBtn = flag2;
		MultiChallengeBtn?.SetUiActive(flag);
		SingleChallengeBtn?.SetUiActive(flag2);
		if (flag2 & isMulti)
		{
			SingleChallengeBtn?.SetLocalTextNew("AbyssMPChallenge");
		}
	}

	public void RefreshChallengeBtnMatchingState()
	{
		bool flag = InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching;
		SingleChallengeBtn?.SetUiActive(ShouldShowSingleChallengeBtn && !flag);
		MultiChallengeBtn?.SetLocalTextNew(flag ? "MultRacing_Button_Matching" : "MultRacing_Button_Match");
		MultiChallengeBtn?.SetEnableClick(!flag);
		SingleChallengeBtn?.SetEnableClick(!flag);
	}

	private void RefreshBestRecordPanel(int instanceId)
	{
		TowerDefenseRankGlobalData rankData = TowerDefenseModel.Instance.RankData;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		if (!rankData.HasOwnRecord(instanceId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "ChallengeOL_Norecord");
			return;
		}
		string bestRecordText = rankData.GetBestRecordText(instanceId);
		LguiUtil.Instance.SetLocalTextNew(GetText(15), "ChallengeOL_Bestrecord", new _003C_003Ez__ReadOnlySingleElementList<object>(bestRecordText));
	}

	private void RefreshBossPanel(int instanceId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId);
		int num;
		if (towerDefenseInstanceByInstance.HasValue)
		{
			TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
			num = (value.BossRush ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		List<int> list = new List<int>();
		if (num != 0 && config.HasValue)
		{
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				InstanceDungeon value2 = config.Value;
				if (num3 >= value2.MonsterPreviewLength)
				{
					break;
				}
				value2 = config.Value;
				list.Add(value2.MonsterPreview(num2));
				num2++;
			}
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(list.Count > 0);
		}
		BossScroll?.RefreshByData(list);
	}

	private void RefreshPhantomPanel(int instanceId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId);
		List<TItem> list;
		if (towerDefenseInstanceByInstance.HasValue)
		{
			TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
			if (value.BossRush)
			{
				list = new List<TItem>();
				goto IL_003b;
			}
		}
		list = TowerDefenseController.Instance.BuildPhantomForInstanceDungeonEntranceData(instanceId);
		goto IL_003b;
		IL_003b:
		List<TItem> list2 = list;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(list2.Count > 0);
		}
		PhantomScroll?.RefreshByData(list2, () =>
		{
			foreach (CommonItemSmallItemGrid scrollItem in PhantomScroll.GetScrollItemList())
			{
				scrollItem.SetQuality();
				scrollItem.SetExtendToggleEnable(bEnable: false);
			}
		});
	}

	private void RefreshBuffPanel(int instanceId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		string text;
		InstanceDungeon value;
		if (!config.HasValue)
		{
			text = "";
		}
		else
		{
			value = config.Value;
			text = value.MonsterTips ?? "";
		}
		int num;
		if (config.HasValue)
		{
			value = config.Value;
			num = ((value.MonsterPreviewLength > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		List<string> list = new List<string>();
		string[] array = text.Split('\n');
		foreach (string text2 in array)
		{
			if (text2.Length > 0)
			{
				list.Add(text2);
			}
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive((list.Count > 0) | flag);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "PrefabTextItem_2611535427_Text");
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		ElementScroll?.RefreshByData(list);
	}

	private void OnClickBtnBuffTips()
	{
		if (CurrentInstanceId > 0)
		{
			InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam param = new InstanceDungeonMonsterView.InstanceDungeonMonsterViewOpenParam
			{
				InstanceId = CurrentInstanceId,
				InfoType = InstanceDungeonBuffItem.EBuffInfoType.Buff
			};
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, param);
		}
	}

	private void OnClickBtnBestRecord()
	{
		if (CurrentInstanceId > 0)
		{
			TowerDefenseRankViewModelV2 towerDefenseRankViewModelV = new TowerDefenseRankViewModelV2();
			towerDefenseRankViewModelV.InstanceId = CurrentInstanceId;
			UiManager.Instance.OpenView(EUiViewName.TowerDefenseRankViewV2, towerDefenseRankViewModelV);
		}
	}

	private bool GetIsAllowedClickBegin()
	{
		if (NextCanClickButtonTime > TimeUtil.Instance.GetServerTimeStamp())
		{
			return false;
		}
		NextCanClickButtonTime = TimeUtil.Instance.GetServerTimeStamp() + 500.0;
		return true;
	}

	private bool CheckOnlineChallengeGuard()
	{
		if (!OnlineController.Instance.ShowTipsWhenOnlineDisabled())
		{
			return false;
		}
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanChallenge(CurrentInstanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonLackChallengeTimes");
			return false;
		}
		if (RoleController.Instance.IsInRoleTrial())
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			return false;
		}
		if (!FunctionModel.Instance.IsOpen(EFunctionType.Online))
		{
			ScrollingTipsController.Instance.ShowTipsById("IsNotOpenOnline");
			return false;
		}
		if (InstanceDungeonController.Instance.IsForbidDungeon(CurrentInstanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
			return false;
		}
		return true;
	}

	private bool CheckSoloChallengeGuard()
	{
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanChallenge(CurrentInstanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonLackChallengeTimes");
			return false;
		}
		if (RoleController.Instance.IsInRoleTrial())
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			return false;
		}
		if (InstanceDungeonController.Instance.IsForbidDungeon(CurrentInstanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
			return false;
		}
		return true;
	}

	private void OnClickBtnMultiChallenge()
	{
		if (CurrentInstanceId <= 0 || !GetIsAllowedClickBegin() || !CheckOnlineChallengeGuard())
		{
			return;
		}
		BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
		InstanceDungeonModel.Instance.InstanceContinue = false;
		if (GameModeModel.Instance.IsMulti)
		{
			int currentTeamSize = OnlineModel.Instance.GetCurrentTeamSize();
			if (currentTeamSize <= 1)
			{
				InstanceDungeonEntranceController.Instance.StartMatchRequest(CurrentInstanceId);
			}
			else if (currentTeamSize < OnlineModel.Instance.TeamMaxSize)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceDungeonMatchStart);
				confirmBoxDataNew.IsEscViewTriggerCallBack = false;
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					InstanceDungeonEntranceController.Instance.StartMatchRequest(CurrentInstanceId, inviteTeamWorld: true);
				};
				confirmBoxDataNew.FunctionMap[1] = () =>
				{
					InstanceDungeonEntranceController.Instance.StartMatchRequest(CurrentInstanceId);
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("CanNotMatching");
			}
		}
		else
		{
			InstanceDungeonEntranceController.Instance.StartMatchRequest(CurrentInstanceId);
		}
	}

	private void OnClickBtnSingleChallenge()
	{
		if (CurrentInstanceId <= 0 || !GetIsAllowedClickBegin())
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			if (!CheckOnlineChallengeGuard())
			{
				return;
			}
			BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
			InstanceDungeonModel.Instance.InstanceContinue = false;
			InstanceDungeonEntranceModel.Instance.SetMatchingId(CurrentInstanceId);
			if (OnlineModel.Instance.GetCurrentTeamSize() <= 1)
			{
				InstanceDungeonEntranceController.Instance.TeamChallengeRequest(CurrentInstanceId, isInviteTeammate: false);
				return;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceDungeonMultiStart);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				InstanceDungeonEntranceController.Instance.TeamChallengeRequest(CurrentInstanceId, isInviteTeammate: true);
			};
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				InstanceDungeonEntranceController.Instance.TeamChallengeRequest(CurrentInstanceId, isInviteTeammate: false);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (CheckSoloChallengeGuard())
		{
			BattleTeamModel.Instance.Context.SetMultiEntry(value: false);
			InstanceDungeonModel.Instance.InstanceContinue = false;
			InstanceDungeonEntranceModel.Instance.InstanceId = CurrentInstanceId;
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		}
	}
}
