using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolRangeT
{
	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public IPatrolRangeT()
	{
		Center = null;
		Radius = 0;
	}
}
