using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAreaTimeLockT
{
	public ESetAreaTime Type { get; set; }

	public List<int> AreaIds { get; set; }

	public IFixedTimeT LockTime { get; set; }

	public ISetAreaTimeLockT()
	{
		Type = ESetAreaTime.Lock;
		AreaIds = null;
		LockTime = null;
	}
}
