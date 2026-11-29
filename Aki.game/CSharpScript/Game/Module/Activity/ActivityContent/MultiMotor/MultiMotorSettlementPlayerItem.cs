using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorSettlementPlayerItem : UiPanelBase
{
	protected class EPlayerComponents
	{
		public const int RoleTexture = 0;

		public const int TagText = 1;

		public const int Tag2Text = 2;

		public const int TimeText = 3;

		public const int OnlineNumberSprite = 4;

		public const int PlayerNameText = 5;

		public const int AddFriendBtn = 6;

		public const int HaveApplyItem = 7;

		public const int FailItem = 8;

		public const int HavePlayerItem = 9;

		public const int NoPlayerItem = 10;
	}

	public int PlayerId;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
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
		span2[num] = (6, new Action(OnClickAddFriendBtn));
		BtnBindInfo = list2;
	}

	public void RefreshItemByData(OnlineMotorSettleInfo? data)
	{
		if (data == null)
		{
			ShowNoPlayerState();
			return;
		}
		if (OnlineModel.Instance.GetCurrentTeamListById(data.PlayerId) == null)
		{
			ShowNoPlayerState();
			return;
		}
		ShowHavePlayerState();
		RefreshTag(data);
		RefreshRoleTexture(data.SkinId);
		RefreshTime(data.ConsumeTime, data.IsFinished);
		RefreshPlayerInfo(data.PlayerId);
		RefreshChampionInfo(data);
	}

	protected virtual void ShowNoPlayerState()
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected virtual void ShowHavePlayerState()
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	protected virtual void RefreshChampionInfo(OnlineMotorSettleInfo data)
	{
	}

	protected virtual void RefreshTag(OnlineMotorSettleInfo data)
	{
		((UUIItem)GetText(1)).SetUIActive(true);
		((UUIItem)GetText(2)).SetUIActive(true);
		int ranking = data.Ranking;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), $"MultiMotor_Rank_{ranking}_Tag");
		if (ranking == 1)
		{
			ChampionExtra championExtra = data.ChampionExtra;
			if (championExtra == null || !championExtra.AbsoluteRule)
			{
				ChampionExtra championExtra2 = data.ChampionExtra;
				if (championExtra2 == null || !championExtra2.Destroyer)
				{
					goto IL_00cd;
				}
			}
			ChampionExtra championExtra3 = data.ChampionExtra;
			string textStringId = ((championExtra3 != null && championExtra3.AbsoluteRule) ? "MultiMotor_Rank_1_AbsoluteRule_Tag" : "MultiMotor_Rank_1_Destroyer_Tag");
			LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
			return;
		}
		goto IL_00cd;
		IL_00cd:
		if (data.IsFinished)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), $"MultiMotor_Rank_{ranking}_Finish_Tag");
		}
		else
		{
			((UUIItem)GetText(2)).SetUIActive(false);
		}
	}

	protected virtual void RefreshRoleTexture(int skinId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(skinId);
		if (roleSkinConfig.HasValue)
		{
			RoleSkin value = roleSkinConfig.Value;
			SetTextureByPath(value.FormationRoleCard, GetTexture(0));
		}
	}

	protected virtual void RefreshTime(int time, bool isFinish)
	{
		if (time <= 0 || !isFinish)
		{
			GetItem(8).SetUIActive(true);
			((UUIItem)GetText(3)).SetUIActive(false);
			return;
		}
		((UActorComponent)GetItem(8)).SetActive(false, false);
		((UUIItem)GetText(3)).SetUIActive(true);
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5((double)time * TimeUtil.Instance.Millisecond);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(remainTimeDataFormat, true);
		}
	}

	protected void RefreshPlayerInfo(int playerId)
	{
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
		if (currentTeamListById != null)
		{
			bool flag = PlayerInfoModel.Instance.GetId() == playerId;
			string text = ((!flag) ? "SP_Online{0}PIcon" : "SP_Online{0}PIcon_Self");
			string resourceId = StringUtils.Format(text, new string[1] { currentTeamListById.PlayerNumber.ToString() });
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
			GetText(5).SetText(currentTeamListById.PlayerName, true);
			bool isFriend = FriendModel.Instance.IsMyFriend(playerId);
			bool hasApplied = FriendModel.Instance.CurrentApplyFriendListHasPlayer(playerId);
			RefreshIsFriend(flag, isFriend, hasApplied);
		}
	}

	protected void RefreshIsFriend(bool isSelf, bool isFriend, bool hasApplied)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		bool flag = isSelf | isFriend;
		GetItem(7).SetUIActive(!flag & hasApplied);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(!flag && !hasApplied);
	}

	protected virtual void OnClickAddFriendBtn()
	{
		FriendController.Instance.RequestFriendApplyAddSend(PlayerId, (FriendApplyWay)1);
		RefreshIsFriend(isSelf: false, isFriend: false, hasApplied: true);
	}
}
