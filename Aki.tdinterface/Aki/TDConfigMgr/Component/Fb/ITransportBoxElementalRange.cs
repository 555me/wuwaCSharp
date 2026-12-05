using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITransportBoxElementalRange : IElementalRangeTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITransportBoxElementalRange Instance;

	public override EElementalRangeType Type => (EElementalRangeType)Instance.Type;

	public static ITransportBoxElementalRange Create(Aki.UniverseEditor.Interface.Fbs.Component.ITransportBoxElementalRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITransportBoxElementalRange
		{
			Instance = instance.Value
		};
	}
}
