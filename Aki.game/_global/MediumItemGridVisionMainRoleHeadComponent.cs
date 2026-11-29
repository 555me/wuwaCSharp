using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class MediumItemGridVisionMainRoleHeadComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int RoleHeadTexture = 0;

		public const int RoleElementTexture = 1;

		public const int BgSprite = 2;

		public const int FrameSprite = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoverElement";
	}

	protected override void OnRefresh(object? data)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is VisionRoleHeadInfo { RoleConfigId: var roleConfigId } visionRoleHeadInfo))
		{
			return;
		}
		if (!roleConfigId.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleConfigId.Value);
		if (!roleConfig.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		RefreshRoleHead();
		RefreshRoleElement(roleConfig.Value);
		RefreshSpriteBg(visionRoleHeadInfo);
		RefreshSpriteFrame(visionRoleHeadInfo);
		SetActive(visibility: true);
	}

	private void RefreshRoleHead()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		UUITexture roleHeadTexture = GetTexture(0);
		RoleInstance curSelectMainRoleInstance = RoleModel.Instance.GetCurSelectMainRoleInstance();
		if (curSelectMainRoleInstance == null)
		{
			UUITexture val = roleHeadTexture;
			if (val != null)
			{
				((UUIItem)val).SetUIActive(false);
			}
			return;
		}
		int roleSkinId = curSelectMainRoleInstance.GetRoleSkinId();
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId);
		object obj;
		if (!roleSkinConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
			obj = valueOrDefault.Card;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			UUITexture val2 = roleHeadTexture;
			if (val2 != null)
			{
				((UUIItem)val2).SetUIActive(false);
			}
			return;
		}
		UUITexture val3 = roleHeadTexture;
		if (val3 != null)
		{
			((UUIItem)val3).SetUIActive(false);
		}
		SetRoleSkinIcon(text, roleHeadTexture, roleSkinId, null, (bool _) =>
		{
			UUITexture val4 = roleHeadTexture;
			if (val4 != null)
			{
				((UUIItem)val4).SetUIActive(true);
			}
		});
	}

	private void RefreshRoleElement(RoleInfo roleConfig)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(roleConfig.ElementId);
		if (!elementInfo.HasValue)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		ElementInfo value = elementInfo.Value;
		string itemTexture = value.ItemTexture;
		if (string.IsNullOrEmpty(itemTexture))
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		SetTextureByPath(itemTexture, texture);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
	}

	private void RefreshSpriteBg(VisionRoleHeadInfo roleHeadInfo)
	{
		int? visionUniqueId = roleHeadInfo.VisionUniqueId;
		if (PhantomBattleModel.Instance.GetPhantomBattleData(visionUniqueId.Value) != null)
		{
			string path = ((!PhantomBattleModel.Instance.CheckPhantomIsMain(visionUniqueId.Value)) ? PhantomBattleConfig.Instance.GetVisionMainRoleHeadSprBgA() : PhantomBattleConfig.Instance.GetVisionMainRoleHeadSprBgB());
			SetSpriteByPath(path, GetSprite(2), setSize: false);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	private void RefreshSpriteFrame(VisionRoleHeadInfo roleHeadInfo)
	{
		int? visionUniqueId = roleHeadInfo.VisionUniqueId;
		if (PhantomBattleModel.Instance.GetPhantomBattleData(visionUniqueId.Value) != null)
		{
			string path = ((!PhantomBattleModel.Instance.CheckPhantomIsMain(visionUniqueId.Value)) ? PhantomBattleConfig.Instance.GetVisionMainRoleHeadFrameBgA() : PhantomBattleConfig.Instance.GetVisionMainRoleHeadFrameBgB());
			SetSpriteByPath(path, GetSprite(3), setSize: false);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}
}
