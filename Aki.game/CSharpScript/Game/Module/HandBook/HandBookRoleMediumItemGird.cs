using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.HandBook;

public class HandBookRoleMediumItemGird : LoopScrollMediumItemGrid<RoleDataBase>
{
	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (data.GetDataId() >= 100000)
		{
			flag = true;
		}
		bool value = data.GetIsNew();
		if (flag)
		{
			value = false;
		}
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetRoleId()
		};
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.SkinId = roleConfig.SkinId;
		characterMediumItemGrid.BottomText = data.GetName();
		roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.IsNewVisible = value;
		characterMediumItemGrid.IsDisable = flag;
		characterMediumItemGrid.IsShowLock = flag;
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		SetUseFixedAsync(bUseFixedAsync: true);
		Apply(parameters);
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
		SetNewVisible(false);
		if (Data is RoleDataBase roleDataBase && roleDataBase.GetRoleId() < 100000)
		{
			roleDataBase.TryRemoveNewFlag();
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}
}
