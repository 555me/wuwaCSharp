using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConveyorBeltMove
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConveyorBeltMove Instance;

	public virtual EConveyorBeltMoveType Type => (EConveyorBeltMoveType)Instance.Type;

	public static IConveyorBeltMove Create(Aki.UniverseEditor.Interface.Fbs.Component.IConveyorBeltMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConveyorBeltMove
		{
			Instance = instance.Value
		};
	}
}
