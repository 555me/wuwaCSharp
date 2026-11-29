using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class MediumItemGridVisionRoleHeadComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int RoleHeadTexture = 0;

		public const int LightSprite = 1;

		public const int SpriteBg = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRole";
	}

	protected override void OnRefresh(object? data)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is VisionRoleHeadInfo { RoleConfigId: var roleConfigId } visionRoleHeadInfo))
		{
			return;
		}
		if (!roleConfigId.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleConfigId.Value);
		if (roleDataById == null)
		{
			SetActive(visibility: false);
			return;
		}
		UUITexture roleHeadTexture = GetTexture(0);
		int roleSkinId = roleDataById.GetRoleSkinId();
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
			SetActive(visibility: false);
			return;
		}
		UUITexture val = roleHeadTexture;
		if (val != null)
		{
			((UUIItem)val).SetUIActive(false);
		}
		SetRoleSkinIcon(text, roleHeadTexture, roleSkinId, null, (bool _) =>
		{
			UUITexture val2 = roleHeadTexture;
			if (val2 != null)
			{
				((UUIItem)val2).SetUIActive(true);
			}
		});
		RefreshSpriteBg(visionRoleHeadInfo);
		RefreshLightBg(visionRoleHeadInfo);
		SetActive(visibility: true);
	}

	private void RefreshSpriteBg(VisionRoleHeadInfo roleHeadInfo)
	{
		int? visionUniqueId = roleHeadInfo.VisionUniqueId;
		if (PhantomBattleModel.Instance.GetPhantomBattleData(visionUniqueId.Value) != null)
		{
			string path = ((!PhantomBattleModel.Instance.CheckPhantomIsMain(visionUniqueId.Value)) ? PhantomBattleConfig.Instance.GetVisionHeadSprBgA() : PhantomBattleConfig.Instance.GetVisionHeadSprBgB());
			SetSpriteByPath(path, GetSprite(2), setSize: false);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	private void RefreshLightBg(VisionRoleHeadInfo roleHeadInfo)
	{
		int? visionUniqueId = roleHeadInfo.VisionUniqueId;
		if (PhantomBattleModel.Instance.GetPhantomBattleData(visionUniqueId.Value) != null)
		{
			string path = ((!PhantomBattleModel.Instance.CheckPhantomIsMain(visionUniqueId.Value)) ? PhantomBattleConfig.Instance.GetVisionHeadLightBgA() : PhantomBattleConfig.Instance.GetVisionHeadLightBgB());
			SetSpriteByPath(path, GetSprite(1), setSize: false);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}
}
