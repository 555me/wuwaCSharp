using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWeaponExhibitConfigT
{
	public EExhibitItemType Type { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IExhibitEffectT ActiveEffect { get; set; }

	public IWeaponExhibitConfigT()
	{
		Type = EExhibitItemType.Phantom;
		Offset = null;
		ActiveEffect = null;
	}
}
