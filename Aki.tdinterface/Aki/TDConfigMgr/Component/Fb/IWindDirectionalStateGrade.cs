using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWindDirectionalStateGrade
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWindDirectionalStateGrade Instance;

	public virtual string State => Instance.State;

	public virtual float Speed => Instance.Speed;

	public virtual float Strength => Instance.Strength;

	public static IWindDirectionalStateGrade Create(Aki.UniverseEditor.Interface.Fbs.Component.IWindDirectionalStateGrade? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWindDirectionalStateGrade
		{
			Instance = instance.Value
		};
	}
}
