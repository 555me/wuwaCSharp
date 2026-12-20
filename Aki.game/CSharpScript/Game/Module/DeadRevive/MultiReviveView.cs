using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class MultiReviveView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EOnlineInstanceDungeonDeathPanel
	{
		public const int TextTips = 0;

		public const int QuitButton = 1;

		public const int AgainButton = 2;

		public const int TeamPlayerStateItem = 3;

		public const int TeamPlayer1Sprite = 4;

		public const int TeamPlayer2Sprite = 5;

		public const int TextAgain = 6;

		public const int ReviveBtn = 7;

		public const int AutoReviveText = 8;

		public const int ReviveAtLocationBtn = 9;

		public const int ReviveAtLocationTexture = 10;

		public const int ReviveAtLocationText = 11;
	}

	private const int TIME_SECOND = 1000;

	private const int AUTO_REVIVE_TIME = 60;

	private readonly Dictionary<int, UUISprite> PlayerStateItemMap = new Dictionary<int, UUISprite>();

	private string ReviveAtLocationName = "";

	private string ReviveAtLocationCd = "";

	private int ReviveNumber = -1;

	private int AutoReviveTime;

	private TimerHandle? AutoReviveTimer;

	private UUIText? AutoReviveText;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickQuitBtn));
		num++;
		span2[num] = (2, new Action(OnClickAgainBtn));
		num++;
		span2[num] = (7, new Action(OnClickReviveBtn));
		num++;
		span2[num] = (9, new Action(OnClickReviveAtLocationBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			EventSystem.Instance.Add<int, EContinuingChallenge>(EEventName.PlayerChallengeStateChange, OnlineTeamPlayerAccept);
			EventSystem.Instance.Add<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
		}
	}

	protected override void OnRemoveEventListener()
	{
		if (EventSystem.Instance.Has(EEventName.PlayerChallengeStateChange, (Delegate)new Action<int, EContinuingChallenge>(OnlineTeamPlayerAccept)))
		{
			EventSystem.Instance.Remove(EEventName.PlayerChallengeStateChange, (Delegate)new Action<int, EContinuingChallenge>(OnlineTeamPlayerAccept));
		}
		if (EventSystem.Instance.Has(EEventName.OnTeamLivingStateChange, (Delegate)new Action<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(OnTeamLivingStateChange)))
		{
			EventSystem.Instance.Remove(EEventName.OnTeamLivingStateChange, (Delegate)new Action<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(OnTeamLivingStateChange));
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = GameModeController.Instance.IsInInstance();
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(!flag);
		if (flag)
		{
			UpdateOnlineTeamPlayer();
			UpdateOnlineText();
		}
		else
		{
			GetItem(3).SetUIActive(false);
			InitRevive();
		}
	}

	protected override void OnBeforeDestroy()
	{
		ResetData();
	}

	private void ResetData()
	{
		ReviveNumber = -1;
		AutoReviveTime = 0;
		AutoReviveText = null;
		ReviveAtLocationName = "";
		ReviveAtLocationCd = "";
		if (AutoReviveTimer != null)
		{
			AutoReviveTimer.Remove();
			AutoReviveTimer = null;
		}
		if (PlayerStateItemMap != null)
		{
			PlayerStateItemMap.Clear();
		}
	}

	private void InitRevive()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		Nullable reviveConfig = DeadReviveModel.Instance.ReviveConfig;
		Revive value;
		if (reviveConfig.HasValue)
		{
			value = reviveConfig.Value;
			ReviveNumber = value.ReviveTimes;
		}
		if (AutoReviveTimer == null)
		{
			AutoReviveTime = 60;
			AutoReviveText = GetText(8);
			LguiUtil.Instance.SetLocalText(AutoReviveText, "ReviveItemTips", new _003C_003Ez__ReadOnlySingleElementList<object>(AutoReviveTime));
			AutoReviveTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				if (AutoReviveTime <= 0)
				{
					ConfirmBoxController.Instance.CloseConfirmBoxView();
					OnClickReviveBtn();
					if (AutoReviveTimer != null)
					{
						AutoReviveTimer.Remove();
						AutoReviveTimer = null;
					}
				}
				else
				{
					AutoReviveTime--;
					LguiUtil.Instance.SetLocalText(AutoReviveText, "ReviveItemTips", new _003C_003Ez__ReadOnlySingleElementList<object>(AutoReviveTime));
				}
			}), 1000f, 1f, (Stat)null, (string)null, true);
		}
		int num = -1;
		Nullable reviveConfig2 = DeadReviveModel.Instance.ReviveConfig;
		if (reviveConfig2.HasValue)
		{
			value = reviveConfig2.Value;
			num = value.UseItemId;
		}
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(num);
		if (itemCountByConfigId <= 0)
		{
			return;
		}
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(true);
		UUITexture texture = GetTexture(10);
		UUIText text = GetText(11);
		BuffItemModel instance = BuffItemModel.Instance;
		SetItemIcon(texture, num);
		ReviveAtLocationName = ItemConfig.Instance.GetItemName(num);
		int buffItemTotalCdTime = BuffItemConfig.Instance.GetBuffItemTotalCdTime(num);
		if ((double)buffItemTotalCdTime < TimeUtil.Instance.Minute)
		{
			ReviveAtLocationCd = buffItemTotalCdTime + TextConfig.Instance.GetTextById("Second");
		}
		else
		{
			ReviveAtLocationCd = Math.Floor((double)buffItemTotalCdTime / TimeUtil.Instance.Minute) + TextConfig.Instance.GetTextById("MinuteText");
			double num2 = (double)buffItemTotalCdTime % TimeUtil.Instance.Minute;
			if (num2 > 0.0)
			{
				ReviveAtLocationCd = ReviveAtLocationCd + num2 + TextConfig.Instance.GetTextById("Second");
			}
		}
		if (instance.GetBuffItemRemainCdTime(num) > 0.0)
		{
			LguiUtil.Instance.SetLocalText(text, "ReviveItemCd");
			UActorComponent componentByClass = ((UActorComponent)GetButton(9)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
			((UUIInteractionGroup)((componentByClass is UUIInteractionGroup) ? componentByClass : null)).SetInteractable(false);
		}
		else
		{
			text.SetText(itemCountByConfigId.ToString(), true);
		}
	}

	private void OnClickReviveBtn()
	{
		if (ReviveNumber == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("CannotRevive");
		}
		else
		{
			RequestRevive(useItem: false);
		}
	}

	private void OnClickReviveAtLocationBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.UsingItemRevive);
		confirmBoxDataNew.SetTextArgs(ReviveAtLocationName, ReviveAtLocationCd);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			RequestRevive(useItem: true);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void RequestRevive(bool useItem)
	{
		DeadReviveController.Instance.ReviveRequest(useItem, (bool result) =>
		{
			if (result)
			{
				ResetData();
			}
		});
	}

	private void UpdateOnlineTeamPlayer()
	{
		UUIText text = GetText(0);
		UUIItem item = GetItem(3);
		List<ScenePlayerData> allScenePlayers = CreatureModel.Instance.GetAllScenePlayers();
		bool flag = true;
		foreach (ScenePlayerData item2 in allScenePlayers)
		{
			if (SceneTeamModel.Instance.GetGroupLivingState(item2.GetPlayerId(), ETeamGroupType.Battle) == ETeamLivingState.Alive)
			{
				flag = false;
				break;
			}
		}
		if (allScenePlayers.Count <= 1 || !flag)
		{
			((UUIItem)text).SetUIActive(true);
			item.SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(false);
		item.SetUIActive(true);
		UUISprite sprite = GetSprite(4);
		UUISprite sprite2 = GetSprite(5);
		((UUIItem)sprite).SetUIActive(false);
		((UUIItem)sprite2).SetUIActive(false);
		int? id = PlayerInfoModel.Instance.GetId();
		foreach (ScenePlayerData item3 in allScenePlayers)
		{
			int playerId = item3.GetPlayerId();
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

	private void UpdateOnlineText()
	{
		if (CreatureModel.Instance.IsMyWorld())
		{
			LguiUtil.Instance.SetLocalText(GetText(6), "ChallengeAgain");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(6), "SuggestChallengeAgain");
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

	private void OnClickQuitBtn()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.OnlineQuitInstance);
		Action value = () =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickAgainBtn()
	{
		if (!SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			ScrollingTipsController.Instance.ShowTipsById("NeedAllDeadToChallengeAgain");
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
			OnlineController.Instance.ApplyRechallengeRequest((ApplyRechallengeReason)1);
		}
		else if (flag)
		{
			OnlineController.Instance.InviteRechallengeRequest();
		}
		else
		{
			OnlineController.Instance.ApplyRechallengeRequest((ApplyRechallengeReason)1);
		}
	}

	private void OnlineTeamPlayerAccept(int playerId, EContinuingChallenge state)
	{
		PlayerStateItemMap.TryGetValue(playerId, out UUISprite value);
		if (value != null)
		{
			SetTeamPlayerSprite(state, value);
		}
	}

	private void OnTeamLivingStateChange(bool b, ETeamGroupType eTeamGroupType, ETeamLivingState arg3, ETeamLivingState arg4)
	{
		UpdateOnlineTeamPlayer();
	}
}
