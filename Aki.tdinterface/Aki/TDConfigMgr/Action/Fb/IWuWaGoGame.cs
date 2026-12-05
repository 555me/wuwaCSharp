using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWuWaGoGame : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWuWaGoGame Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int LevelCenterId => Instance.LevelCenterId;

	public static IWuWaGoGame Create(Aki.UniverseEditor.Interface.Fbs.Action.IWuWaGoGame? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoGame
		{
			Instance = instance.Value
		};
	}
}
