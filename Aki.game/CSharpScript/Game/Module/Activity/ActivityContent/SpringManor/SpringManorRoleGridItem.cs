using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorRoleGridItem : LoopScrollMediumItemGrid<RoleDataBase>
{
	private int RoleId;

	protected override void OnRefresh(RoleDataBase roleDataBase, bool isSelected, int gridIndex)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int dataId = roleDataBase.GetDataId();
		if (dataId != RoleId)
		{
			RoleId = dataId;
			bool value = roleDataBase.IsTrialRole();
			CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
			{
				Data = roleDataBase,
				ItemConfigId = dataId
			};
			RoleInfo roleConfig = roleDataBase.GetRoleConfig();
			characterMediumItemGrid.SkinId = roleConfig.SkinId;
			characterMediumItemGrid.BottomText = roleDataBase.GetName();
			characterMediumItemGrid.IsTrialRoleVisible = value;
			characterMediumItemGrid.IsDisable = SpringManorModel.Instance.IsRoleDead(dataId);
			CharacterMediumItemGrid parameters = characterMediumItemGrid;
			SetUseFixedAsync(bUseFixedAsync: true);
			Apply(parameters);
			SetCurTagIcon(FormationModel.Instance.CurrentFormationData?.CurrentRoleConfigId == dataId);
			SetToggleState(isSelected, fireEvent: false, skipAnim: true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(select: false, fireEvent: false);
	}

	public void SetToggleState(bool select, bool fireEvent, bool skipAnim = false)
	{
		UUIExtendToggle? itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.SetToggleStateForce((EToggleState)(select ? 1 : 0), fireEvent, false, skipAnim);
		}
	}
}
