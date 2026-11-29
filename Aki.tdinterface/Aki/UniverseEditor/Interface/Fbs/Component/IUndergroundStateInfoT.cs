using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IUndergroundStateInfoT
{
	public int StateId { get; set; }

	public IVectorInfoT RestartPos { get; set; }

	public IUndergroundStateInfoT()
	{
		StateId = 0;
		RestartPos = null;
	}
}
