using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILowViewDistance : IViewDistanceMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILowViewDistance Instance;

	public override EViewDistanceType Type => (EViewDistanceType)Instance.Type;

	public static ILowViewDistance Create(Aki.UniverseEditor.Interface.Fbs.Component.ILowViewDistance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILowViewDistance
		{
			Instance = instance.Value
		};
	}
}
