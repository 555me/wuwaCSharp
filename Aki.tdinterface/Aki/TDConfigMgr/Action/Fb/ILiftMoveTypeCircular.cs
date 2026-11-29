using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiftMoveTypeCircular : ILiftMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeCircular Instance;

	public override ELiftMoveType Type => (ELiftMoveType)Instance.Type;

	public static ILiftMoveTypeCircular Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeCircular? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftMoveTypeCircular
		{
			Instance = instance.Value
		};
	}
}
