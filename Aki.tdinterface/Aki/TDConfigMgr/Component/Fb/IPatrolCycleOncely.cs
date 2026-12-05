using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolCycleOncely : ICycleModeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolCycleOncely Instance;

	public override EPatrolCycleMode Type => (EPatrolCycleMode)Instance.Type;

	public static IPatrolCycleOncely Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolCycleOncely? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolCycleOncely
		{
			Instance = instance.Value
		};
	}
}
