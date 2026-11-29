using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtOverrideT
{
	public int CommonBtId { get; set; }

	public List<ICommonBtPlaceholderT> OverridePlaceholders { get; set; }

	public List<ICommonBtClientOverrideDataT> ClientOverrideData { get; set; }

	public ICommonBtOverrideT()
	{
		CommonBtId = 0;
		OverridePlaceholders = null;
		ClientOverrideData = null;
	}
}
