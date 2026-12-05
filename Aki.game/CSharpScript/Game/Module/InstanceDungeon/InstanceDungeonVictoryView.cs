using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonVictoryView(UiViewInfo viewInfo) : CommonResultView(viewInfo)
{
	private int InstanceId;

	private readonly Dictionary<int, UUISprite> PlayerStateItemMap = new Dictionary<int, UUISprite>();

	private TItem[]? RewardItemList;

	private static readonly FColor ConditionTextColorRed = new FColor((byte)246, (byte)93, (byte)88, byte.MaxValue);

	private static readonly FColor ConditionTextColorWhite = new FColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private Nullable InstanceConfig
	{
		get
		{
			if (InstanceId == 0)
			{
				return null;
			}
			return InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		}
	}

	protected override void OnStart()
	{
		InstanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		base.OnStart();
		if (UiManager.Instance.IsViewShow(EUiViewName.ReviveView))
		{
			UiManager.Instance.CloseView(EUiViewName.ReviveView);
		}
		if (GameModeModel.Instance.IsMulti)
		{
			UpdateOnlineTeamPlayer();
		}
	}

	private List<CommonResultButtonData> CreateInstanceDungeonCommonButtonData()
	{
		return new List<CommonResultButtonData>(2)
		{
			[0] = CreateFirstButtonData(),
			[1] = CreateSecondButtonData()
		};
	}

	private CommonResultButtonData CreateFirstButtonData()
	{
		CommonResultButtonData commonResultButtonData = new CommonResultButtonData();
		commonResultButtonData.SetRefreshCallBack((CommonResultButton button) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			button.SetBtnText("ButtonTextExit");
			InstanceDungeon value = InstanceConfig.Value;
			int autoLeaveTime = value.AutoLeaveTime;
			button.SetFloatTextWithTimer(autoLeaveTime, canClickDuringTimer: true, "InstanceDungeonLeftTimeToAutoLeave");
		});
		commonResultButtonData.SetClickCallBack(OnClickBtnLeave);
		return commonResultButtonData;
	}

	private CommonResultButtonData CreateSecondButtonData()
	{
		CommonResultButtonData commonResultButtonData = new CommonResultButtonData();
		commonResultButtonData.SetRefreshCallBack((CommonResultButton button) =>
		{
			button.SetBtnText("ButtonTextRetry");
			if (GameModeModel.Instance.IsMulti)
			{
				if (CreatureModel.Instance.IsMyWorld())
				{
					button.SetBtnText("ContinueChallenge");
				}
				else
				{
					button.SetBtnText("SuggestContinueChallenge");
				}
			}
			UpdateButtonPowerTips(button);
		});
		commonResultButtonData.SetClickCallBack(OnClickBtnAgain);
		return commonResultButtonData;
	}

	private void UpdateButtonPowerTips(CommonResultButton button)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		int? instancePowerCost = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(InstanceId);
		if ((instancePowerCost.HasValue && instancePowerCost.GetValueOrDefault() > 0) || 1 == 0)
		{
			int powerCount = PowerModel.Instance.PowerCount;
			button.SetTipsItem(5, powerCount.ToString());
			if (powerCount >= instancePowerCost)
			{
				button.SetTipsItemTextColor(ConditionTextColorWhite);
			}
			else
			{
				button.SetTipsItemTextColor(ConditionTextColorRed);
			}
		}
	}

	protected override void OnAfterShow()
	{
		UpdateView();
	}

	protected override void OnBeforeDestroy()
	{
		ItemHintModel.Instance.CleanItemRewardList();
		PlayerStateItemMap.Clear();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, EContinuingChallenge>(EEventName.PlayerChallengeStateChange, OnlineTeamPlayerAccept);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, EContinuingChallenge>(EEventName.PlayerChallengeStateChange, OnlineTeamPlayerAccept);
	}

	private void UpdateView()
	{
		UpdateRewardPreview();
	}

	private void UpdateRewardPreview()
	{
		RewardItemList = InstanceDungeonEntranceModel.Instance.SettleRewardItemList;
		RewardLayout.RebuildLayoutByDataNew(RewardItemList);
	}

	protected override void SetupButtonFormat()
	{
		List<CommonResultButtonData> dataList = CreateInstanceDungeonCommonButtonData();
		RefreshButtonList(dataList);
	}

	private void OnClickBtnLeave()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool _) =>
		{
			if (UiManager.Instance.IsViewShow(ViewInfo.Name))
			{
				CloseMe();
			}
		}));
	}

	private void OnClickBtnAgain()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.IsMulti)
		{
			UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon(), (Action<bool>)((bool _) =>
			{
				if (UiManager.Instance.IsViewShow(ViewInfo.Name))
				{
					CloseMe();
				}
			}));
			return;
		}
		if (!OnlineModel.Instance.AllowInitiate)
		{
			ScrollingTipsController.Instance.ShowTipsById("CannotInvite");
			return;
		}
		bool flag = CreatureModel.Instance.IsMyWorld();
		double nextInitiateLeftTime = OnlineModel.Instance.NextInitiateLeftTime;
		if (nextInitiateLeftTime > 0.0)
		{
			if (flag)
			{
				ScrollingTipsController.Instance.ShowTipsById("NextInviteTime", TimeUtil.Instance.GetCoolDown(nextInitiateLeftTime));
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("NextSuggestTime", TimeUtil.Instance.GetCoolDown(nextInitiateLeftTime));
			}
		}
		else if (OnlineModel.Instance.GetContinuingChallengeConfirmState(PlayerInfoModel.Instance.GetId().Value) == EContinuingChallenge.Pending)
		{
			OnlineController.Instance.ApplyRechallengeRequest((ApplyRechallengeReason)0);
		}
		else if (flag)
		{
			OnlineController.Instance.InviteRechallengeRequest();
		}
		else
		{
			OnlineController.Instance.ApplyRechallengeRequest((ApplyRechallengeReason)0);
		}
	}

	private void UpdateOnlineTeamPlayer()
	{
		List<ScenePlayerData> allScenePlayers = CreatureModel.Instance.GetAllScenePlayers();
		if (allScenePlayers.Count <= 1)
		{
			GetItem(5).SetUIActive(false);
			return;
		}
		GetItem(5).SetUIActive(true);
		UUISprite sprite = GetSprite(6);
		UUISprite sprite2 = GetSprite(7);
		((UUIItem)sprite).SetUIActive(false);
		((UUIItem)sprite2).SetUIActive(false);
		int? id = PlayerInfoModel.Instance.GetId();
		foreach (ScenePlayerData item in allScenePlayers)
		{
			int playerId = item.GetPlayerId();
			if (playerId != id)
			{
				EContinuingChallenge? continuingChallengeConfirmState = OnlineModel.Instance.GetContinuingChallengeConfirmState(playerId);
				if (!((UUIItem)sprite).bIsUIActive)
				{
					((UUIItem)sprite).SetUIActive(true);
					SetTeamPlayerSprite(continuingChallengeConfirmState.Value, sprite);
					PlayerStateItemMap[playerId] = sprite;
				}
				else if (!((UUIItem)sprite2).bIsUIActive)
				{
					((UUIItem)sprite2).SetUIActive(true);
					SetTeamPlayerSprite(continuingChallengeConfirmState.Value, sprite2);
					PlayerStateItemMap[playerId] = sprite2;
				}
			}
		}
	}

	private void SetTeamPlayerSprite(EContinuingChallenge state, UUISprite playerSprite)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(OnlineDefine.onlineContinuingChallengeIcon[state]);
		if (!string.IsNullOrEmpty(resourcePath))
		{
			SetSpriteByPath(resourcePath, playerSprite, setSize: false);
		}
	}

	private void OnlineTeamPlayerAccept(int playerId, EContinuingChallenge state)
	{
		if (PlayerStateItemMap.TryGetValue(playerId, out UUISprite value))
		{
			SetTeamPlayerSprite(state, value);
		}
	}

	static InstanceDungeonVictoryView()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
	}
}
