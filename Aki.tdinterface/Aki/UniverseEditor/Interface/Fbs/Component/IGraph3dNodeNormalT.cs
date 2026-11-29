using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dNodeNormalT
{
	public int Id { get; set; }

	public IVectorInfoT Position { get; set; }

	public IGraph3dNodeNormalT()
	{
		Id = 0;
		Position = null;
	}
}
