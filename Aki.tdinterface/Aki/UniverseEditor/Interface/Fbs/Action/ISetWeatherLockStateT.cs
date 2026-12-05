using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetWeatherLockStateT
{
	public ELockState LockState { get; set; }

	public List<int> AreaIds { get; set; }

	public byte NullMask { get; set; }

	public ISetWeatherLockStateT()
	{
		LockState = ELockState.Lock;
		AreaIds = null;
		NullMask = 0;
	}
}
