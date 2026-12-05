namespace CSharpScript.Game.Module.Sheriff;

public interface ISheriffSubTabItemData
{
	ESheriffSubTabType TabType { get; set; }

	string TabIcon { get; set; }

	string TabTxt { get; set; }

	bool IsFinished { get; set; }
}
