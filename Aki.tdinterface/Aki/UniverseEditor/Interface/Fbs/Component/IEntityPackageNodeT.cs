using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityPackageNodeT
{
	public int EntityId { get; set; }

	public List<IEntityPackageNodeT> Children { get; set; }

	public byte NullMask { get; set; }

	public IEntityPackageNodeT()
	{
		EntityId = 0;
		Children = null;
		NullMask = 0;
	}
}
