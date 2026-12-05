using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoiseRemovalBoxBoarderT
{
	public ENoiseRemovalBoarderShape Type { get; set; }

	public IVectorInfoT BoxExtendPositive { get; set; }

	public IVectorInfoT BoxExtendNegative { get; set; }

	public INoiseRemovalBoxBoarderT()
	{
		Type = ENoiseRemovalBoarderShape.Box;
		BoxExtendPositive = null;
		BoxExtendNegative = null;
	}
}
