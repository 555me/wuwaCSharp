using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class OnlineChallengeApplyView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EOnlineChallengeApplyView
	{
		RoleTexture = 0,
		PlayerName = 1,
		HandleBtn = 2,
		ApplySprite = 3,
		MoreSprite = 4,
		CountDown = 5,
		CountDownProgressBar = 6,
		MultipleApplyText = 7,
		CancelBtn = 8,
		TexturePc = 15,
		ThirdPartyItem = 16,
		ThirdPartyText = 17,
		ThirdPartyTexture = 18
	}

	private float CountDownNumber = -1f;

	private float CountDownNumberMax = -1f;

	private UUIText? CountDown;

	private UUISprite? CountDownBar;

	private bool IsViewClose;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickHandleBtn));
		num++;
		span2[num] = (8, new Action(OnClickCancelBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		((ULGUIBehaviour)GetButton(8)).GetRootComponent().SetUIActive(true);
		CountDown = GetText(5);
		CountDownBar = GetSprite(6);
		if (GameModeController.Instance.IsInInstance())
		{
			CountDownNumber = OnlineModel.Instance.ApplyCd;
			CountDownNumberMax = OnlineModel.Instance.ApplyCd;
			RefreshViewInInstance();
		}
		else
		{
			int value = ConfigCommonParamById.GetIntConfig("match_confirm_time_out_seconds").Value;
			CountDownNumber = value;
			CountDownNumberMax = value;
			RefreshViewOutInstance();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSuggestChallengePlayerInfo, (Action)OnRefreshSuggestChallengePlayerInfo);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, PlotNetworkStart);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSuggestChallengePlayerInfo, (Action)OnRefreshSuggestChallengePlayerInfo);
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(PlotNetworkStart));
	}

	protected override void OnTick(float delta)
	{
		if (IsViewClose)
		{
			return;
		}
		CountDownNumber -= delta * (float)TimeUtil.Instance.Millisecond;
		if (CountDownNumber <= 0f)
		{
			if (!GameModeController.Instance.IsInInstance())
			{
				InstanceDungeonEntranceController.Instance.TeamMatchAcceptInviteRequest(isAccept: false, isClickCancel: false);
			}
			else
			{
				OnlineController.Instance.ReceiveRechallengeRequest(isAccept: false, isClickCancel: false);
			}
			CloseMe();
			IsViewClose = true;
		}
		else
		{
			CountDown.SetText(TimeUtil.Instance.GetCoolDown(CountDownNumber), true);
			CountDownBar.SetFillAmount(CountDownNumber / CountDownNumberMax);
		}
	}

	private void RefreshViewInInstance()
	{
		UUIItem item = GetItem(3);
		UUIItem? item2 = GetItem(4);
		UUIText text = GetText(7);
		item.SetUIActive(true);
		item2.SetUIActive(false);
		if (!SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			if (CreatureModel.Instance.IsMyWorld())
			{
				LguiUtil.Instance.SetLocalText(text, "SuggestContinueChallenge");
			}
			else
			{
				LguiUtil.Instance.SetLocalText(text, "InviteContinueChallenge");
			}
		}
		else if (CreatureModel.Instance.IsMyWorld())
		{
			LguiUtil.Instance.SetLocalText(text, "SuggestChallengeAgain");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text, "InviteChallengeAgain");
		}
		int challengeApplyPlayerId = OnlineModel.Instance.ChallengeApplyPlayerId;
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(challengeApplyPlayerId);
		if (currentTeamListById == null)
		{
			Log.Instance.Error((ELogModule)44, (ELogAuthor)5, "未找到发起邀请的玩家", new ReadOnlySpan<(string, object)>(("playerId：", (object)challengeApplyPlayerId)));
			return;
		}
		GetText(1).SetText(currentTeamListById.Name, true);
		CountDown.SetText(TimeUtil.Instance.GetCoolDown(CountDownNumber), true);
		CountDownBar.SetFillAmount(CountDownNumber / CountDownNumberMax);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(currentTeamListById.HeadId, needLog: false);
		if (playerHeadData != null)
		{
			SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), GetTexture(0));
		}
		RefreshThirdPartyItem(currentTeamListById.ThirdPartyOnlineId, currentTeamListById.ThirdPartyUserId);
		RefreshPcItem(currentTeamListById.ThirdPartyOnlineId);
	}

	private void RefreshThirdPartyItem(string? onlineId, string? userId)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = userId != null && userId != "";
			UUIItem? item = GetItem(16);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			if (flag)
			{
				string text = onlineId ?? "";
				UUIText? text2 = GetText(17);
				if (text2 != null)
				{
					text2.SetText(text, true);
				}
			}
			string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Medium);
			SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(18));
			string thirdPartyTextColor = UiResourceConfig.Instance.GetThirdPartyTextColor(EConsoleColorSet.Set1);
			UUIText? text3 = GetText(17);
			if (text3 != null)
			{
				((UUIItem)text3).SetColor(FColor.FromHex(thirdPartyTextColor));
			}
		}
		else
		{
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private void RefreshPcItem(string? onlineId)
	{
		if (KuroSdkController.Instance?.NeedShowThirdPartyId() == true)
		{
			bool flag = onlineId != null && onlineId != "";
			UUIItem? item = GetItem(15);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(15);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private void RefreshViewOutInstance()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		UUIItem? item2 = GetItem(4);
		item.SetUIActive(true);
		item2.SetUIActive(false);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalText(text, "TeamLeaderInviteToInstance");
		UUIText? text2 = GetText(7);
		int instanceId = InstanceDungeonModel.Instance.GetInstanceId();
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.MapName, (string)null);
		localTextNew += OnlineModel.Instance.GetMultiInstanceRecommendLevelText(instanceId);
		text2.SetText(localTextNew, true);
		int ownerId = OnlineModel.Instance.OwnerId;
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(ownerId);
		if (currentTeamListById == null)
		{
			Log.Instance.Error((ELogModule)44, (ELogAuthor)5, "未找到发起邀请的玩家", new ReadOnlySpan<(string, object)>(("playerId：", (object)ownerId)));
			UUIItem? item3 = GetItem(16);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(15);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			return;
		}
		CountDown.SetText(TimeUtil.Instance.GetCoolDown(CountDownNumber), true);
		CountDownBar.SetFillAmount(CountDownNumber / CountDownNumberMax);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(currentTeamListById.HeadId, needLog: false);
		if (playerHeadData != null)
		{
			SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), GetTexture(0));
		}
		UUIItem? item5 = GetItem(16);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIItem? item6 = GetItem(15);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
	}

	private void OnClickHandleBtn()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			if (OnlineModel.Instance.GetContinuingChallengeConfirmState(PlayerInfoModel.Instance.GetId().Value) == EContinuingChallenge.Accept && OnlineModel.Instance.GetIsMyTeam())
			{
				OnlineController.Instance.InviteRechallengeRequest();
				return;
			}
			OnlineController.Instance.ReceiveRechallengeRequest(isAccept: true, isClickCancel: false);
		}
		else
		{
			InstanceDungeonEntranceController.Instance.TeamMatchAcceptInviteRequest(isAccept: true, isClickCancel: false);
		}
		CloseMe();
	}

	private void OnClickCancelBtn()
	{
		if (!GameModeController.Instance.IsInInstance())
		{
			InstanceDungeonEntranceController.Instance.TeamMatchAcceptInviteRequest(isAccept: false, isClickCancel: true);
		}
		else
		{
			OnlineController.Instance.ReceiveRechallengeRequest(isAccept: false, isClickCancel: true);
		}
		CloseMe();
	}

	private void OnRefreshSuggestChallengePlayerInfo()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			CountDownNumber = OnlineModel.Instance.ApplyCd;
			RefreshViewInInstance();
		}
		else
		{
			int value = ConfigCommonParamById.GetIntConfig("match_confirm_time_out_seconds").Value;
			CountDownNumber = value;
			RefreshViewOutInstance();
		}
	}

	private void PlotNetworkStart(PlotInfo plotInfo)
	{
		CloseMe();
	}
}
