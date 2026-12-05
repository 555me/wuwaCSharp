using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoiseRemovalNodeT
{
	public ENoiseRemovalColor Color { get; set; }

	public IVectorInfoT Position { get; set; }

	public INoiseRemovalNodeT()
	{
		Color = ENoiseRemovalColor.Red;
		Position = null;
	}
}
