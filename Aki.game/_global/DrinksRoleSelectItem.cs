using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DrinksRoleSelectItem : GridProxyAbstract<int>
{
	private int ConfigId = -1;

	public Action<int>? ClickCallBack;

	public Func<int, bool>? IsSelectOnCb;

	public Action<int>? OnToggleStateChangeFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
	}

	public override void OnSelected(bool fireEvent)
	{
		if (IsSelectOnCb != null && ConfigId != -1)
		{
			SetSelected(IsSelectOnCb(ConfigId));
		}
	}

	public override void Refresh(int configId, bool isSelected, int gridIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = configId;
		DrinksRoleInvite value = DrinksConfig.Instance.GetInviteConfig(configId).Value;
		int roleId = value.RoleId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleInfo value2 = roleConfig.Value;
		SetRoleIcon(value2.RoleHeadIconCircle, GetTexture(1), roleId);
		SpringManorModel.Instance.ActivityData.GetDrinksProgressMap().TryGetValue(roleId, out IDrinksMixRoleInfo value3);
		bool flag = DrinksModel.Instance.CheckLevelIsUnlock(configId);
		bool flag2 = value3?.MaxLike ?? false;
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.DrinksUnlockLevelClicked);
		bool flag3 = (flag && !flag2 && (player == null || !player.Contains(configId))) || (value3 != null && value3.FirstPass && !value3.RewardGet);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag3);
		}
		((UUIItem)GetTexture(1)).SetAlpha(flag ? 1f : 0.4f);
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag2);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(flag2);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag2 && !flag3);
		}
		if (IsSelectOnCb != null)
		{
			SetSelected(IsSelectOnCb(configId));
		}
	}

	private void SetSelected(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && OnToggleStateChangeFunction != null)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			OnToggleStateChangeFunction(ConfigId);
		}
	}
}
