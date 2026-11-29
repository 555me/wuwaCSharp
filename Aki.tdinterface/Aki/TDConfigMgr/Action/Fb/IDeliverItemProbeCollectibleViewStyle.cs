using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeliverItemProbeCollectibleViewStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeliverItemProbeCollectibleViewStyle Instance;

	public virtual EDeliverItemProbeCollectibleViewStyle Type => (EDeliverItemProbeCollectibleViewStyle)Instance.Type;

	public static IDeliverItemProbeCollectibleViewStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeliverItemProbeCollectibleViewStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeliverItemProbeCollectibleViewStyle
		{
			Instance = instance.Value
		};
	}
}
