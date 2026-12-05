namespace CSharpScript.Game.Module.Sheriff;

public class SheriffMainTabItemData : ISheriffMainTabItemData
{
	public ESheriffMainTabType TabType { get; set; }

	public string TabIcon { get; set; } = "";

	public string TabTxt { get; set; } = "";

	public bool? IsLock { get; set; }

	public EFunctionType FunctionType { get; set; }
}
