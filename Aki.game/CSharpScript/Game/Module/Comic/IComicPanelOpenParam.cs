using System;

namespace CSharpScript.Game.Module.Comic;

public interface IComicPanelOpenParam
{
	int ComicConfigId { get; set; }

	Action OnSkip { get; set; }

	Action OnComplete { get; set; }
}
