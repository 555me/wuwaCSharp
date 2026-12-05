using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IResetPresentationFailure_SetValue
{
	public EResetPresentationType Type;

	public float Duration;

	public List<int> GamePlayCues;
}
