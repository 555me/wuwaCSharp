using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEditCustomAoiComponentT
{
	public bool Disabled { get; set; }

	public List<int> Entities { get; set; }

	public byte NullMask { get; set; }

	public IEditCustomAoiComponentT()
	{
		Disabled = false;
		Entities = null;
		NullMask = 0;
	}
}
