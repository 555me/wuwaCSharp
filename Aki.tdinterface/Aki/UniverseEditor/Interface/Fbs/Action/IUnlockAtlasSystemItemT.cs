using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockAtlasSystemItemT
{
	public EUnlockSystemItemType Type { get; set; }

	public TUnlockAtlasSystemOptionV2Union UnlockOption { get; set; }

	public IUnlockAtlasSystemItemT()
	{
		Type = EUnlockSystemItemType.CookSystem;
		UnlockOption = null;
	}
}
