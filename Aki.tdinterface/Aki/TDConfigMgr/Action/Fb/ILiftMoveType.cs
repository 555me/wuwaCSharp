using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiftMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveType Instance;

	public virtual ELiftMoveType Type => (ELiftMoveType)Instance.Type;

	public static ILiftMoveType Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftMoveType
		{
			Instance = instance.Value
		};
	}
}
