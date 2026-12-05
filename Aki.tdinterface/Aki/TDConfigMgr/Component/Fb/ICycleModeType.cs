using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICycleModeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICycleModeType Instance;

	public virtual EPatrolCycleMode Type => (EPatrolCycleMode)Instance.Type;

	public static ICycleModeType Create(Aki.UniverseEditor.Interface.Fbs.Component.ICycleModeType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICycleModeType
		{
			Instance = instance.Value
		};
	}
}
