using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractPlayerDiractionToNpc : IInteractPlayerDiractionType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractPlayerDiractionToNpc Instance;

	public override EInteractPlayerDiractionType Type => (EInteractPlayerDiractionType)Instance.Type;

	public static IInteractPlayerDiractionToNpc Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractPlayerDiractionToNpc? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractPlayerDiractionToNpc
		{
			Instance = instance.Value
		};
	}
}
