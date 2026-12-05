using CSharpScript.Game.Module.Common.MediumItemGrid;

public class PersonalRoleMediumItemGrid : LoopScrollMediumItemGrid<int>
{
	private int RoleId;

	public int GirdIndex;

	protected override void OnRefresh(int data, bool isSelected, int gridIndex)
	{
		RoleId = data;
		GirdIndex = gridIndex;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.ItemConfigId = data;
		characterMediumItemGrid.SkinId = roleInstanceById.GetRoleSkinId();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { roleInstanceById.GetLevelData().GetLevel() };
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		Apply(parameters);
	}
}
