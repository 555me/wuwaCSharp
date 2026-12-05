using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityAttachPointT
{
	public string Name { get; set; }

	public IVectorInfoT AttachPoint { get; set; }

	public IEntityAttachPointT()
	{
		Name = null;
		AttachPoint = null;
	}
}
