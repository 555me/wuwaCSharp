using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IControlElementalBoxTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IControlElementalBoxTypeBase Instance;

	public virtual EControlElementalBoxType Type => (EControlElementalBoxType)Instance.Type;

	public static IControlElementalBoxTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IControlElementalBoxTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IControlElementalBoxTypeBase
		{
			Instance = instance.Value
		};
	}
}
