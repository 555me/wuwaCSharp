using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFishingRoulette : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFishingRoulette Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public static IFishingRoulette Create(Aki.UniverseEditor.Interface.Fbs.Action.IFishingRoulette? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFishingRoulette
		{
			Instance = instance.Value
		};
	}
}
