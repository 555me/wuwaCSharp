using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public interface IHexData
{
	IHexPos HexPos { get; set; }

	EncircleHexType Type { get; set; }

	int MapId { get; set; }
}
