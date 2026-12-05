using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public interface IEncircleArgs
{
	Dictionary<int, IHexData> Hexes { get; set; }

	int Height { get; set; }

	int Width { get; set; }
}
