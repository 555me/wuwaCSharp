using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityBundleComponentT
{
	public bool Disabled { get; set; }

	public int BundleId { get; set; }

	public List<IEntityBundleChildInfoT> ChildInfos { get; set; }

	public byte NullMask { get; set; }

	public IEntityBundleComponentT()
	{
		Disabled = false;
		BundleId = 0;
		ChildInfos = null;
		NullMask = 0;
	}
}
