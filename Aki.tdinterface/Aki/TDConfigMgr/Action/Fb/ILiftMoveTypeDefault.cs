using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiftMoveTypeDefault : ILiftMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeDefault Instance;

	public override ELiftMoveType Type => (ELiftMoveType)Instance.Type;

	public static ILiftMoveTypeDefault Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeDefault? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftMoveTypeDefault
		{
			Instance = instance.Value
		};
	}
}
