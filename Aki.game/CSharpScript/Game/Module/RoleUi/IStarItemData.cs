namespace CSharpScript.Game.Module.RoleUi;

public interface IStarItemData
{
	bool StarOnActive { get; set; }

	bool StarOffActive { get; set; }

	bool StarNextActive { get; set; }

	bool StarLoopActive { get; set; }

	bool PlayLoopSequence { get; set; }

	bool PlayActivateSequence { get; set; }
}
