using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAreaTimeUnLockT
{
	public ESetAreaTime Type { get; set; }

	public List<int> AreaIds { get; set; }

	public ISetAreaTimeUnLockT()
	{
		Type = ESetAreaTime.Lock;
		AreaIds = null;
	}
}
