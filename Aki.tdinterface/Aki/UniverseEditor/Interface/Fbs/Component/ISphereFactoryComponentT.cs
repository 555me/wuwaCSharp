using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISphereFactoryComponentT
{
	public bool Disabled { get; set; }

	public IVectorInfoT SphereLocation { get; set; }

	public string SphereGuid { get; set; }

	public byte NullMask { get; set; }

	public ISphereFactoryComponentT()
	{
		Disabled = false;
		SphereLocation = null;
		SphereGuid = null;
		NullMask = 0;
	}
}
