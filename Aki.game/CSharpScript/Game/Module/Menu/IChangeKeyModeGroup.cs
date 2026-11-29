namespace CSharpScript.Game.Module.Menu;

public interface IChangeKeyModeGroup
{
	string GroupName { get; set; }

	int DefaultKeyModeRowIndex { get; set; }

	IChangeKeyModeRow[] ChangeKeyModeRowList { get; set; }
}
