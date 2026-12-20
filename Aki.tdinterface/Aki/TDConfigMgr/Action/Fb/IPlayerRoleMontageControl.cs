using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerRoleMontageControl
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontageControl Instance;

	public virtual EPlayerRoleMontageControlType Type => (EPlayerRoleMontageControlType)Instance.Type;

	public static IPlayerRoleMontageControl Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontageControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerRoleMontageControl
		{
			Instance = instance.Value
		};
	}
}
