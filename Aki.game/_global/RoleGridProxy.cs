using System;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class RoleGridProxy : GridProxyAbstract<RoleData>
{
	private SmallItemGrid? RoleGrid;

	protected override void OnStart()
	{
		AActor rootActor = GetRootActor();
		if (rootActor != null)
		{
			RoleGrid = new SmallItemGrid();
			RoleGrid.CreateThenShowByActor(rootActor);
		}
	}

	public override void Refresh(RoleData data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (RoleGrid == null)
		{
			return;
		}
		if (data.RoleId > 0)
		{
			Nullable val = RoleConfig.Instance?.GetRoleConfig(data.RoleId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid();
			characterSmallItemGrid.Data = null;
			characterSmallItemGrid.ItemConfigId = data.RoleId;
			characterSmallItemGrid.SkinId = 0;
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
			characterSmallItemGrid.BottomTextId = "Text_LevelShow_Text";
			characterSmallItemGrid.BottomTextParameter = new object[1] { data.RoleLevel };
			CharacterSmallItemGrid parameters = characterSmallItemGrid;
			RoleGrid.ApplyCharacterSmallItemGrid(parameters);
			UUIExtendToggle itemGridExtendToggle = RoleGrid.GetItemGridExtendToggle();
			if (itemGridExtendToggle != null)
			{
				((UActorComponent)itemGridExtendToggle).SetActive(false, false);
			}
			RoleGrid.SetExtendToggleEnable(bEnable: false);
		}
		else
		{
			EmptySmallItemGrid parameters2 = new EmptySmallItemGrid();
			RoleGrid.ApplyEmptyWithoutAddSmallItemGrid(parameters2);
			RoleGrid.SetExtendToggleEnable(bEnable: false);
		}
	}

	public override object GetKey(RoleData data, int displayIndex)
	{
		return displayIndex;
	}
}
