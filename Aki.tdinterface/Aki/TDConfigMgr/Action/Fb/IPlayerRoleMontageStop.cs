using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerRoleMontageStop : IPlayerRoleMontageControl
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontageStop Instance;

	public override EPlayerRoleMontageControlType Type => (EPlayerRoleMontageControlType)Instance.Type;

	public static IPlayerRoleMontageStop Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerRoleMontageStop? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerRoleMontageStop
		{
			Instance = instance.Value
		};
	}
}
