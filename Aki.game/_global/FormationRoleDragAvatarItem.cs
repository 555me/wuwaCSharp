using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class FormationRoleDragAvatarItem : FormationRoleDragItem
{
	private enum EChildType
	{
		DragItem,
		PanelHead,
		TexHead,
		SpriteBgLight,
		SpriteState,
		SpriteLock,
		PanelDrag,
		TexBg
	}

	public const string FORMATION_ROLE_DRAG_AVATAR_PREFAB_PATH = "/Game/Aki/UI/UIResources/UiTeam/Prefabs/UiItem_TeamRoleSlotC.UiItem_TeamRoleSlotC";

	private const float EXCHANGE_STATE_ALPHA = 0.7f;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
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
		ComponentRegisterInfos = list;
	}

	public override void RefreshRoleIcon(int configId, int roleSkinId)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(configId);
		if (roleConfig.HasValue)
		{
			Nullable val = ((roleSkinId != 0) ? SkinConfig.Instance.GetRoleSkinConfig(roleSkinId) : ((Nullable)null));
			string roleHeadIconCircle;
			if (!val.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				roleHeadIconCircle = value.RoleHeadIconCircle;
			}
			else
			{
				RoleSkin value2 = val.Value;
				roleHeadIconCircle = value2.RoleHeadIconCircle;
			}
			string path = roleHeadIconCircle;
			GetItem(1).SetUIActive(true);
			SetTextureByPath(path, GetTexture(2));
		}
	}

	public void SetHeadVisible(bool visible)
	{
		GetItem(1).SetUIActive(visible);
	}

	public void SetLockState(bool active)
	{
		GetItem(5).SetUIActive(active);
		((UUIItem)GetTexture(2)).SetUIActive(!active);
	}

	public void SetBgLightState(bool active)
	{
		GetItem(3).SetUIActive(active);
	}

	public void SetBgVisible(bool visible)
	{
		GetItem(7).SetUIActive(visible);
	}

	public void SetExchangeState(bool active)
	{
		GetItem(4).SetUIActive(active);
		SetBgLightState(active);
		GetItem(0).SetAlpha(active ? 0.7f : 1f);
	}

	public void SetDraggingState(bool active)
	{
		GetItem(6).SetUIActive(active);
	}

	public void ResetStates()
	{
		SetLockState(active: false);
		SetExchangeState(active: false);
		SetDraggingState(active: false);
	}
}
