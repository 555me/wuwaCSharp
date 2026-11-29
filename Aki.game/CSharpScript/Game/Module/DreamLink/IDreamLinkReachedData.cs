namespace CSharpScript.Game.Module.DreamLink;

public interface IDreamLinkReachedData
{
	string Title { get; set; }

	string Score { get; set; }

	bool IsReached { get; set; }
}
