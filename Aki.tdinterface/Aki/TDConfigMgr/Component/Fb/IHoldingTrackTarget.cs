using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHoldingTrackTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHoldingTrackTarget Instance;

	public virtual string EffectPath => Instance.EffectPath;

	public virtual int EffectLength => Instance.EffectLength;

	public virtual int EntityId => Instance.EntityId;

	public static IHoldingTrackTarget Create(Aki.UniverseEditor.Interface.Fbs.Component.IHoldingTrackTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHoldingTrackTarget
		{
			Instance = instance.Value
		};
	}
}
