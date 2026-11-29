using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISignalDevice2T
{
	public ESimpleGameplayType Type { get; set; }

	public List<IColorPieceT> Config { get; set; }

	public ISignalDevice2T()
	{
		Type = ESimpleGameplayType.Cipher;
		Config = null;
	}
}
