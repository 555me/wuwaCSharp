namespace CSharpScript.Game.Module.RogueBattle;

public struct FetterData : IFetterData
{
	public int Id { get; set; }

	public int Lv { get; set; }

	public int Star { get; set; }

	public bool IsLevelUp { get; set; }
}
