using System;

namespace CSharpScript.Game.Module.Comic;

public class ComicPanelOpenParam : IComicPanelOpenParam
{
	public int ComicConfigId { get; set; }

	public required Action OnSkip { get; set; }

	public required Action OnComplete { get; set; }
}
