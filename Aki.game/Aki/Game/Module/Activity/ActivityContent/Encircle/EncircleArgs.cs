using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class EncircleArgs : IEncircleArgs
{
	public Dictionary<int, IHexData> Hexes { get; set; }

	public int Height { get; set; }

	public int Width { get; set; }
}
