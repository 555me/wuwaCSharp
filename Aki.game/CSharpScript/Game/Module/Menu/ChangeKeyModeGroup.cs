namespace CSharpScript.Game.Module.Menu;

public class ChangeKeyModeGroup : IChangeKeyModeGroup
{
	public string GroupName { get; set; } = "";

	public int DefaultKeyModeRowIndex { get; set; }

	public IChangeKeyModeRow[] ChangeKeyModeRowList { get; set; } = new IChangeKeyModeRow[0];
}
