using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICipherGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICipherGameplay Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual string CipherId => Instance.CipherId;

	public static ICipherGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.ICipherGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICipherGameplay
		{
			Instance = instance.Value
		};
	}
}
