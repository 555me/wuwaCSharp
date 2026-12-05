using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonTrialRoleItem : UiPanelBase
{
	private static class EInstanceDungeonTrialRoleItem
	{
		public const int RoleTexture = 1;

		public const int NameItem = 2;

		public const int Toggle = 7;
	}

	private int RoleId;

	public InstanceDungeonTrialRoleItem(UUIItem baseUiItem, int roleId)
	{
		RoleId = roleId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetExtendToggle(7).CanExecuteChange.Bind((Func<bool>)(() => false));
		((UUISelectableComponent)GetExtendToggle(7)).IsSelfInteractive = false;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		ShowRoleTexture();
	}

	protected override void OnBeforeDestroy()
	{
		RoleId = 0;
	}

	public void SetRoleId(int id)
	{
		RoleId = id;
		ShowRoleTexture();
	}

	private void ShowRoleTexture()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(RoleId);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIcon;
		}
		if (obj == null)
		{
			obj = "";
		}
		SetRoleIcon((string)obj, GetTexture(1), RoleId);
	}
}
