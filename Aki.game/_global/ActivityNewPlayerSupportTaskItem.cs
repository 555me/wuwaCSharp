using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityNewPlayerSupportTaskItem : GridProxyAbstract<IActivityNewPlayerSupportTaskItemData>
{
	private static class EComponentType
	{
		public const int TaskItem = 0;

		public const int LockItem = 1;

		public const int ReceiveItem = 2;

		public const int TaskTxt = 3;

		public const int TrialRoleTex = 4;

		public const int TrialRoleMarkImg = 5;

		public const int RewardLayout = 6;

		public const int RewardItem = 7;

		public const int ReceiveBtn = 8;

		public const int FunctionBtn = 9;

		public const int ReceivedItem = 10;

		public const int TrialRoleBtn = 11;

		public const int DotItem1 = 12;

		public const int DotItem2 = 13;

		public const int LineItem1 = 14;

		public const int LineItem2 = 15;

		public const int TrialRoleNormalItem = 16;

		public const int TrialRoleReceiveItem = 17;
	}

	private IActivityNewPlayerSupportTaskItemData? Data;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIVerticalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnFunctionClick)),
			(8, new Action(OnReceiveClick)),
			(11, new Action(OnRoleClick))
		};
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetVerticalLayout(6), CreateLayoutItem);
	}

	public override void Refresh(IActivityNewPlayerSupportTaskItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshRewardView();
		RefreshTrialRoleView();
	}

	private void RefreshRewardView()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		ActivityNewPlayerSupportTaskData taskData = Data.TaskData;
		bool isReceived = taskData.IsTaskReceived();
		bool flag = taskData.CanReceiveReward();
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(taskData.IsTaskRunning());
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(taskData.CanReceiveReward());
		GetItem(10).SetUIActive(isReceived);
		GetItem(2).SetUIActive(flag);
		GetItem(1).SetUIActive(!flag);
		List<TItem> rewardList = taskData.GetRewardList();
		RewardLayout?.RefreshByData(rewardList, () =>
		{
			foreach (CommonItemSmallItemGrid layoutItem in RewardLayout.GetLayoutItemList())
			{
				layoutItem.SetReceivedVisible(isReceived);
			}
		});
	}

	private void RefreshTrialRoleView()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		ActivityNewPlayerSupportTaskData taskData = Data.TaskData;
		bool flag = taskData.IsTaskReceived();
		bool flag2 = taskData.CanReceiveReward();
		int taskTarget = taskData.GetTaskTarget();
		UUIText? text = GetText(3);
		text.SetText(taskTarget.ToString(), true);
		FColor color = (flag2 ? ActivityNewPlayerSupportDefine.FinishTaskTextColor : ActivityNewPlayerSupportDefine.NormalTaskTextColor);
		((UUIItem)text).SetColor(color);
		bool showDecoration = Data.ShowDecoration;
		GetItem(12).SetUIActive(!flag);
		GetItem(13).SetUIActive(flag);
		GetItem(14).SetUIActive(!flag & showDecoration);
		GetItem(15).SetUIActive(flag & showDecoration);
		GetItem(16).SetUIActive(!flag2);
		GetItem(17).SetUIActive(flag2);
		NewPlayerSupportTask taskConfig = taskData.TaskConfig;
		int trialRoleGroupId = taskConfig.TrialRoleGroupId;
		IReadOnlyList<TrialRoleInfo> trialRoleConfigsByGroupId = TrialRoleConfig.Instance.GetTrialRoleConfigsByGroupId(trialRoleGroupId);
		if (trialRoleConfigsByGroupId != null)
		{
			RoleConfig instance = RoleConfig.Instance;
			TrialRoleInfo val = trialRoleConfigsByGroupId[0];
			Nullable roleConfig = instance.GetRoleConfig(val.ParentId);
			if (roleConfig.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				string roleHeadIconCircle = value.RoleHeadIconCircle;
				UUITexture? texture = GetTexture(4);
				value = roleConfig.Value;
				SetRoleIcon(roleHeadIconCircle, texture, value.Id);
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(RoleUtils.GetTrialRoleLabelIconByType(ETrialRoleType.NewbieSupportTrial));
				SetSpriteByPath(resourcePath, GetSprite(5), setSize: false);
			}
		}
	}

	private void OnFunctionClick()
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.AdventureGuide))
		{
			FunctionController.Instance.OpenFunctionRelateView(EFunctionType.AdventureGuide);
			return;
		}
		int? num = ActivityNewPlayerSupportController.Instance.ActivityData?.GetFirstUnFinishMainQuestId();
		UiManager.Instance.OpenView(EUiViewName.QuestView, num.Value);
	}

	private void OnReceiveClick()
	{
		ActivityNewPlayerSupportTaskData taskData = Data.TaskData;
		if (taskData.CanReceiveReward())
		{
			ActivityNewPlayerSupportController.Instance?.RequestRewardTask(taskData.Id, receiveAll: true);
		}
	}

	private void OnRoleClick()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		NewPlayerSupportTask taskConfig = Data.TaskData.TaskConfig;
		int trialRoleGroupId = taskConfig.TrialRoleGroupId;
		ActivityNewPlayerSupportController.Instance.OpenTrialRoleView(trialRoleGroupId);
	}

	private CommonItemSmallItemGrid CreateLayoutItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public UUIItem? GetReceiveBtn()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(8);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).RootUIComp.Get();
	}
}
