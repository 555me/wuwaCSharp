using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFrequencyPaintPhoto : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyPaintPhoto Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual string SplineEffect => Instance.SplineEffect;

	public virtual int RelativeScreenDistance => Instance.RelativeScreenDistance;

	public static IFrequencyPaintPhoto Create(Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyPaintPhoto? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaintPhoto
		{
			Instance = instance.Value
		};
	}
}
