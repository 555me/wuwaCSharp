using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFoxReversePush : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFoxReversePush Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual int SeqEntityId => Instance.SeqEntityId;

	public virtual string SliderTag => Instance.SliderTag;

	public virtual float Radius => Instance.Radius;

	public static IFoxReversePush Create(Aki.UniverseEditor.Interface.Fbs.Action.IFoxReversePush? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFoxReversePush
		{
			Instance = instance.Value
		};
	}
}
