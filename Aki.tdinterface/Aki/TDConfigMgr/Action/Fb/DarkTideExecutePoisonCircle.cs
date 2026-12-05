using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideExecutePoisonCircle : ActionParams
{
	private IDarkTideExecutePoisonCircle Instance;

	public virtual EPoisonCircleOperationType OperationType => (EPoisonCircleOperationType)Instance.OperationType;

	public static DarkTideExecutePoisonCircle Create(IDarkTideExecutePoisonCircle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideExecutePoisonCircle
		{
			Instance = instance.Value
		};
	}
}
