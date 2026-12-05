using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlideRailEndType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlideRailEndType Instance;

	public virtual ESlideRailEndType Type => (ESlideRailEndType)Instance.Type;

	public static ISlideRailEndType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlideRailEndType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlideRailEndType
		{
			Instance = instance.Value
		};
	}
}
