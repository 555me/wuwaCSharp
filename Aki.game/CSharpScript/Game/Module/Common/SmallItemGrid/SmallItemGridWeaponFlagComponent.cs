namespace CSharpScript.Game.Module.Common.SmallItemGrid;

public class SmallItemGridWeaponFlagComponent : SmallItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleDevEquipped";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
