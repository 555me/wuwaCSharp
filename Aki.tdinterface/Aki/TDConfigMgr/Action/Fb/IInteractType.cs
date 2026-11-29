using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractType Instance;

	public virtual EInteractOption Type => (EInteractOption)Instance.Type;

	public static IInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractType
		{
			Instance = instance.Value
		};
	}
}
