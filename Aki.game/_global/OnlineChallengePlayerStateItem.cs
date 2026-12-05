using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class OnlineChallengePlayerStateItem : GridProxyAbstract<int>
{
	private enum EOnlineChallengePlayerStateItem
	{
		PlayHeadTexture,
		PlayerNameText,
		AcceptItem,
		PendingItem
	}

	private int PlayerId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		PlayerId = data;
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(PlayerId);
		if (currentTeamListById == null)
		{
			Log.Instance.Error((ELogModule)44, (ELogAuthor)5, "获取队友联机时，失败", new ReadOnlySpan<(string, object)>(("PlayerId", (object)PlayerId)));
			return;
		}
		GetText(1).SetText(currentTeamListById.Name, true);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(currentTeamListById.HeadId, needLog: false);
		if (playerHeadData != null)
		{
			SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), GetTexture(0));
		}
		EContinuingChallenge? continuingChallengeConfirmState = OnlineModel.Instance.GetContinuingChallengeConfirmState(PlayerId);
		SetTeamPlayerSprite(PlayerId, continuingChallengeConfirmState.Value);
	}

	public void SetTeamPlayerSprite(int playerId, EContinuingChallenge state)
	{
		if (PlayerId != playerId)
		{
			return;
		}
		switch (state)
		{
		case EContinuingChallenge.Accept:
		{
			UUIItem? item5 = GetItem(2);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(3);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			break;
		}
		case EContinuingChallenge.Pending:
		{
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(3);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			break;
		}
		case EContinuingChallenge.Leave:
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			break;
		}
		}
	}
}
