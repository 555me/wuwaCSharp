using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolCycleLooply : ICycleModeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolCycleLooply Instance;

	public override EPatrolCycleMode Type => (EPatrolCycleMode)Instance.Type;

	public virtual bool IsCircle => Instance.IsCircle;

	public static IPatrolCycleLooply Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolCycleLooply? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolCycleLooply
		{
			Instance = instance.Value
		};
	}
}
