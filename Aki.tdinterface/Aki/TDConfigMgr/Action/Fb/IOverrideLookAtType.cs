using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOverrideLookAtType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOverrideLookAtType Instance;

	public virtual EOverrideLookAtType Type => (EOverrideLookAtType)Instance.Type;

	public static IOverrideLookAtType Create(Aki.UniverseEditor.Interface.Fbs.Action.IOverrideLookAtType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOverrideLookAtType
		{
			Instance = instance.Value
		};
	}
}
