using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerAssistanceAvatarItem : GridProxyAbstract<RoleDataWithBranch>
{
	public bool IsOnlyShowIcon { get; set; }

	public bool CanClick { get; set; } = true;

	public Action? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(RoleDataWithBranch data, bool isSelected, int gridIndex)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		int roleId = data.RoleId;
		bool flag = roleId > 0;
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag && !IsOnlyShowIcon);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(flag && !IsOnlyShowIcon);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(!flag && CanClick);
		}
		UUIItem? item5 = GetItem(7);
		if (item5 != null)
		{
			item5.SetUIActive(flag && !IsOnlyShowIcon);
		}
		UUIItem? item6 = GetItem(8);
		if (item6 != null)
		{
			item6.SetUIActive(!flag && !CanClick);
		}
		if (!flag)
		{
			UUIItem? item7 = GetItem(9);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
			return;
		}
		WheelTowerModel instance = WheelTowerModel.Instance;
		int roleId2 = instance.TryGetRealRoleId(roleId);
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		int itemId = value.SkinId;
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById != null)
		{
			itemId = roleDataById.GetRoleSkinId();
		}
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(itemId);
		if (roleSkinConfig.HasValue)
		{
			RoleSkin value2 = roleSkinConfig.Value;
			SetTextureShowUntilLoaded(value2.Card, GetTexture(1));
		}
		UUIItem? item8 = GetItem(9);
		int skillBranchIndex = data.SkillBranchIndex;
		bool uIActive = data.RoleId > 0 && skillBranchIndex > -1;
		if (item8 != null)
		{
			item8.SetUIActive(uIActive);
		}
		SetSkillBranchIconToLeft(skillBranchIndex == 0);
		if (!IsOnlyShowIcon)
		{
			int roleEnergy = instance.SelectedEnergyInfo.GetRoleEnergy(roleId2);
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText(roleEnergy.ToString(), true);
			}
			if (text2 != null)
			{
				((UUIItem)text2).SetChangeColor(roleEnergy <= 0, ref TowerData.redColor);
			}
			bool uIActive2 = instance.IsEnhanceRole(roleId2);
			UUIItem? item9 = GetItem(4);
			if (item9 != null)
			{
				item9.SetUIActive(uIActive2);
			}
			bool uIActive3 = instance.CheckConflict(roleId) != null;
			UUIItem? item10 = GetItem(7);
			if (item10 != null)
			{
				item10.SetUIActive(uIActive3);
			}
		}
	}

	private void SetSkillBranchIconToLeft(bool isLeft)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(9);
		FVector val = new FVector(0f, (float)((!isLeft) ? 180 : 0), 0f);
		FRotator val2 = FRotator.MakeFromEuler(ref val);
		item.SetUIRelativeRotation(ref val2);
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}
}
