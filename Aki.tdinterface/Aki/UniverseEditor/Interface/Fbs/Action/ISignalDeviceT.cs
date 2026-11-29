using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISignalDeviceT
{
	public ESimpleGameplayType Type { get; set; }

	public List<IColorPieceT> Config { get; set; }

	public ISignalDeviceT()
	{
		Type = ESimpleGameplayType.Cipher;
		Config = null;
	}
}
