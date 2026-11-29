namespace CSharpScript.Game.Module.Sheriff;

public class SheriffSubTabItemData : ISheriffSubTabItemData
{
	public ESheriffSubTabType TabType { get; set; }

	public string TabIcon { get; set; } = "";

	public string TabTxt { get; set; } = "";

	public bool IsFinished { get; set; }
}
