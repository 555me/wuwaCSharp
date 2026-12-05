using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPhantomExhibitConfigT
{
	public EExhibitItemType Type { get; set; }

	public EPhantomExhibitSizeType PhantomSize { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IExhibitEffectT ActiveEffect { get; set; }

	public IPhantomExhibitConfigT()
	{
		Type = EExhibitItemType.Phantom;
		PhantomSize = EPhantomExhibitSizeType.Small;
		Offset = null;
		ActiveEffect = null;
	}
}
