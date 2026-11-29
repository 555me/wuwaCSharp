namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomIconItemData : ITowerDefensePhantomIconItemData
{
	public int ConfigId { get; set; }

	public string HexColorPath { get; set; }

	public bool IsLocked { get; set; }

	public bool IsChosen { get; set; }

	public bool IsOccupied { get; set; }
}
