using System.Runtime.Loader;

namespace AssemblyContext;

public class SharpherealAssemblyLoadContext : AssemblyLoadContext
{
	public SharpherealAssemblyLoadContext(string name)
		: base(name, isCollectible: true)
	{
	}
}
