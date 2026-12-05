using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeElementalBoxStatePlayerTarget : IChangeElementalBoxStateTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeElementalBoxStatePlayerTarget Instance;

	public override EChangeElementalBoxStateTargetType Type => (EChangeElementalBoxStateTargetType)Instance.Type;

	public static IChangeElementalBoxStatePlayerTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeElementalBoxStatePlayerTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeElementalBoxStatePlayerTarget
		{
			Instance = instance.Value
		};
	}
}
