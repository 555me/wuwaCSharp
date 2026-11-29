using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractPlayerDiractionType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractPlayerDiractionType Instance;

	public virtual EInteractPlayerDiractionType Type => (EInteractPlayerDiractionType)Instance.Type;

	public static IInteractPlayerDiractionType Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractPlayerDiractionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractPlayerDiractionType
		{
			Instance = instance.Value
		};
	}
}
