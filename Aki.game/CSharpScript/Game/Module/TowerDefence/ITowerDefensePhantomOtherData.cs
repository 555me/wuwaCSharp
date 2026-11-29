namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePhantomOtherData
{
	string NameTextId { get; set; }

	string TypeTextId { get; set; }

	string TypeIconPath { get; set; }

	bool IsLocked { get; set; }
}
