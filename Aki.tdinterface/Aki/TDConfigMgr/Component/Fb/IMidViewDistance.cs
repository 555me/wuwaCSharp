using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMidViewDistance : IViewDistanceMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMidViewDistance Instance;

	public override EViewDistanceType Type => (EViewDistanceType)Instance.Type;

	public static IMidViewDistance Create(Aki.UniverseEditor.Interface.Fbs.Component.IMidViewDistance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMidViewDistance
		{
			Instance = instance.Value
		};
	}
}
