namespace CSharpScript.Game.Module.Sheriff;

public interface ISheriffMainTabItemData
{
	ESheriffMainTabType TabType { get; set; }

	string TabIcon { get; set; }

	string TabTxt { get; set; }

	bool? IsLock { get; set; }

	EFunctionType FunctionType { get; set; }
}
