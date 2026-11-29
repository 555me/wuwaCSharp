using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcStandPosT
{
	public IVectorInfoT Offset { get; set; }

	public int Yaw { get; set; }

	public IPasserbyNpcStandPosT()
	{
		Offset = null;
		Yaw = 0;
	}
}
