using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDollComboCameraConfigT
{
	public int ComboId { get; set; }

	public IPosAndRotT PosAndRot { get; set; }

	public IDollComboCameraConfigT()
	{
		ComboId = 0;
		PosAndRot = null;
	}
}
