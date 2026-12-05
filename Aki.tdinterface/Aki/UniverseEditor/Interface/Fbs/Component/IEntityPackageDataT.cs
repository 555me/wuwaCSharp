using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityPackageDataT
{
	public int PackagedLevelId { get; set; }

	public int PackageEntityId { get; set; }

	public List<IEntityPackageNodeT> PackageTree { get; set; }

	public byte NullMask { get; set; }

	public IEntityPackageDataT()
	{
		PackagedLevelId = 0;
		PackageEntityId = 0;
		PackageTree = null;
		NullMask = 0;
	}
}
