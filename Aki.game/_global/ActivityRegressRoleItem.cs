using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressRoleItem : UiPanelBase
{
	private class EActivityRegressRoleItemComponents
	{
		public const int Button = 0;

		public const int LockItem = 1;

		public const int LocKTexture = 2;

		public const int UnLockItem = 3;

		public const int UnLockTexture = 4;

		public const int TitleText = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(int roleId)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0)
		{
			GetItem(1).SetUIActive(true);
			GetItem(3).SetUIActive(false);
			EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
			string resourcePath = UiResourceConfig.Instance.GetResourcePath((playerGender == EPlayerGender.Male) ? "T_RoleTrialBoy" : "T_RoleTrialGirl");
			SetTextureByPath(resourcePath, GetTexture(2));
		}
		else
		{
			GetItem(1).SetUIActive(false);
			GetItem(3).SetUIActive(true);
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.FormationRoleCard, GetTexture(4), roleId);
		}
	}
}
