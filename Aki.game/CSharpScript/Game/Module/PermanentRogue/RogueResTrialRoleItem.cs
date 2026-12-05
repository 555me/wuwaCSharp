using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResTrialRoleItem : LoopScrollMediumItemGrid<int>
{
	protected override void OnRefresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		CharacterMediumItemGrid parameters = new CharacterMediumItemGrid
		{
			ItemConfigId = roleId,
			SkinId = value.SkinId,
			BottomTextId = value.Name,
			ElementId = value.ElementId,
			Data = value
		};
		Apply(parameters);
	}
}
