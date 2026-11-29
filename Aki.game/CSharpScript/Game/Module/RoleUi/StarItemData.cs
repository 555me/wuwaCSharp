namespace CSharpScript.Game.Module.RoleUi;

public class StarItemData : IStarItemData
{
	public bool StarOnActive { get; set; }

	public bool StarOffActive { get; set; }

	public bool StarNextActive { get; set; }

	public bool StarLoopActive { get; set; }

	public bool PlayLoopSequence { get; set; }

	public bool PlayActivateSequence { get; set; }
}
