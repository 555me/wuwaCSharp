namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public interface IPinballWeaponEquipTitleItemData
{
	string TypeIconPath { get; set; }

	TableTextArgNew DescTextData { get; set; }

	bool CanEquip { get; set; }
}
