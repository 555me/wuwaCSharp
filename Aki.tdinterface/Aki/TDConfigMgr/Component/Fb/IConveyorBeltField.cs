using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConveyorBeltField
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConveyorBeltField Instance;

	public virtual EConveyorBeltFieldType Type => (EConveyorBeltFieldType)Instance.Type;

	public static IConveyorBeltField Create(Aki.UniverseEditor.Interface.Fbs.Component.IConveyorBeltField? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConveyorBeltField
		{
			Instance = instance.Value
		};
	}
}
