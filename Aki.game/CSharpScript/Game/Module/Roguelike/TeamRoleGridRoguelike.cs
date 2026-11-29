using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Roguelike;

public class TeamRoleGridRoguelike : TeamRoleGridBase
{
	protected override CharacterMediumItemGrid GetRoleParameters(CharacterMediumItemGrid baseParameter, RoleDataBase data)
	{
		int roleShowLevel = RoguelikeModel.Instance.GetEntranceViewModel().RoleShowLevel;
		int level = data.GetLevelData().GetLevel();
		if (roleShowLevel > level)
		{
			baseParameter.BottomTextId = null;
			baseParameter.BottomTextParameter = null;
			baseParameter.AddLevel = roleShowLevel;
		}
		return baseParameter;
	}
}
