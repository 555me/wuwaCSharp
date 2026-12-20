using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreOnlineChallengePlayerItem : UiPanelBase
{
	private class EChildType
	{
		public const int HeadTexture = 0;

		public const int PlayerNumberSprite = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	public void Refresh(int data)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		List<SceneTeamItem> teamItemsByPlayer = SceneTeamModel.Instance.GetTeamItemsByPlayer(data);
		int num = 0;
		int num2 = 0;
		foreach (SceneTeamItem item in teamItemsByPlayer)
		{
			if (item.IsNormalRole() && num2 == 0)
			{
				num2 = item.GetConfigId;
			}
			if (!item.IsControl())
			{
				continue;
			}
			if (item.IsMecha())
			{
				EntityHandle? entityHandle = item.EntityHandle;
				int? num3;
				if (entityHandle == null)
				{
					num3 = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					num3 = ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<MechaPerformComponent>()?.GetDriverRoleId());
				}
				int? num4 = num3;
				num = num4.GetValueOrDefault();
			}
			else
			{
				num = item.GetConfigId;
			}
		}
		if (num == 0)
		{
			num = num2;
		}
		if (num == 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIconBig;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			SetUiActive(visibility: false);
			return;
		}
		UUITexture roleTexture = GetTexture(0);
		if (roleTexture == null)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetRoleIcon(text, roleTexture, num, null, iconCallback);
		string text2 = null;
		text2 = ((data != CreatureModel.Instance.GetPlayerId()) ? "SP_Online{0}PIcon" : "SP_Online{0}PIcon_Self");
		UUISprite sprite = GetSprite(1);
		string resourceId = StringUtils.Format(text2, new string[1] { OnlineModel.Instance.GetCurrentTeamListById(data)?.PlayerNumber.ToString() ?? "1" });
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (string.IsNullOrEmpty(resourcePath))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		((UUIItem)sprite).SetUIActive(true);
		SetSpriteByPath(resourcePath, sprite, setSize: false);
		void iconCallback(bool _)
		{
			((UUIItem)roleTexture).SetUIActive(true);
		}
	}
}
