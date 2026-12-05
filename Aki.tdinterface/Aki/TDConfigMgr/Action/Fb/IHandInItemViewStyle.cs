using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHandInItemViewStyle : IDeliverItemProbeCollectibleViewStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHandInItemViewStyle Instance;

	public override EDeliverItemProbeCollectibleViewStyle Type => (EDeliverItemProbeCollectibleViewStyle)Instance.Type;

	public virtual string TidDescText => Instance.TidDescText;

	public virtual string? EdTidDescText => null;

	public static IHandInItemViewStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.IHandInItemViewStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandInItemViewStyle
		{
			Instance = instance.Value
		};
	}
}
