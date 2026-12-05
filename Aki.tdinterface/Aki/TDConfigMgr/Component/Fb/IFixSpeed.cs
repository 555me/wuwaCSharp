using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFixSpeed : IConveyorBeltMove
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFixSpeed Instance;

	public override EConveyorBeltMoveType Type => (EConveyorBeltMoveType)Instance.Type;

	public virtual int Speed => Instance.Speed;

	public static IFixSpeed Create(Aki.UniverseEditor.Interface.Fbs.Component.IFixSpeed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixSpeed
		{
			Instance = instance.Value
		};
	}
}
