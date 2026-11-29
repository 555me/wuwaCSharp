namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePhantomIconItemData
{
	int ConfigId { get; set; }

	string HexColorPath { get; set; }

	bool IsLocked { get; set; }

	bool IsChosen { get; set; }

	bool IsOccupied { get; set; }
}
