using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraOperationType Instance;

	public virtual ECameraOperationType Type => (ECameraOperationType)Instance.Type;

	public static ICameraOperationType Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraOperationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraOperationType
		{
			Instance = instance.Value
		};
	}
}
