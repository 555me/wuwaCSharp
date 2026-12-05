using System.Collections.Generic;

namespace CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryDragItemHoverInfo : IHonamiStoryDragItemHoverInfo
{
	public bool IsValid { get; set; }

	public int StartPosition { get; set; }

	public int EndPosition { get; set; }

	public int Height { get; set; }

	public int Width { get; set; }

	public List<int> FillPosList { get; set; } = new List<int>();
}
