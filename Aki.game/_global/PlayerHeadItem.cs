using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PlayerHeadItem : UiPanelBase
{
	private class EChildType
	{
		public const int RoleTexture = 0;
	}

	public PlayerHeadItem(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshByPlayerId(int playerId, bool useCard = false)
	{
		RefreshPlayerTexture(playerId, useCard);
	}

	private void RefreshPlayerTexture(int playerId, bool useCard = false)
	{
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		UUITexture texture = GetTexture(0);
		if (instance.GetId() == playerId)
		{
			if (useCard)
			{
				int headIconId = PlayerInfoModel.Instance.GetHeadIconId();
				RefreshByRoleIdUseCard(headIconId);
				return;
			}
			string playerHeadIconBig = PlayerInfoModel.Instance.GetPlayerHeadIconBig();
			if (!StringUtils.IsEmpty(playerHeadIconBig))
			{
				SetTextureByPath(playerHeadIconBig, texture);
			}
			return;
		}
		FriendData friendById = FriendModel.Instance.GetFriendById(playerId);
		if (friendById != null)
		{
			int playerHeadPhoto = friendById.PlayerHeadPhoto;
			if (useCard)
			{
				RefreshByRoleIdUseCard(playerHeadPhoto);
			}
			else
			{
				RefreshByHeadPhotoId(playerHeadPhoto);
			}
		}
	}

	public void RefreshByHeadPhotoId(int headPhotoId)
	{
		RefreshByRoleId(headPhotoId);
	}

	public void RefreshByRoleId(int headPhotoId)
	{
		UUITexture roleTexture = GetTexture(0);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(headPhotoId, needLog: false);
		if (playerHeadData != null)
		{
			((UUIItem)roleTexture).SetUIActive(false);
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), roleTexture, (bool _) =>
			{
				((UUIItem)roleTexture).SetUIActive(true);
			});
		}
		else if (headPhotoId > 0)
		{
			string roleHeadIcon = RoleConfig.Instance.GetRoleHeadIcon(headPhotoId);
			SetRoleIcon(roleHeadIcon, roleTexture, headPhotoId);
		}
	}

	public void RefreshByRoleIdUseCard(int headPhotoId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UUITexture roleTexture = GetTexture(0);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(headPhotoId, needLog: false);
		if (playerHeadData != null)
		{
			((UUIItem)roleTexture).SetUIActive(false);
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), roleTexture, (bool _) =>
			{
				((UUIItem)roleTexture).SetUIActive(true);
			});
		}
		else
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(headPhotoId).Value;
			string card = value.Card;
			SetRoleIcon(card, roleTexture, headPhotoId);
		}
	}

	public void SetIsGray(bool isGray)
	{
		((UUIBatchGeometryRenderable)GetTexture(0)).SetIsGray(isGray);
	}
}
