using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHighViewDistance : IViewDistanceMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHighViewDistance Instance;

	public override EViewDistanceType Type => (EViewDistanceType)Instance.Type;

	public static IHighViewDistance Create(Aki.UniverseEditor.Interface.Fbs.Component.IHighViewDistance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHighViewDistance
		{
			Instance = instance.Value
		};
	}
}
