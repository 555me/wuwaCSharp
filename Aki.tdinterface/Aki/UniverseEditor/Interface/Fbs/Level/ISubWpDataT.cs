using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public class ISubWpDataT
{
	public int SubWpId { get; set; }

	public IVectorInfoT Location { get; set; }

	public ISubWpDataT()
	{
		SubWpId = 0;
		Location = null;
	}
}
