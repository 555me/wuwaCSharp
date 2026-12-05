using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeElementalBoxStateTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeElementalBoxStateTarget Instance;

	public virtual EChangeElementalBoxStateTargetType Type => (EChangeElementalBoxStateTargetType)Instance.Type;

	public static IChangeElementalBoxStateTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeElementalBoxStateTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeElementalBoxStateTarget
		{
			Instance = instance.Value
		};
	}
}
