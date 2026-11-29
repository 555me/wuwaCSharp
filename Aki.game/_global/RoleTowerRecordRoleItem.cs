using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerRecordRoleItem : GridProxyAbstract<int>
{
	private static class EChildType
	{
		public const int PnlEmpty = 0;

		public const int UiItemItemBaseB = 1;

		public const int SprRoleTrial = 2;
	}

	private SmallItemGrid? RoleGrid;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		AActor val = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		if (val != null)
		{
			RoleGrid = new SmallItemGrid();
			RoleGrid.CreateThenShowByActor(val);
		}
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = roleId > 0;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag && RoleUtils.IsTrialRole(roleId));
		}
		if (RoleGrid == null)
		{
			return;
		}
		if (flag)
		{
			Nullable val = RoleConfig.Instance?.GetRoleConfig(roleId);
			SmallItemGrid? roleGrid = RoleGrid;
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				ItemConfigId = roleId
			};
			int value;
			if (!val.HasValue)
			{
				value = 0;
			}
			else
			{
				RoleInfo valueOrDefault = val.GetValueOrDefault();
				value = valueOrDefault.ElementId;
			}
			characterSmallItemGrid.ElementId = value;
			roleGrid.ApplyCharacterSmallItemGrid(characterSmallItemGrid);
			UUIExtendToggle itemGridExtendToggle = RoleGrid.GetItemGridExtendToggle();
			if (itemGridExtendToggle != null)
			{
				((UActorComponent)itemGridExtendToggle).SetActive(false, false);
			}
			RoleGrid.SetExtendToggleEnable(bEnable: false);
		}
		else
		{
			RoleGrid.ApplyEmptyWithoutAddSmallItemGrid(new EmptySmallItemGrid());
			RoleGrid.SetExtendToggleEnable(bEnable: false);
		}
	}

	public override object GetKey(int roleId, int displayIndex)
	{
		return displayIndex;
	}
}
