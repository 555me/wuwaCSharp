using System;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.RoleSelect;

public class PhantomArenaRoleSelectionItem : LoopScrollSmallItemGrid<IPhantomArenaRoleSelectionItemData>
{
	protected override void OnRefresh(IPhantomArenaRoleSelectionItemData data, bool isSelected, int gridIndex)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(data.CardRoleId);
		int roleConfigId = phantomBattleCardRole.RoleConfigId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleConfigId);
		CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
		{
			Data = data,
			ItemConfigId = roleConfigId
		};
		RoleInfo value = roleConfig.Value;
		characterSmallItemGrid.SkinId = value.SkinId;
		value = roleConfig.Value;
		characterSmallItemGrid.ElementId = value.ElementId;
		characterSmallItemGrid.IsLockVisible = !PhantomArenaModel.Instance.IsRoleUnlock(data.CardRoleId);
		characterSmallItemGrid.IsRedDotVisible = data.CanReceived;
		CharacterSmallItemGrid parameters = characterSmallItemGrid;
		Apply(parameters);
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	public override object? GetKey(IPhantomArenaRoleSelectionItemData data, int gridIndex)
	{
		return data.CardRoleId;
	}
}
