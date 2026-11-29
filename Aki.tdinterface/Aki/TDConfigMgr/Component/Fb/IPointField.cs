using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPointField : IConveyorBeltField
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPointField Instance;

	public override EConveyorBeltFieldType Type => (EConveyorBeltFieldType)Instance.Type;

	public static IPointField Create(Aki.UniverseEditor.Interface.Fbs.Component.IPointField? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPointField
		{
			Instance = instance.Value
		};
	}
}
