using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITargetEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITargetEntityType Instance;

	public virtual ETargetEntityType Type => (ETargetEntityType)Instance.Type;

	public static ITargetEntityType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITargetEntityType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITargetEntityType
		{
			Instance = instance.Value
		};
	}
}
