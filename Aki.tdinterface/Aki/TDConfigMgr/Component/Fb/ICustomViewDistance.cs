using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICustomViewDistance : IViewDistanceMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICustomViewDistance Instance;

	public override EViewDistanceType Type => (EViewDistanceType)Instance.Type;

	public virtual int Distance => Instance.Distance;

	public static ICustomViewDistance Create(Aki.UniverseEditor.Interface.Fbs.Component.ICustomViewDistance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomViewDistance
		{
			Instance = instance.Value
		};
	}
}
