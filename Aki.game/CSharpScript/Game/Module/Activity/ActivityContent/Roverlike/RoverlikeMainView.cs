using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeMainView : UiViewBase
{
	private class EComponents
	{
		public const int UiItemCaption = 0;

		public const int UiItemBtnReward = 1;

		public const int UiItemBtnShop = 2;

		public const int BtnSkillTree = 3;

		public const int BtnAchieve = 4;

		public const int PnlEquippment = 5;

		public const int BtnEntrance = 6;

		public const int PnlLight = 7;

		public const int PnlDark = 8;

		public const int TxtTime = 9;

		public const int PnlLightMale = 10;

		public const int PnlLightFemale = 11;

		public const int PnlDarkMale = 12;

		public const int PnlDarkFemale = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeMainView roverlikeMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeMainView.Caption = new PopupCaptionItem(roverlikeMainView.GetItem(0));
					roverlikeMainView.BtnSkillTree = new ButtonItem(roverlikeMainView.GetItem(3));
					roverlikeMainView.BtnAchieve = new ButtonItem(roverlikeMainView.GetItem(4));
					roverlikeMainView.BtnEntrance = new RoverlikeEntranceButton(roverlikeMainView.GetItem(6));
					roverlikeMainView.ShopRewardBtn = new RoverlikeShopRewardButton();
					roverlikeMainView.QuestRewardBtn = new RoverlikeQuestRewardButton();
					roverlikeMainView.EquipmentPanel = new RoverlikeEquipmentPanel();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roverlikeMainView.ShopRewardBtn.CreateThenShowByActorAsync(((UActorComponent)roverlikeMainView.GetItem(2)).GetOwner()),
						roverlikeMainView.QuestRewardBtn.CreateThenShowByActorAsync(((UActorComponent)roverlikeMainView.GetItem(1)).GetOwner()),
						roverlikeMainView.EquipmentPanel.CreateThenShowByActorAsync(((UActorComponent)roverlikeMainView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private PopupCaptionItem? Caption;

	private RoverlikeShopRewardButton? ShopRewardBtn;

	private RoverlikeQuestRewardButton? QuestRewardBtn;

	private ButtonItem? BtnSkillTree;

	private ButtonItem? BtnAchieve;

	private RoverlikeEntranceButton? BtnEntrance;

	private RoverlikeEquipmentPanel? EquipmentPanel;

	private RoverlikeActivityData? ActivityData => RoverlikeActivityController.Instance.GetCurrentActivityData();

	public RoverlikeMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoverlikeEquippedLootChange, (Delegate)new Action<int>(OnEquippedLootChange));
		EventSystem.Instance.Add(EEventName.RoverlikeLootInfoUpdate, (Action)OnLootInfoUpdate);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Caption.SetCloseCallBack(OnClickClose);
		Caption.SetHelpCallBack(OnClickHelp);
		BtnSkillTree.SetFunction((int _) =>
		{
			OnClickTalentTree();
		});
		BtnAchieve.SetFunction((int _) =>
		{
			OnClickHandBook();
		});
		BtnEntrance.SetFunction((int _) =>
		{
			OnClickEntrance();
		});
	}

	protected override void OnBeforeShow()
	{
		RefreshRemainTime();
		RefreshEntranceButton();
		RefreshRoleStand();
		RefreshRewardProgress();
		RefreshTalentTreeRedDot();
		RefreshEntranceRedDot();
		RefreshHandBookRedDot();
		QuestRewardBtn?.BindRedDot();
		ShopRewardBtn?.BindRedDot();
		SplashScreenController.Instance.FinishCurTask();
		EquipmentPanel?.Refresh();
	}

	protected override void OnAfterShow()
	{
		RoverlikeController.Instance.PlayMainViewUnlockFlow();
	}

	protected override void OnBeforeHide()
	{
		QuestRewardBtn?.UnBindRedDot();
		ShopRewardBtn?.UnBindRedDot();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoverlikeEquippedLootChange, (Delegate)new Action<int>(OnEquippedLootChange));
		EventSystem.Instance.Remove(EEventName.RoverlikeLootInfoUpdate, (Action)OnLootInfoUpdate);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	private void OnEquippedLootChange(int lootId)
	{
		EquipmentPanel?.Refresh();
	}

	private void OnLootInfoUpdate()
	{
		EquipmentPanel?.Refresh();
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == ActivityData?.Id)
		{
			RefreshTalentTreeRedDot();
			RefreshEntranceRedDot();
			RefreshHandBookRedDot();
			EquipmentPanel?.Refresh();
		}
	}

	private void RefreshTalentTreeRedDot()
	{
		bool redDotVisible = ActivityData?.TalentTreeData.IsTalentTreeHasRedDot() ?? false;
		BtnSkillTree?.SetRedDotVisible(redDotVisible);
	}

	private void RefreshHandBookRedDot()
	{
		bool redDotVisible = ActivityData?.HasNewBlessUnlockRedDot() ?? false;
		BtnAchieve?.SetRedDotVisible(redDotVisible);
	}

	private void RefreshEntranceRedDot()
	{
		BtnEntrance?.RefreshNewLevelUnlockRedDot(ActivityData);
	}

	private void RefreshRemainTime()
	{
		UUIText text = GetText(9);
		if (text != null)
		{
			RoverlikeActivityData activityData = ActivityData;
			if (activityData == null)
			{
				text.SetText("", true);
				return;
			}
			string item = ActivityModel.Instance.GetTimeVisibleAndRemainTime(activityData).Item2;
			text.SetText(item, true);
		}
	}

	private void RefreshEntranceButton()
	{
		BtnEntrance.RefreshSaveInfo(ActivityData);
	}

	private bool HasSaveProgress()
	{
		return ActivityData?.HasSaveProgress() ?? false;
	}

	private void RefreshRoleStand()
	{
		bool flag = RoverlikeModel.Instance.GetLastPassRoleTypeId() == 2;
		bool flag2 = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(10);
		if (item3 != null)
		{
			item3.SetUIActive(!flag & flag2);
		}
		UUIItem? item4 = GetItem(11);
		if (item4 != null)
		{
			item4.SetUIActive(!flag && !flag2);
		}
		UUIItem? item5 = GetItem(12);
		if (item5 != null)
		{
			item5.SetUIActive(flag & flag2);
		}
		UUIItem? item6 = GetItem(13);
		if (item6 != null)
		{
			item6.SetUIActive(flag && !flag2);
		}
	}

	private void RefreshRewardProgress()
	{
		RefreshQuestProgress();
		RefreshShopProgress();
	}

	private void RefreshQuestProgress()
	{
		RoverlikeActivityData activityData = ActivityData;
		if (activityData != null)
		{
			var (curNum, totalNum) = activityData.GetQuestProgress();
			QuestRewardBtn?.SetProgressNumText(curNum, totalNum);
		}
	}

	private void RefreshShopProgress()
	{
		RoverlikeActivityData activityData = ActivityData;
		if (activityData != null)
		{
			var (curNum, totalNum) = activityData.GetShopProgress();
			ShopRewardBtn?.SetProgressNumText(curNum, totalNum);
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(642);
	}

	private void OnClickTalentTree()
	{
		UiManager.Instance.OpenView(EUiViewName.RoverlikeTalentTreeView);
	}

	private void OnClickHandBook()
	{
		UiManager.Instance.OpenView(EUiViewName.RoverlikeHandBookView, EUiTabViewName.RoverlikeOutsideBlessTabView);
	}

	private void OnClickEntrance()
	{
		RoverlikeActivityData? activityData = ActivityData;
		int? num;
		if (activityData == null)
		{
			num = null;
		}
		else
		{
			RoverRogueHistoryInsInfo? historyInsInfo = activityData.HistoryInsInfo;
			num = ((historyInsInfo != null) ? new int?(historyInsInfo.CurInsId) : ((int?)null));
		}
		int? num2 = num;
		int saveInsId = num2.GetValueOrDefault();
		if (HasSaveProgress() && saveInsId > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoverRogueSaveEnterConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				ContinueWithSave(saveInsId);
			};
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				SettleSave(saveInsId);
			};
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			EnterNewGame();
		}
	}

	private void ContinueWithSave(int saveInsId)
	{
		RoverlikeController.Instance.RoverRogueReChallengeRequest(saveInsId, (bool success) =>
		{
			if (!success)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)100, "RoverlikeMainView 续档进入失败", new ReadOnlySpan<(string, object)>(("InstId", (object)saveInsId)));
			}
		});
	}

	private void SettleSave(int saveInsId)
	{
		int? currentActivityId = RoverlikeActivityController.Instance.GetCurrentActivityId();
		if (!currentActivityId.HasValue || currentActivityId == 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)100, "RoverlikeMainView 存档结算失败:无活动Id", new ReadOnlySpan<(string, object)>(("InstId", (object)saveInsId)));
			return;
		}
		RoverlikeController.Instance.RoverRogueResultRequest(currentActivityId.Value, saveInsId, (bool success) =>
		{
			if (success)
			{
				RefreshEntranceButton();
			}
		});
	}

	private void EnterNewGame()
	{
		if (RoverlikeActivityController.Instance == null)
		{
			UiManager.Instance.OpenView(EUiViewName.RoverlikeLevelSelectView);
			return;
		}
		RoverlikeController.Instance.RequestInsList(() =>
		{
			UiManager.Instance.OpenView(EUiViewName.RoverlikeLevelSelectView);
		});
	}
}
