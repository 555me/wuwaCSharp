using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerSlideRailEnd : ISlideRailEndType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerSlideRailEnd Instance;

	public override ESlideRailEndType Type => (ESlideRailEndType)Instance.Type;

	public static IPlayerSlideRailEnd Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerSlideRailEnd? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerSlideRailEnd
		{
			Instance = instance.Value
		};
	}
}
