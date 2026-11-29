using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchMainView : UiViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int ItemLimitRewardBtn = 1;

		public const int ItemPermanentRewardBtn = 2;

		public const int ItemSkillBtn = 3;

		public const int ItemHandBookBtn = 4;

		public const int ItemTechnologyBtn = 5;

		public const int DungeonSelectBtn = 6;

		public const int TextDungeonSelectBtn = 7;

		public const int ItemHasRecord = 8;

		public const int ItemDungeonSelectRedDot = 9;

		public const int ItemMask = 10;
	}

	private FloroRanchActivityData? ActivityData;

	private ButtonItem? LimitRewardBtn;

	private ButtonItem? PermanentRewardBtn;

	private ButtonItem? SkillBtn;

	private ButtonItem? HandBookBtn;

	private ButtonItem? TechnologyBtn;

	private TimerHandle? TimerHandle;

	private bool IsRequesting;

	public FloroRanchMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnDungeonSelectBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		new PopupCaptionItem(GetItem(0)).SetCloseCallBack(OnCloseBtnClick);
		ActivityData = FloroRanchModel.Instance.GetActivityData();
		LimitRewardBtn = new ButtonItem(GetItem(1));
		LimitRewardBtn.SetFunction(OnLimitRewardBtnClick);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(ActivityData.IsInLimitTime());
		}
		PermanentRewardBtn = new ButtonItem(GetItem(2));
		PermanentRewardBtn.SetFunction(OnPermanentRewardBtnClick);
		SkillBtn = new ButtonItem(GetItem(3));
		SkillBtn.SetFunction(OnSkillBtnClick);
		HandBookBtn = new ButtonItem(GetItem(4));
		HandBookBtn.SetFunction(OnHandBookBtnClick);
		TechnologyBtn = new ButtonItem(GetItem(5));
		TechnologyBtn.SetFunction(OnTechnologyBtnClick);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FloroRanchDataRedDot, (Action)OnRefreshData);
		EventSystem.Instance.Add(EEventName.FloroRanchSettlement, (Action)OnFloroRanchSettlement);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FloroRanchDataRedDot, (Action)OnRefreshData);
		EventSystem.Instance.Remove(EEventName.FloroRanchSettlement, (Action)OnFloroRanchSettlement);
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnBeforeShow()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		RefreshView();
		RefreshTimeText();
		RefreshData();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshTimeText();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RefreshData()
	{
		bool redDotVisible = ActivityData.IsSkillHasRedDot();
		SkillBtn?.SetRedDotVisible(redDotVisible);
		HandBookBtn?.SetRedDotVisible(ActivityData.IsHandBookHasRedDot());
		string technologyProgress = ActivityData.GetTechnologyProgress();
		TechnologyBtn?.SetText(technologyProgress);
		TechnologyBtn?.SetRedDotVisible(ActivityData.HasAnyTechPointCanUnlock());
	}

	public void RefreshView()
	{
		string permanentRewardProgress = ActivityData.GetPermanentRewardProgress();
		PermanentRewardBtn?.SetText(permanentRewardProgress);
		PermanentRewardBtn?.SetRedDotVisible(ActivityData.IsPermanentTaskHasRedDot());
		LimitRewardBtn?.SetRedDotVisible(ActivityData.IsLimitTaskHasRedDot());
		string handBookProgress = ActivityData.GetHandBookProgress();
		HandBookBtn?.SetText(handBookProgress);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(ActivityData.IsDungeonHasRedDot());
		}
		bool flag = ActivityData.HasUnFinishedSubIns();
		string textStringId = (flag ? "Farm_ContinueGame" : "Farm_NewGame");
		LguiUtil.Instance.SetLocalTextNew(GetText(7), textStringId);
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}

	private void RefreshTimeText()
	{
		if (!ActivityData.IsInLimitTime() && TimerHandle != null)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(ActivityData.IsInLimitTime());
			}
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.GetLimitTimeActivityEndTime(), "{0}");
		LimitRewardBtn?.SetText(remainTimeText);
	}

	protected override void OnBeforeHide()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		IsRequesting = false;
	}

	private void OnRefreshData()
	{
		RefreshData();
	}

	private void OnFloroRanchSettlement()
	{
		RefreshView();
	}

	private void OnRefreshCommonActivityRedDot(int _)
	{
		RefreshView();
	}

	private void OnLimitRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchLimitRewardView);
	}

	private void OnPermanentRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchPermanentRewardView);
	}

	private void OnSkillBtnClick(int _)
	{
		FloroRanchSkillViewParam floroRanchSkillViewParam = new FloroRanchSkillViewParam
		{
			CanSelect = false,
			ActivityDataType = EFloroRanchActivityDataType.Normal
		};
		UiManager.Instance.OpenView(EUiViewName.FloroRanchSkillView, floroRanchSkillViewParam);
	}

	private void OnHandBookBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchHandBookView);
	}

	private void OnTechnologyBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchTechnologyView);
	}

	private void OnDungeonSelectBtnClick()
	{
		if (IsRequesting)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
		}
		else if (ActivityData.HasUnFinishedSubIns())
		{
			FloroRanchSubDungeonData subDungeonData = ActivityData.GetUnFinishedSubDungeonData();
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchArchive);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(ActivityData.GetFloroRanchDungeonData(subDungeonData.InstanceId).GetDungeonName(), (string)null);
			EFloroRanchDifficulty difficulty = (EFloroRanchDifficulty)subDungeonData.Difficulty;
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(FloroRanchDefine.FloroRanchDifficultyTextId[difficulty], (string)null);
			int savedStage = ActivityData.GetSavedStage();
			confirmBoxDataNew.SetTextArgs(localTextNew, localTextNew2, savedStage.ToString());
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			IsRequesting = true;
			bool isConfirmed = false;
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				isConfirmed = true;
				FloroRanchController.Instance.SendFloroRanchAbandonArchiveRequest(ActivityData.Id, subDungeonData.Id, (FloroRanchSettleResponse? _) =>
				{
					IsRequesting = false;
					UiManager.Instance.OpenView(EUiViewName.FloroRanchDungeonSelectView);
				});
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				isConfirmed = true;
				FloroRanchController.Instance.SendFloroRanchStartPlayRequest(ActivityData.Id, subDungeonData.Id, null, null, (FloroRanchStartPlayResponse? response) =>
				{
					if (response == null)
					{
						IsRequesting = false;
					}
				});
			};
			confirmBoxDataNew.DestroyFunction = () =>
			{
				if (!isConfirmed)
				{
					IsRequesting = false;
				}
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.FloroRanchDungeonSelectView);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
