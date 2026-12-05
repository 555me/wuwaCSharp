using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAiFollowerSlideRailEnd : ISlideRailEndType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAiFollowerSlideRailEnd Instance;

	public override ESlideRailEndType Type => (ESlideRailEndType)Instance.Type;

	public virtual int AiEntityId => Instance.AiEntityId;

	public static IAiFollowerSlideRailEnd Create(Aki.UniverseEditor.Interface.Fbs.Action.IAiFollowerSlideRailEnd? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAiFollowerSlideRailEnd
		{
			Instance = instance.Value
		};
	}
}
