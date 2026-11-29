using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckAtlasUnlockedT
{
	public ECondition Type { get; set; }

	public TUnlockAtlasSystemOptionV2Union Atlas { get; set; }

	public bool Unlocked { get; set; }

	public ICheckAtlasUnlockedT()
	{
		Type = ECondition.CompareVar;
		Atlas = null;
		Unlocked = false;
	}
}
