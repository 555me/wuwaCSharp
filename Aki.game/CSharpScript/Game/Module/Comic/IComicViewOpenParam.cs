namespace CSharpScript.Game.Module.Comic;

public interface IComicViewOpenParam
{
	int ComicId { get; set; }

	bool? FadeBeforeHide { get; set; }
}
