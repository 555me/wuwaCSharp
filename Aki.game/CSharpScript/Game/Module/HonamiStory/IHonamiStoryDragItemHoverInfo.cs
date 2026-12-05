using System.Collections.Generic;

namespace CSharpScript.Game.Module.HonamiStory;

public interface IHonamiStoryDragItemHoverInfo
{
	bool IsValid { get; set; }

	int StartPosition { get; set; }

	int EndPosition { get; set; }

	int Height { get; set; }

	int Width { get; set; }

	List<int> FillPosList { get; set; }
}
