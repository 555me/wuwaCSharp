using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityBundlesStateT
{
	public List<IEntityStateT> Entities { get; set; }

	public int BundleId { get; set; }

	public byte NullMask { get; set; }

	public IEntityBundlesStateT()
	{
		Entities = null;
		BundleId = 0;
		NullMask = 0;
	}
}
